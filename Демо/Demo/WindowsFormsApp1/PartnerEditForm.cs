using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
	public partial class PartnerEditForm : Form
	{
		private readonly int? partnerId;

		public PartnerEditForm(int? partnerId = null)
		{
			InitializeComponent();
			this.partnerId = partnerId;
			this.Text = partnerId.HasValue ? "Партнер — редактирование" : "Партнер — добавление";
			this.Load += PartnerEditForm_Load;
		}

		private async void PartnerEditForm_Load(object sender, EventArgs e)
		{
			try
			{
				await LoadPartnerTypesAsync();
				if (partnerId.HasValue)
				{
					await LoadPartnerAsync(partnerId.Value);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Не удалось загрузить данные формы.\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				this.DialogResult = DialogResult.Abort;
				this.Close();
			}
		}

		private async Task LoadPartnerTypesAsync()
		{
			var types = await DatabaseService.LoadPartnerTypesAsync();
			comboBoxPartnerType.DataSource = types;
			comboBoxPartnerType.DisplayMember = "тип_услуги";
			comboBoxPartnerType.ValueMember = "id_типа_услуги";
		}

		private async Task LoadPartnerAsync(int id)
		{
			// В текущей структуре таблиц нет прямых полей тип/рейтинг — они демонстрируются в форме как бизнес-атрибуты.
			var row = await DatabaseService.GetPartnerByIdAsync(id);
			if (row == null)
			{
				throw new InvalidOperationException("Партнер не найден.");
			}
			textBoxName.Text = row["наименование_партнера"]?.ToString();
			textBoxManager.Text = row["руководитель"]?.ToString();
			textBoxEmail.Text = row["электронная_почта"]?.ToString();
			textBoxPhone.Text = row["телефон"]?.ToString();
			textBoxAddress.Text = row["юридический_адрес"]?.ToString();
			// Тип/рейтинг: нет в схеме — оставляем по умолчанию (можно связать с другой таблицей, если появится)
		}

		private async void buttonSave_Click(object sender, EventArgs e)
		{
			if (!ValidateInput(out string validationMessage))
			{
				MessageBox.Show(validationMessage, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				string name = textBoxName.Text.Trim();
				string manager = string.IsNullOrWhiteSpace(textBoxManager.Text) ? null : textBoxManager.Text.Trim();
				string email = string.IsNullOrWhiteSpace(textBoxEmail.Text) ? null : textBoxEmail.Text.Trim();
				string phone = string.IsNullOrWhiteSpace(textBoxPhone.Text) ? null : textBoxPhone.Text.Trim();
				string address = string.IsNullOrWhiteSpace(textBoxAddress.Text) ? null : textBoxAddress.Text.Trim();

				if (partnerId.HasValue)
				{
					await DatabaseService.UpdatePartnerAsync(partnerId.Value, name, manager, email, phone, address);
				}
				else
				{
					await DatabaseService.InsertPartnerAsync(name, manager, email, phone, address);
				}

				this.DialogResult = DialogResult.OK;
				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка сохранения партнера.\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void buttonCancel_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Отменить изменения?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				this.DialogResult = DialogResult.Cancel;
				this.Close();
			}
		}

		private bool ValidateInput(out string message)
		{
			// Валидация пустого имени
			if (string.IsNullOrWhiteSpace(textBoxName.Text))
			{
				message = "Поле 'Наименование' обязательно для заполнения.";
				textBoxName.Focus();
				return false;
			}
			// Валидация email, если указан
			if (!string.IsNullOrWhiteSpace(textBoxEmail.Text))
			{
				var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
				if (!Regex.IsMatch(textBoxEmail.Text.Trim(), pattern))
				{
					message = "Некорректный Email. Укажите адрес в формате user@example.com.";
					textBoxEmail.Focus();
					return false;
				}
			}
			// Рейтинг неотрицательный (NumericUpDown уже ограничивает)
			message = null;
			return true;
		}
	}
} 