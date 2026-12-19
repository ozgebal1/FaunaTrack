
namespace FaunaTrack
{
	partial class SaglikKayitlariForm
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
			DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
			label1 = new Label();
			cmbHayvan = new ComboBox();
			lblKayitTuru = new Label();
			cmbKayitTürü = new ComboBox();
			lblTarih = new Label();
			dtpTarih = new DateTimePicker();
			lblVeteriner = new Label();
			txtVeteriner = new TextBox();
			lblTeshis = new Label();
			txtTeshis = new TextBox();
			LblTedavi = new Label();
			txtTedavi = new TextBox();
			lblNotlar = new Label();
			txtNotlar = new TextBox();
			tnKaydet = new Button();
			btnTemizle = new Button();
			dgvSaglik = new DataGridView();
			btnAnamenü = new Button();
			titleLabel = new Label();
			pageLogo = new PictureBox();
			((System.ComponentModel.ISupportInitialize)dgvSaglik).BeginInit();
			((System.ComponentModel.ISupportInitialize)pageLogo).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 10.5F);
			label1.ForeColor = Color.FromArgb(24, 45, 78);
			label1.Location = new Point(11, 64);
			label1.Name = "label1";
			label1.Size = new Size(103, 25);
			label1.TabIndex = 0;
			label1.Text = "Hayvan Adı";
			// 
			// cmbHayvan
			// 
			cmbHayvan.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbHayvan.Font = new Font("Segoe UI", 10.5F);
			cmbHayvan.ForeColor = Color.FromArgb(24, 45, 78);
			cmbHayvan.FormattingEnabled = true;
			cmbHayvan.Location = new Point(120, 64);
			cmbHayvan.Name = "cmbHayvan";
			cmbHayvan.Size = new Size(135, 31);
			cmbHayvan.TabIndex = 1;
			// 
			// lblKayitTuru
			// 
			lblKayitTuru.AutoSize = true;
			lblKayitTuru.Font = new Font("Segoe UI", 10.5F);
			lblKayitTuru.ForeColor = Color.FromArgb(24, 45, 78);
			lblKayitTuru.Location = new Point(11, 110);
			lblKayitTuru.Name = "lblKayitTuru";
			lblKayitTuru.Size = new Size(90, 25);
			lblKayitTuru.TabIndex = 2;
			lblKayitTuru.Text = "Kayıt Türü";
			// 
			// cmbKayitTürü
			// 
			cmbKayitTürü.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbKayitTürü.Font = new Font("Segoe UI", 10.5F);
			cmbKayitTürü.ForeColor = Color.FromArgb(24, 45, 78);
			cmbKayitTürü.FormattingEnabled = true;
			cmbKayitTürü.Location = new Point(119, 107);
			cmbKayitTürü.Name = "cmbKayitTürü";
			cmbKayitTürü.Size = new Size(136, 31);
			cmbKayitTürü.TabIndex = 1;
			// 
			// lblTarih
			// 
			lblTarih.AutoSize = true;
			lblTarih.Font = new Font("Segoe UI", 10.5F);
			lblTarih.ForeColor = Color.FromArgb(24, 45, 78);
			lblTarih.Location = new Point(11, 154);
			lblTarih.Name = "lblTarih";
			lblTarih.Size = new Size(48, 25);
			lblTarih.TabIndex = 0;
			lblTarih.Text = "Tarih";
			// 
			// dtpTarih
			// 
			dtpTarih.Font = new Font("Segoe UI", 10.5F);
			dtpTarih.ForeColor = Color.FromArgb(24, 45, 78);
			dtpTarih.Format = DateTimePickerFormat.Short;
			dtpTarih.Location = new Point(119, 148);
			dtpTarih.Name = "dtpTarih";
			dtpTarih.Size = new Size(135, 31);
			dtpTarih.TabIndex = 3;
			// 
			// lblVeteriner
			// 
			lblVeteriner.AutoSize = true;
			lblVeteriner.Font = new Font("Segoe UI", 10.5F);
			lblVeteriner.ForeColor = Color.FromArgb(24, 45, 78);
			lblVeteriner.Location = new Point(288, 67);
			lblVeteriner.Name = "lblVeteriner";
			lblVeteriner.Size = new Size(113, 25);
			lblVeteriner.TabIndex = 2;
			lblVeteriner.Text = "Veteriner Adı";
			// 
			// txtVeteriner
			// 
			txtVeteriner.Font = new Font("Segoe UI", 10.5F);
			txtVeteriner.ForeColor = Color.FromArgb(24, 45, 78);
			txtVeteriner.Location = new Point(418, 67);
			txtVeteriner.Name = "txtVeteriner";
			txtVeteriner.Size = new Size(112, 31);
			txtVeteriner.TabIndex = 4;
			// 
			// lblTeshis
			// 
			lblTeshis.AutoSize = true;
			lblTeshis.Font = new Font("Segoe UI", 10.5F);
			lblTeshis.ForeColor = Color.FromArgb(24, 45, 78);
			lblTeshis.Location = new Point(275, 151);
			lblTeshis.Name = "lblTeshis";
			lblTeshis.Size = new Size(137, 25);
			lblTeshis.TabIndex = 2;
			lblTeshis.Text = "Hastalık / Teşhis";
			// 
			// txtTeshis
			// 
			txtTeshis.Font = new Font("Segoe UI", 10.5F);
			txtTeshis.ForeColor = Color.FromArgb(24, 45, 78);
			txtTeshis.Location = new Point(418, 148);
			txtTeshis.Name = "txtTeshis";
			txtTeshis.Size = new Size(112, 31);
			txtTeshis.TabIndex = 4;
			// 
			// LblTedavi
			// 
			LblTedavi.AutoSize = true;
			LblTedavi.Font = new Font("Segoe UI", 10.5F);
			LblTedavi.ForeColor = Color.FromArgb(24, 45, 78);
			LblTedavi.Location = new Point(296, 110);
			LblTedavi.Name = "LblTedavi";
			LblTedavi.Size = new Size(104, 25);
			LblTedavi.TabIndex = 2;
			LblTedavi.Text = "İlaç / Tedavi";
			// 
			// txtTedavi
			// 
			txtTedavi.Font = new Font("Segoe UI", 10.5F);
			txtTedavi.ForeColor = Color.FromArgb(24, 45, 78);
			txtTedavi.Location = new Point(418, 104);
			txtTedavi.Name = "txtTedavi";
			txtTedavi.Size = new Size(112, 31);
			txtTedavi.TabIndex = 4;
			// 
			// lblNotlar
			// 
			lblNotlar.AutoSize = true;
			lblNotlar.Font = new Font("Segoe UI", 10.5F);
			lblNotlar.ForeColor = Color.FromArgb(24, 45, 78);
			lblNotlar.Location = new Point(11, 203);
			lblNotlar.Name = "lblNotlar";
			lblNotlar.Size = new Size(61, 25);
			lblNotlar.TabIndex = 2;
			lblNotlar.Text = "Notlar";
			// 
			// txtNotlar
			// 
			txtNotlar.BackColor = Color.FromArgb(186, 231, 204);
			txtNotlar.Font = new Font("Segoe UI", 10.5F);
			txtNotlar.ForeColor = Color.FromArgb(24, 45, 78);
			txtNotlar.Location = new Point(119, 195);
			txtNotlar.Multiline = true;
			txtNotlar.Name = "txtNotlar";
			txtNotlar.ScrollBars = ScrollBars.Vertical;
			txtNotlar.Size = new Size(150, 33);
			txtNotlar.TabIndex = 4;
			// 
			// tnKaydet
			// 
			tnKaydet.BackColor = Color.FromArgb(28, 166, 102);
			tnKaydet.FlatAppearance.BorderSize = 0;
			tnKaydet.FlatStyle = FlatStyle.Flat;
			tnKaydet.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			tnKaydet.ForeColor = Color.White;
			tnKaydet.Location = new Point(378, 199);
			tnKaydet.Name = "tnKaydet";
			tnKaydet.Size = new Size(84, 29);
			tnKaydet.TabIndex = 5;
			tnKaydet.Text = "Kaydet";
			tnKaydet.UseVisualStyleBackColor = false;
			// 
			// btnTemizle
			// 
			btnTemizle.BackColor = Color.FromArgb(47, 111, 91);
			btnTemizle.FlatAppearance.BorderSize = 0;
			btnTemizle.FlatStyle = FlatStyle.Flat;
			btnTemizle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			btnTemizle.ForeColor = Color.White;
			btnTemizle.Location = new Point(288, 199);
			btnTemizle.Name = "btnTemizle";
			btnTemizle.Size = new Size(84, 29);
			btnTemizle.TabIndex = 5;
			btnTemizle.Text = "Temizle";
			btnTemizle.UseVisualStyleBackColor = false;
			// 
			// dgvSaglik
			// 
			dgvSaglik.AllowUserToAddRows = false;
			dgvSaglik.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvSaglik.BackgroundColor = Color.FromArgb(247, 250, 247);
			dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 45, 78);
			dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			dataGridViewCellStyle1.ForeColor = Color.White;
			dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
			dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
			dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
			dgvSaglik.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
			dgvSaglik.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = SystemColors.Window;
			dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
			dataGridViewCellStyle2.ForeColor = Color.FromArgb(24, 45, 78);
			dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(210, 232, 218);
			dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 45, 78);
			dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
			dgvSaglik.DefaultCellStyle = dataGridViewCellStyle2;
			dgvSaglik.EnableHeadersVisualStyles = false;
			dgvSaglik.Location = new Point(21, 256);
			dgvSaglik.MultiSelect = false;
			dgvSaglik.Name = "dgvSaglik";
			dgvSaglik.ReadOnly = true;
			dgvSaglik.RowHeadersWidth = 51;
			dgvSaglik.RowTemplate.Height = 28;
			dgvSaglik.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgvSaglik.Size = new Size(809, 278);
			dgvSaglik.TabIndex = 6;
			// 
			// btnAnamenü
			// 
			btnAnamenü.BackColor = Color.FromArgb(24, 45, 78);
			btnAnamenü.FlatAppearance.BorderSize = 0;
			btnAnamenü.FlatStyle = FlatStyle.Flat;
			btnAnamenü.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			btnAnamenü.ForeColor = Color.White;
			btnAnamenü.Location = new Point(723, 15);
			btnAnamenü.Name = "btnAnamenü";
			btnAnamenü.Size = new Size(107, 35);
			btnAnamenü.TabIndex = 19;
			btnAnamenü.Text = "Ana Menü";
			btnAnamenü.UseVisualStyleBackColor = false;
			btnAnamenü.Click += btnAnaMenu_Click;
			// 
			// titleLabel
			// 
			titleLabel.AutoSize = true;
			titleLabel.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
			titleLabel.ForeColor = Color.FromArgb(24, 45, 78);
			titleLabel.Location = new Point(11, 8);
			titleLabel.Name = "titleLabel";
			titleLabel.Size = new Size(248, 46);
			titleLabel.TabIndex = 20;
			titleLabel.Text = "Sağlık Kayıtları";
			// 
			// pageLogo
			// 
			pageLogo.BackColor = Color.Transparent;
			pageLogo.Image = Properties.Resources.HayvanBakim;
			pageLogo.Location = new Point(674, 8);
			pageLogo.Name = "pageLogo";
			pageLogo.Size = new Size(43, 42);
			pageLogo.SizeMode = PictureBoxSizeMode.Zoom;
			pageLogo.TabIndex = 21;
			pageLogo.TabStop = false;
			// 
			// SaglikKayitlariForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.White;
			ClientSize = new Size(853, 565);
			Controls.Add(titleLabel);
			Controls.Add(pageLogo);
			Controls.Add(btnAnamenü);
			Controls.Add(dgvSaglik);
			Controls.Add(btnTemizle);
			Controls.Add(tnKaydet);
			Controls.Add(txtNotlar);
			Controls.Add(txtTedavi);
			Controls.Add(txtTeshis);
			Controls.Add(txtVeteriner);
			Controls.Add(dtpTarih);
			Controls.Add(lblNotlar);
			Controls.Add(LblTedavi);
			Controls.Add(lblTeshis);
			Controls.Add(lblVeteriner);
			Controls.Add(lblKayitTuru);
			Controls.Add(cmbKayitTürü);
			Controls.Add(cmbHayvan);
			Controls.Add(lblTarih);
			Controls.Add(label1);
			ForeColor = Color.FromArgb(24, 45, 78);
			Name = "SaglikKayitlariForm";
			Text = "Hayvan Bakım - Sağlık Kayıtları";
			Load += SaglikKayitlariForm_Load_1;
			((System.ComponentModel.ISupportInitialize)dgvSaglik).EndInit();
			((System.ComponentModel.ISupportInitialize)pageLogo).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private ComboBox cmbHayvan;
		private Label lblKayitTuru;
		private ComboBox cmbKayitTürü;
		private Label lblTarih;
		private DateTimePicker dtpTarih;
		private Label lblVeteriner;
		private TextBox txtVeteriner;
		private Label lblTeshis;
		private TextBox txtTeshis;
		private Label LblTedavi;
		private TextBox txtTedavi;
		private Label lblNotlar;
		private TextBox txtNotlar;
		private Button tnKaydet;
		private Button btnTemizle;
		private DataGridView dgvSaglik;
		private Button btnAnamenü;
		private Label titleLabel;
		private PictureBox pageLogo;
	}
}
