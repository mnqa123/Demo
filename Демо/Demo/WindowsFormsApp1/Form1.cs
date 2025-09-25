using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
			this.Load += Form1_Load;
		}

		private async void Form1_Load(object sender, EventArgs e)
		{
			// Устанавливаем логотип, если есть в ресурсах
			try
			{
				if (Properties.Resources.ResourceManager != null)
				{
					var obj = Properties.Resources.ResourceManager.GetObject("CompanyLogo");
					if (obj is Image logo)
					{
						pictureBoxLogo.Image = logo;
					}
				}
			}
			catch { }

			// Загружаем список партнеров из БД
			await ReloadPartnersAsync();
		}

		private async Task ReloadPartnersAsync()
		{
			try
			{
				var partners = await Services.DatabaseService.LoadPartnersAsync();
				dataGridViewPartners.DataSource = partners;
				dataGridViewPartners.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки партнеров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private async void buttonCalculateCost_Click(object sender, EventArgs e)
		{
			labelCostResult.Text = "Себестоимость: — руб.";
			if (!int.TryParse(textBoxServiceId.Text, out int serviceId))
			{
				MessageBox.Show("Введите корректный идентификатор услуги.");
				return;
			}
			try
			{
				decimal cost = await Services.CostCalculationService.CalculateServiceCostAsync(serviceId);
				if (cost < 0)
				{
					MessageBox.Show("Услуга или связанные данные не найдены.");
					return;
				}
				labelCostResult.Text = $"Себестоимость: {cost:0.00} руб.";
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка расчета себестоимости: {ex.Message}");
			}
		}

		private async void buttonAddPartner_Click(object sender, EventArgs e)
		{
			using (var form = new PartnerEditForm())
			{
				var result = form.ShowDialog(this);
				if (result == DialogResult.OK)
				{
					await ReloadPartnersAsync();
				}
			}
		}

		private async void dataGridViewPartners_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;
			var row = (dataGridViewPartners.DataSource as DataTable)?.Rows[e.RowIndex];
			if (row == null) return;
			int id = Convert.ToInt32(row["Id"]);
			using (var form = new PartnerEditForm(id))
			{
				var result = form.ShowDialog(this);
				if (result == DialogResult.OK)
				{
					await ReloadPartnersAsync();
				}
			}
		}

		private void buttonBack_Click(object sender, EventArgs e)
		{
			// В учебном модуле кнопка "Назад" закрывает текущее окно.
			if (MessageBox.Show("Вернуться назад и закрыть окно?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				this.Close();
			}
		}

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void pictureBoxLogo_Click(object sender, EventArgs e)
        {

        }
    }
}
