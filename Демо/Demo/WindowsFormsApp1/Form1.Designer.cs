namespace WindowsFormsApp1
{
	partial class Form1
	{
		/// <summary>
		/// Обязательная переменная конструктора.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		private System.Windows.Forms.DataGridView dataGridViewPartners;
		private System.Windows.Forms.TextBox textBoxServiceId;
		private System.Windows.Forms.Button buttonCalculateCost;
		private System.Windows.Forms.Label labelServiceId;
		private System.Windows.Forms.Label labelCostResult;
		private System.Windows.Forms.PictureBox pictureBoxLogo;
		private System.Windows.Forms.Button buttonAddPartner;
		private System.Windows.Forms.Button buttonBack;

		/// <summary>
		/// Освободить все используемые ресурсы.
		/// </summary>
		/// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Код, автоматически созданный конструктором форм Windows

		/// <summary>
		/// Требуемый метод для поддержки конструктора — не изменяйте 
		/// содержимое этого метода с помощью редактора кода.
		/// </summary>
		private void InitializeComponent()
		{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.dataGridViewPartners = new System.Windows.Forms.DataGridView();
            this.textBoxServiceId = new System.Windows.Forms.TextBox();
            this.buttonCalculateCost = new System.Windows.Forms.Button();
            this.labelServiceId = new System.Windows.Forms.Label();
            this.labelCostResult = new System.Windows.Forms.Label();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.buttonAddPartner = new System.Windows.Forms.Button();
            this.buttonBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPartners)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewPartners
            // 
            this.dataGridViewPartners.AllowUserToAddRows = false;
            this.dataGridViewPartners.AllowUserToDeleteRows = false;
            this.dataGridViewPartners.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewPartners.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPartners.Location = new System.Drawing.Point(12, 128);
            this.dataGridViewPartners.MultiSelect = false;
            this.dataGridViewPartners.Name = "dataGridViewPartners";
            this.dataGridViewPartners.ReadOnly = true;
            this.dataGridViewPartners.RowHeadersVisible = false;
            this.dataGridViewPartners.Size = new System.Drawing.Size(776, 310);
            this.dataGridViewPartners.TabIndex = 0;
            this.dataGridViewPartners.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewPartners_CellDoubleClick);
            // 
            // textBoxServiceId
            // 
            this.textBoxServiceId.Location = new System.Drawing.Point(182, 57);
            this.textBoxServiceId.Name = "textBoxServiceId";
            this.textBoxServiceId.Size = new System.Drawing.Size(120, 22);
            this.textBoxServiceId.TabIndex = 1;
            // 
            // buttonCalculateCost
            // 
            this.buttonCalculateCost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.buttonCalculateCost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCalculateCost.Location = new System.Drawing.Point(322, 55);
            this.buttonCalculateCost.Name = "buttonCalculateCost";
            this.buttonCalculateCost.Size = new System.Drawing.Size(180, 28);
            this.buttonCalculateCost.TabIndex = 2;
            this.buttonCalculateCost.Text = "Рассчитать себестоимость";
            this.buttonCalculateCost.UseVisualStyleBackColor = false;
            this.buttonCalculateCost.Click += new System.EventHandler(this.buttonCalculateCost_Click);
            // 
            // labelServiceId
            // 
            this.labelServiceId.AutoSize = true;
            this.labelServiceId.Location = new System.Drawing.Point(12, 61);
            this.labelServiceId.Name = "labelServiceId";
            this.labelServiceId.Size = new System.Drawing.Size(134, 17);
            this.labelServiceId.TabIndex = 3;
            this.labelServiceId.Text = "Идентификатор услуги";
            // 
            // labelCostResult
            // 
            this.labelCostResult.AutoSize = true;
            this.labelCostResult.Location = new System.Drawing.Point(522, 60);
            this.labelCostResult.Name = "labelCostResult";
            this.labelCostResult.Size = new System.Drawing.Size(135, 17);
            this.labelCostResult.TabIndex = 4;
            this.labelCostResult.Text = "Себестоимость: — руб.";
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxLogo.Image")));
            this.pictureBoxLogo.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBoxLogo.InitialImage")));
            this.pictureBoxLogo.Location = new System.Drawing.Point(12, 12);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(48, 40);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 5;
            this.pictureBoxLogo.TabStop = false;
            this.pictureBoxLogo.Click += new System.EventHandler(this.pictureBoxLogo_Click);
            // 
            // buttonAddPartner
            // 
            this.buttonAddPartner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.buttonAddPartner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddPartner.Location = new System.Drawing.Point(12, 92);
            this.buttonAddPartner.Name = "buttonAddPartner";
            this.buttonAddPartner.Size = new System.Drawing.Size(180, 28);
            this.buttonAddPartner.TabIndex = 6;
            this.buttonAddPartner.Text = "Добавить партнера";
            this.buttonAddPartner.UseVisualStyleBackColor = false;
            this.buttonAddPartner.Click += new System.EventHandler(this.buttonAddPartner_Click);
            // 
            // buttonBack
            // 
            this.buttonBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBack.Location = new System.Drawing.Point(198, 92);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(120, 28);
            this.buttonBack.TabIndex = 7;
            this.buttonBack.Text = "Назад";
            this.buttonBack.UseVisualStyleBackColor = false;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.buttonAddPartner);
            this.Controls.Add(this.pictureBoxLogo);
            this.Controls.Add(this.labelCostResult);
            this.Controls.Add(this.labelServiceId);
            this.Controls.Add(this.buttonCalculateCost);
            this.Controls.Add(this.textBoxServiceId);
            this.Controls.Add(this.dataGridViewPartners);
            this.Font = new System.Drawing.Font("Franklin Gothic Medium", 9.75F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Учет партнеров";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPartners)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion
	}
}

