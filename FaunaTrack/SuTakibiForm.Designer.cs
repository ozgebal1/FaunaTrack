namespace FaunaTrack
{
	partial class SuTakibiForm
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
			DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
			DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
			btnAnamenü = new Button();
			titleLabel = new Label();
			pageLogo = new PictureBox();
			comboBox1 = new ComboBox();
			comboBox2 = new ComboBox();
			label2 = new Label();
			label3 = new Label();
			dateTimePicker1 = new DateTimePicker();
			label1 = new Label();
			dateTimePicker2 = new DateTimePicker();
			label5 = new Label();
			numericUpDown1 = new NumericUpDown();
			label6 = new Label();
			clearButton = new Button();
			saveButton = new Button();
			noteBox = new TextBox();
			label7 = new Label();
			grid = new DataGridView();
			((System.ComponentModel.ISupportInitialize)pageLogo).BeginInit();
			((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
			((System.ComponentModel.ISupportInitialize)grid).BeginInit();
			SuspendLayout();
			// 
			// btnAnamenü
			// 
			btnAnamenü.BackColor = Color.FromArgb(24, 45, 78);
			btnAnamenü.FlatAppearance.BorderSize = 0;
			btnAnamenü.FlatStyle = FlatStyle.Flat;
			btnAnamenü.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			btnAnamenü.ForeColor = Color.White;
			btnAnamenü.Location = new Point(735, 10);
			btnAnamenü.Name = "btnAnamenü";
			btnAnamenü.Size = new Size(108, 35);
			btnAnamenü.TabIndex = 19;
			btnAnamenü.Text = "Ana Menü";
			btnAnamenü.UseVisualStyleBackColor = false;
			btnAnamenü.Click += button5_Click;
			// 
			// titleLabel
			// 
			titleLabel.AutoSize = true;
			titleLabel.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
			titleLabel.ForeColor = Color.FromArgb(24, 45, 78);
			titleLabel.Location = new Point(11, 3);
			titleLabel.Name = "titleLabel";
			titleLabel.Size = new Size(158, 46);
			titleLabel.TabIndex = 31;
			titleLabel.Text = "Su Takibi";
			// 
			// pageLogo
			// 
			pageLogo.BackColor = Color.Transparent;
			pageLogo.Image = Properties.Resources.HayvanBakim;
			pageLogo.Location = new Point(687, 7);
			pageLogo.Name = "pageLogo";
			pageLogo.Size = new Size(43, 42);
			pageLogo.SizeMode = PictureBoxSizeMode.Zoom;
			pageLogo.TabIndex = 32;
			pageLogo.TabStop = false;
			// 
			// comboBox1
			// 
			comboBox1.Font = new Font("Segoe UI", 10.5F);
			comboBox1.ForeColor = Color.FromArgb(24, 45, 78);
			comboBox1.FormattingEnabled = true;
			comboBox1.Location = new Point(112, 51);
			comboBox1.Name = "comboBox1";
			comboBox1.Size = new Size(135, 31);
			comboBox1.TabIndex = 22;
			// 
			// comboBox2
			// 
			comboBox2.Font = new Font("Segoe UI", 10.5F);
			comboBox2.ForeColor = Color.FromArgb(24, 45, 78);
			comboBox2.FormattingEnabled = true;
			comboBox2.Items.AddRange(new object[] { "Su değişimi", "", "Su ekleme", "", "Su kabı temizliği" });
			comboBox2.Location = new Point(112, 99);
			comboBox2.Name = "comboBox2";
			comboBox2.Size = new Size(135, 31);
			comboBox2.TabIndex = 23;
			comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
			// 
			// label2
			// 
			label2.Font = new Font("Segoe UI", 10.5F);
			label2.ForeColor = Color.FromArgb(24, 45, 78);
			label2.Location = new Point(281, 151);
			label2.Name = "label2";
			label2.Size = new Size(45, 24);
			label2.TabIndex = 20;
			label2.Text = "Not";
			// 
			// label3
			// 
			label3.Font = new Font("Segoe UI", 10.5F);
			label3.ForeColor = Color.FromArgb(24, 45, 78);
			label3.Location = new Point(11, 99);
			label3.Name = "label3";
			label3.Size = new Size(84, 24);
			label3.TabIndex = 20;
			label3.Text = "Su İşlemi";
			// 
			// dateTimePicker1
			// 
			dateTimePicker1.Font = new Font("Segoe UI", 10.5F);
			dateTimePicker1.ForeColor = Color.FromArgb(24, 45, 78);
			dateTimePicker1.Location = new Point(340, 53);
			dateTimePicker1.Name = "dateTimePicker1";
			dateTimePicker1.Size = new Size(223, 31);
			dateTimePicker1.TabIndex = 24;
			// 
			// label1
			// 
			label1.Font = new Font("Segoe UI", 10.5F);
			label1.ForeColor = Color.FromArgb(24, 45, 78);
			label1.Location = new Point(276, 50);
			label1.Name = "label1";
			label1.Size = new Size(50, 24);
			label1.TabIndex = 20;
			label1.Text = "Tarih";
			// 
			// dateTimePicker2
			// 
			dateTimePicker2.Font = new Font("Segoe UI", 10.5F);
			dateTimePicker2.ForeColor = Color.FromArgb(24, 45, 78);
			dateTimePicker2.Format = DateTimePickerFormat.Time;
			dateTimePicker2.Location = new Point(340, 97);
			dateTimePicker2.Name = "dateTimePicker2";
			dateTimePicker2.ShowUpDown = true;
			dateTimePicker2.Size = new Size(223, 31);
			dateTimePicker2.TabIndex = 25;
			// 
			// label5
			// 
			label5.Font = new Font("Segoe UI", 10.5F);
			label5.ForeColor = Color.FromArgb(24, 45, 78);
			label5.Location = new Point(11, 151);
			label5.Name = "label5";
			label5.Size = new Size(84, 24);
			label5.TabIndex = 20;
			label5.Text = "Su Miktarı";
			// 
			// numericUpDown1
			// 
			numericUpDown1.Font = new Font("Segoe UI", 10.5F);
			numericUpDown1.ForeColor = Color.FromArgb(24, 45, 78);
			numericUpDown1.Location = new Point(113, 151);
			numericUpDown1.Name = "numericUpDown1";
			numericUpDown1.Size = new Size(133, 31);
			numericUpDown1.TabIndex = 26;
			// 
			// label6
			// 
			label6.Font = new Font("Segoe UI", 10.5F);
			label6.ForeColor = Color.FromArgb(24, 45, 78);
			label6.Location = new Point(276, 99);
			label6.Name = "label6";
			label6.Size = new Size(50, 24);
			label6.TabIndex = 20;
			label6.Text = "Saat";
			// 
			// clearButton
			// 
			clearButton.BackColor = Color.FromArgb(47, 111, 91);
			clearButton.FlatAppearance.BorderSize = 0;
			clearButton.FlatStyle = FlatStyle.Flat;
			clearButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			clearButton.ForeColor = Color.White;
			clearButton.Location = new Point(596, 146);
			clearButton.Name = "clearButton";
			clearButton.Size = new Size(80, 30);
			clearButton.TabIndex = 27;
			clearButton.Text = "Temizle";
			clearButton.UseVisualStyleBackColor = false;
			// 
			// saveButton
			// 
			saveButton.BackColor = Color.FromArgb(28, 166, 102);
			saveButton.FlatAppearance.BorderSize = 0;
			saveButton.FlatStyle = FlatStyle.Flat;
			saveButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			saveButton.ForeColor = Color.White;
			saveButton.Location = new Point(687, 146);
			saveButton.Name = "saveButton";
			saveButton.Size = new Size(80, 30);
			saveButton.TabIndex = 28;
			saveButton.Text = "Kaydet";
			saveButton.UseVisualStyleBackColor = false;
			// 
			// noteBox
			// 
			noteBox.BackColor = Color.FromArgb(186, 231, 204);
			noteBox.Font = new Font("Segoe UI", 10.5F);
			noteBox.ForeColor = Color.FromArgb(24, 45, 78);
			noteBox.Location = new Point(340, 140);
			noteBox.Multiline = true;
			noteBox.Name = "noteBox";
			noteBox.ScrollBars = ScrollBars.Vertical;
			noteBox.Size = new Size(232, 44);
			noteBox.TabIndex = 29;
			// 
			// label7
			// 
			label7.Font = new Font("Segoe UI", 10.5F);
			label7.ForeColor = Color.FromArgb(24, 45, 78);
			label7.Location = new Point(11, 51);
			label7.Name = "label7";
			label7.Size = new Size(76, 24);
			label7.TabIndex = 20;
			label7.Text = "Hayvan";
			// 
			// grid
			// 
			grid.AllowUserToAddRows = false;
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			grid.BackgroundColor = Color.FromArgb(247, 250, 247);
			dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 45, 78);
			dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			dataGridViewCellStyle1.ForeColor = Color.White;
			dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
			dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
			dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
			grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
			grid.ColumnHeadersHeight = 29;
			dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = SystemColors.Window;
			dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
			dataGridViewCellStyle2.ForeColor = Color.FromArgb(24, 45, 78);
			dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(210, 232, 218);
			dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 45, 78);
			dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
			grid.DefaultCellStyle = dataGridViewCellStyle2;
			grid.EnableHeadersVisualStyles = false;
			grid.Location = new Point(21, 205);
			grid.Name = "grid";
			grid.ReadOnly = true;
			grid.RowHeadersWidth = 51;
			grid.RowTemplate.Height = 28;
			grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grid.Size = new Size(809, 322);
			grid.TabIndex = 30;
			// 
			// SuTakibiForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.White;
			ClientSize = new Size(853, 565);
			Controls.Add(titleLabel);
			Controls.Add(pageLogo);
			Controls.Add(grid);
			Controls.Add(noteBox);
			Controls.Add(saveButton);
			Controls.Add(clearButton);
			Controls.Add(numericUpDown1);
			Controls.Add(dateTimePicker2);
			Controls.Add(dateTimePicker1);
			Controls.Add(comboBox2);
			Controls.Add(comboBox1);
			Controls.Add(label5);
			Controls.Add(label6);
			Controls.Add(label1);
			Controls.Add(label7);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(btnAnamenü);
			ForeColor = Color.FromArgb(24, 45, 78);
			Name = "SuTakibiForm";
			Text = "Hayvan Bakım - Su Takibi";
			((System.ComponentModel.ISupportInitialize)pageLogo).EndInit();
			((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
			((System.ComponentModel.ISupportInitialize)grid).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Button btnAnamenü;
		private Label titleLabel;
		private PictureBox pageLogo;
		private ComboBox comboBox1;
		private ComboBox comboBox2;
		private Label label2;
		private Label label3;
		private DateTimePicker dateTimePicker1;
		private Label label1;
		private DateTimePicker dateTimePicker2;
		private Label label5;
		private NumericUpDown numericUpDown1;
		private Label label6;
		private Button clearButton;
		private Button saveButton;
		private TextBox noteBox;
		private Label label7;
		private DataGridView grid;
	}
}
