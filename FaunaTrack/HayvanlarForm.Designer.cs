namespace FaunaTrack
{
	partial class HayvanlarForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
			DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
			label1 = new Label();
			pageLogo = new PictureBox();
			label2 = new Label();
			label3 = new Label();
			textBox1 = new TextBox();
			comboBox1 = new ComboBox();
			label4 = new Label();
			textBox2 = new TextBox();
			label5 = new Label();
			dateTimePicker1 = new DateTimePicker();
			label6 = new Label();
			comboBox2 = new ComboBox();
			button1 = new Button();
			button2 = new Button();
			dataGridView1 = new DataGridView();
			searchLabel = new Label();
			searchBox = new TextBox();
			updateButton = new Button();
			deleteButton = new Button();
			btnAnamenü = new Button();
			label7 = new Label();
			txtYasamAlani = new TextBox();
			((System.ComponentModel.ISupportInitialize)pageLogo).BeginInit();
			((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
			label1.ForeColor = Color.FromArgb(24, 45, 78);
			label1.Location = new Point(11, 10);
			label1.Name = "label1";
			label1.Size = new Size(213, 46);
			label1.TabIndex = 0;
			label1.Text = "Hayvanlarım";
			// 
			// pageLogo
			// 
			pageLogo.BackColor = Color.Transparent;
			pageLogo.Image = Properties.Resources.HayvanBakim;
			pageLogo.Location = new Point(695, 3);
			pageLogo.Name = "pageLogo";
			pageLogo.Size = new Size(45, 56);
			pageLogo.SizeMode = PictureBoxSizeMode.Zoom;
			pageLogo.TabIndex = 15;
			pageLogo.TabStop = false;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 10.5F);
			label2.ForeColor = Color.FromArgb(24, 45, 78);
			label2.Location = new Point(11, 72);
			label2.Name = "label2";
			label2.Size = new Size(111, 25);
			label2.TabIndex = 1;
			label2.Text = "Hayvan Türü";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 10.5F);
			label3.ForeColor = Color.FromArgb(24, 45, 78);
			label3.Location = new Point(11, 116);
			label3.Name = "label3";
			label3.Size = new Size(103, 25);
			label3.TabIndex = 2;
			label3.Text = "Hayvan Adı";
			// 
			// textBox1
			// 
			textBox1.Font = new Font("Segoe UI", 10.5F);
			textBox1.ForeColor = Color.FromArgb(24, 45, 78);
			textBox1.Location = new Point(135, 116);
			textBox1.Name = "textBox1";
			textBox1.Size = new Size(140, 31);
			textBox1.TabIndex = 3;
			textBox1.TextChanged += textBox1_TextChanged;
			// 
			// comboBox1
			// 
			comboBox1.Font = new Font("Segoe UI", 10.5F);
			comboBox1.ForeColor = Color.FromArgb(24, 45, 78);
			comboBox1.FormattingEnabled = true;
			comboBox1.Items.AddRange(new object[] { "Kedi", "Köpek", "Karınca", "Aksolotl", "Kertenkele", "Yılan", "Kaplumbağa", "Kuş", "Balık (genel)", "Beta balığı", "Lepistes", "Japon balığı", "Melek balığı", "Palyaço balığı", "Tang balığı", "Karides", "Yengeç", "Salyangoz (akvaryum)", "Mercan", "Deniz anemonu", "Denizanası", "Tavşan", "Hamster", "Örümcek", "Salyangoz", "Diğer" });
			comboBox1.Location = new Point(133, 72);
			comboBox1.Name = "comboBox1";
			comboBox1.Size = new Size(142, 31);
			comboBox1.TabIndex = 4;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 10.5F);
			label4.ForeColor = Color.FromArgb(24, 45, 78);
			label4.Location = new Point(292, 72);
			label4.Name = "label4";
			label4.Size = new Size(204, 25);
			label4.TabIndex = 5;
			label4.Text = "Alt tür / Irk (isteğe bağlı)";
			// 
			// textBox2
			// 
			textBox2.Font = new Font("Segoe UI", 10.5F);
			textBox2.ForeColor = Color.FromArgb(24, 45, 78);
			textBox2.Location = new Point(502, 69);
			textBox2.Name = "textBox2";
			textBox2.Size = new Size(112, 31);
			textBox2.TabIndex = 6;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI", 10.5F);
			label5.ForeColor = Color.FromArgb(24, 45, 78);
			label5.Location = new Point(11, 164);
			label5.Name = "label5";
			label5.Size = new Size(118, 25);
			label5.TabIndex = 7;
			label5.Text = "Doğum Tarihi";
			// 
			// dateTimePicker1
			// 
			dateTimePicker1.Font = new Font("Segoe UI", 10.5F);
			dateTimePicker1.ForeColor = Color.FromArgb(24, 45, 78);
			dateTimePicker1.Format = DateTimePickerFormat.Short;
			dateTimePicker1.Location = new Point(135, 165);
			dateTimePicker1.Name = "dateTimePicker1";
			dateTimePicker1.Size = new Size(140, 31);
			dateTimePicker1.TabIndex = 8;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI", 10.5F);
			label6.ForeColor = Color.FromArgb(24, 45, 78);
			label6.Location = new Point(342, 171);
			label6.Name = "label6";
			label6.Size = new Size(73, 25);
			label6.TabIndex = 9;
			label6.Text = "Cinsiyet";
			// 
			// comboBox2
			// 
			comboBox2.BackColor = Color.White;
			comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
			comboBox2.Font = new Font("Segoe UI", 10.5F);
			comboBox2.ForeColor = Color.FromArgb(24, 45, 78);
			comboBox2.FormattingEnabled = true;
			comboBox2.Items.AddRange(new object[] { "Dişi", "Erkek", "Bilinmiyor" });
			comboBox2.Location = new Point(502, 175);
			comboBox2.Name = "comboBox2";
			comboBox2.Size = new Size(112, 31);
			comboBox2.TabIndex = 10;
			// 
			// button1
			// 
			button1.BackColor = Color.FromArgb(28, 166, 102);
			button1.FlatAppearance.BorderSize = 0;
			button1.FlatStyle = FlatStyle.Flat;
			button1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			button1.ForeColor = Color.White;
			button1.Location = new Point(722, 126);
			button1.Name = "button1";
			button1.Size = new Size(86, 33);
			button1.TabIndex = 11;
			button1.Text = "Kaydet";
			button1.UseVisualStyleBackColor = false;
			button1.Click += button1_Click;
			// 
			// button2
			// 
			button2.BackColor = Color.FromArgb(47, 111, 91);
			button2.FlatAppearance.BorderSize = 0;
			button2.FlatStyle = FlatStyle.Flat;
			button2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			button2.ForeColor = Color.White;
			button2.Location = new Point(626, 126);
			button2.Name = "button2";
			button2.Size = new Size(90, 33);
			button2.TabIndex = 12;
			button2.Text = "Temizle";
			button2.UseVisualStyleBackColor = false;
			// 
			// dataGridView1
			// 
			dataGridView1.BackgroundColor = Color.FromArgb(247, 250, 247);
			dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = Color.FromArgb(24, 45, 78);
			dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			dataGridViewCellStyle3.ForeColor = Color.White;
			dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
			dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = SystemColors.Window;
			dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F);
			dataGridViewCellStyle4.ForeColor = Color.FromArgb(24, 45, 78);
			dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(210, 232, 218);
			dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(24, 45, 78);
			dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
			dataGridView1.DefaultCellStyle = dataGridViewCellStyle4;
			dataGridView1.EnableHeadersVisualStyles = false;
			dataGridView1.Location = new Point(21, 246);
			dataGridView1.Name = "dataGridView1";
			dataGridView1.RowHeadersWidth = 51;
			dataGridView1.RowTemplate.Height = 28;
			dataGridView1.Size = new Size(809, 261);
			dataGridView1.TabIndex = 13;
			// 
			// searchLabel
			// 
			searchLabel.AutoSize = true;
			searchLabel.Font = new Font("Segoe UI", 10.5F);
			searchLabel.ForeColor = Color.FromArgb(24, 45, 78);
			searchLabel.Location = new Point(12, 212);
			searchLabel.Name = "searchLabel";
			searchLabel.Size = new Size(79, 25);
			searchLabel.TabIndex = 15;
			searchLabel.Text = "Kayıt ara";
			// 
			// searchBox
			// 
			searchBox.Font = new Font("Segoe UI", 10.5F);
			searchBox.ForeColor = Color.FromArgb(24, 45, 78);
			searchBox.Location = new Point(124, 209);
			searchBox.Name = "searchBox";
			searchBox.Size = new Size(160, 31);
			searchBox.TabIndex = 16;
			searchBox.TextChanged += searchBox_TextChanged;
			// 
			// updateButton
			// 
			updateButton.BackColor = Color.FromArgb(47, 111, 91);
			updateButton.FlatStyle = FlatStyle.Flat;
			updateButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			updateButton.ForeColor = Color.White;
			updateButton.Location = new Point(626, 171);
			updateButton.Name = "updateButton";
			updateButton.Size = new Size(90, 35);
			updateButton.TabIndex = 17;
			updateButton.Text = "Güncelle";
			updateButton.UseVisualStyleBackColor = false;
			updateButton.Click += updateButton_Click;
			// 
			// deleteButton
			// 
			deleteButton.BackColor = Color.FromArgb(174, 62, 62);
			deleteButton.FlatStyle = FlatStyle.Flat;
			deleteButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			deleteButton.ForeColor = Color.White;
			deleteButton.Location = new Point(722, 171);
			deleteButton.Name = "deleteButton";
			deleteButton.Size = new Size(86, 35);
			deleteButton.TabIndex = 18;
			deleteButton.Text = "Sil";
			deleteButton.UseVisualStyleBackColor = false;
			deleteButton.Click += deleteButton_Click;
			// 
			// btnAnamenü
			// 
			btnAnamenü.BackColor = Color.FromArgb(24, 45, 78);
			btnAnamenü.FlatAppearance.BorderSize = 0;
			btnAnamenü.FlatStyle = FlatStyle.Flat;
			btnAnamenü.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			btnAnamenü.ForeColor = Color.White;
			btnAnamenü.Location = new Point(746, 10);
			btnAnamenü.Name = "btnAnamenü";
			btnAnamenü.Size = new Size(97, 35);
			btnAnamenü.TabIndex = 14;
			btnAnamenü.Text = "Ana Menü";
			btnAnamenü.UseVisualStyleBackColor = false;
			btnAnamenü.Click += btnAnaMenu_Click;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI", 10.5F);
			label7.ForeColor = Color.FromArgb(24, 45, 78);
			label7.Location = new Point(332, 126);
			label7.Name = "label7";
			label7.Size = new Size(106, 25);
			label7.TabIndex = 5;
			label7.Text = "Yaşam Alanı";
			// 
			// txtYasamAlani
			// 
			txtYasamAlani.Font = new Font("Segoe UI", 10.5F);
			txtYasamAlani.ForeColor = Color.FromArgb(24, 45, 78);
			txtYasamAlani.Location = new Point(502, 126);
			txtYasamAlani.Name = "txtYasamAlani";
			txtYasamAlani.Size = new Size(112, 31);
			txtYasamAlani.TabIndex = 6;
			// 
			// HayvanlarForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.White;
			ClientSize = new Size(853, 565);
			Controls.Add(btnAnamenü);
			Controls.Add(dataGridView1);
			Controls.Add(searchLabel);
			Controls.Add(searchBox);
			Controls.Add(updateButton);
			Controls.Add(deleteButton);
			Controls.Add(button2);
			Controls.Add(button1);
			Controls.Add(comboBox2);
			Controls.Add(label6);
			Controls.Add(dateTimePicker1);
			Controls.Add(label5);
			Controls.Add(txtYasamAlani);
			Controls.Add(textBox2);
			Controls.Add(label7);
			Controls.Add(label4);
			Controls.Add(comboBox1);
			Controls.Add(textBox1);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(pageLogo);
			Controls.Add(label1);
			ForeColor = Color.FromArgb(24, 45, 78);
			Name = "HayvanlarForm";
			Text = "Hayvan Bakım - Hayvanlarım";
			Load += HayvanlarForm_Load_1;
			((System.ComponentModel.ISupportInitialize)pageLogo).EndInit();
			((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
private PictureBox pageLogo;
		private Label label2;
		private Label label3;
		private TextBox textBox1;
		private ComboBox comboBox1;
		private Label label4;
		private TextBox textBox2;
		private Label label5;
		private DateTimePicker dateTimePicker1;
		private Label label6;
		private ComboBox comboBox2;
		private Button button1;
		private Button button2;
		private DataGridView dataGridView1;
		private Label searchLabel;
		private TextBox searchBox;
		private Button updateButton;
		private Button deleteButton;
		private Button btnAnamenü;
		private Label label7;
		private TextBox txtYasamAlani;
	}
}

