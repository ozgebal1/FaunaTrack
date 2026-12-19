namespace FaunaTrack
{
	partial class OrtamTakibi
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
			label7 = new Label();
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			label4 = new Label();
			label5 = new Label();
			comboBox1 = new ComboBox();
			label6 = new Label();
			comboBox2 = new ComboBox();
			dateTimePicker1 = new DateTimePicker();
			dateTimePicker2 = new DateTimePicker();
			numericUpDown1 = new NumericUpDown();
			numericUpDown2 = new NumericUpDown();
			clearButton = new Button();
			saveButton = new Button();
			noteBox = new TextBox();
			grid = new DataGridView();
			((System.ComponentModel.ISupportInitialize)pageLogo).BeginInit();
			((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
			((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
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
			btnAnamenü.Location = new Point(747, 10);
			btnAnamenü.Name = "btnAnamenü";
			btnAnamenü.Size = new Size(96, 37);
			btnAnamenü.TabIndex = 20;
			btnAnamenü.Text = "Ana Menü";
			btnAnamenü.UseVisualStyleBackColor = false;
			// 
			// titleLabel
			// 
			titleLabel.AutoSize = true;
			titleLabel.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
			titleLabel.ForeColor = Color.FromArgb(24, 45, 78);
			titleLabel.Location = new Point(11, 8);
			titleLabel.Name = "titleLabel";
			titleLabel.Size = new Size(219, 46);
			titleLabel.TabIndex = 29;
			titleLabel.Text = "Ortam Takibi";
			// 
			// pageLogo
			// 
			pageLogo.BackColor = Color.Transparent;
			pageLogo.Image = Properties.Resources.HayvanBakim;
			pageLogo.Location = new Point(699, 8);
			pageLogo.Name = "pageLogo";
			pageLogo.Size = new Size(43, 42);
			pageLogo.SizeMode = PictureBoxSizeMode.Zoom;
			pageLogo.TabIndex = 30;
			pageLogo.TabStop = false;
			// 
			// label7
			// 
			label7.Font = new Font("Segoe UI", 10.5F);
			label7.ForeColor = Color.FromArgb(24, 45, 78);
			label7.Location = new Point(11, 66);
			label7.Name = "label7";
			label7.Size = new Size(149, 24);
			label7.TabIndex = 21;
			label7.Text = "Ortam/Yaşam Alanı";
			// 
			// label1
			// 
			label1.Font = new Font("Segoe UI", 10.5F);
			label1.ForeColor = Color.FromArgb(24, 45, 78);
			label1.Location = new Point(11, 117);
			label1.Name = "label1";
			label1.Size = new Size(47, 24);
			label1.TabIndex = 21;
			label1.Text = "Tarih";
			// 
			// label2
			// 
			label2.Font = new Font("Segoe UI", 10.5F);
			label2.ForeColor = Color.FromArgb(24, 45, 78);
			label2.Location = new Point(11, 157);
			label2.Name = "label2";
			label2.Size = new Size(47, 24);
			label2.TabIndex = 21;
			label2.Text = "Saat";
			// 
			// label3
			// 
			label3.Font = new Font("Segoe UI", 10.5F);
			label3.ForeColor = Color.FromArgb(24, 45, 78);
			label3.Location = new Point(411, 66);
			label3.Name = "label3";
			label3.Size = new Size(101, 24);
			label3.TabIndex = 21;
			label3.Text = "Sıcaklık (°C)";
			// 
			// label4
			// 
			label4.Font = new Font("Segoe UI", 10.5F);
			label4.ForeColor = Color.FromArgb(24, 45, 78);
			label4.Location = new Point(410, 117);
			label4.Name = "label4";
			label4.Size = new Size(85, 24);
			label4.TabIndex = 21;
			label4.Text = "Nem (%)";
			// 
			// label5
			// 
			label5.Font = new Font("Segoe UI", 10.5F);
			label5.ForeColor = Color.FromArgb(24, 45, 78);
			label5.Location = new Point(411, 164);
			label5.Name = "label5";
			label5.Size = new Size(47, 24);
			label5.TabIndex = 21;
			label5.Text = "Not";
			// 
			// comboBox1
			// 
			comboBox1.Font = new Font("Segoe UI", 10.5F);
			comboBox1.ForeColor = Color.FromArgb(24, 45, 78);
			comboBox1.FormattingEnabled = true;
			comboBox1.Location = new Point(165, 68);
			comboBox1.Name = "comboBox1";
			comboBox1.Size = new Size(228, 31);
			comboBox1.TabIndex = 22;
			// 
			// label6
			// 
			label6.Font = new Font("Segoe UI", 10.5F);
			label6.ForeColor = Color.FromArgb(24, 45, 78);
			label6.Location = new Point(11, 203);
			label6.Name = "label6";
			label6.Size = new Size(132, 24);
			label6.TabIndex = 21;
			label6.Text = "Temizlik Durumu";
			// 
			// comboBox2
			// 
			comboBox2.Font = new Font("Segoe UI", 10.5F);
			comboBox2.ForeColor = Color.FromArgb(24, 45, 78);
			comboBox2.FormattingEnabled = true;
			comboBox2.Location = new Point(165, 203);
			comboBox2.Name = "comboBox2";
			comboBox2.Size = new Size(228, 31);
			comboBox2.TabIndex = 22;
			// 
			// dateTimePicker1
			// 
			dateTimePicker1.Font = new Font("Segoe UI", 10.5F);
			dateTimePicker1.ForeColor = Color.FromArgb(24, 45, 78);
			dateTimePicker1.Location = new Point(166, 111);
			dateTimePicker1.Name = "dateTimePicker1";
			dateTimePicker1.Size = new Size(227, 31);
			dateTimePicker1.TabIndex = 23;
			// 
			// dateTimePicker2
			// 
			dateTimePicker2.Font = new Font("Segoe UI", 10.5F);
			dateTimePicker2.ForeColor = Color.FromArgb(24, 45, 78);
			dateTimePicker2.Location = new Point(165, 157);
			dateTimePicker2.Name = "dateTimePicker2";
			dateTimePicker2.Size = new Size(228, 31);
			dateTimePicker2.TabIndex = 23;
			// 
			// numericUpDown1
			// 
			numericUpDown1.Font = new Font("Segoe UI", 10.5F);
			numericUpDown1.ForeColor = Color.FromArgb(24, 45, 78);
			numericUpDown1.Location = new Point(500, 68);
			numericUpDown1.Name = "numericUpDown1";
			numericUpDown1.Size = new Size(140, 31);
			numericUpDown1.TabIndex = 24;
			// 
			// numericUpDown2
			// 
			numericUpDown2.Font = new Font("Segoe UI", 10.5F);
			numericUpDown2.ForeColor = Color.FromArgb(24, 45, 78);
			numericUpDown2.Location = new Point(500, 115);
			numericUpDown2.Name = "numericUpDown2";
			numericUpDown2.Size = new Size(140, 31);
			numericUpDown2.TabIndex = 24;
			// 
			// clearButton
			// 
			clearButton.BackColor = Color.FromArgb(47, 111, 91);
			clearButton.FlatAppearance.BorderSize = 0;
			clearButton.FlatStyle = FlatStyle.Flat;
			clearButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
			clearButton.ForeColor = Color.White;
			clearButton.Location = new Point(500, 203);
			clearButton.Name = "clearButton";
			clearButton.Size = new Size(84, 30);
			clearButton.TabIndex = 25;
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
			saveButton.Location = new Point(590, 203);
			saveButton.Name = "saveButton";
			saveButton.Size = new Size(84, 30);
			saveButton.TabIndex = 26;
			saveButton.Text = "Kaydet";
			saveButton.UseVisualStyleBackColor = false;
			// 
			// noteBox
			// 
			noteBox.BackColor = Color.FromArgb(186, 231, 204);
			noteBox.Font = new Font("Segoe UI", 10.5F);
			noteBox.ForeColor = Color.FromArgb(24, 45, 78);
			noteBox.Location = new Point(500, 154);
			noteBox.Multiline = true;
			noteBox.Name = "noteBox";
			noteBox.ScrollBars = ScrollBars.Vertical;
			noteBox.Size = new Size(140, 38);
			noteBox.TabIndex = 27;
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
			grid.Location = new Point(21, 264);
			grid.Name = "grid";
			grid.ReadOnly = true;
			grid.RowHeadersWidth = 51;
			grid.RowTemplate.Height = 28;
			grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grid.Size = new Size(809, 287);
			grid.TabIndex = 28;
			// 
			// OrtamTakibi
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
			Controls.Add(numericUpDown2);
			Controls.Add(numericUpDown1);
			Controls.Add(dateTimePicker2);
			Controls.Add(dateTimePicker1);
			Controls.Add(comboBox2);
			Controls.Add(comboBox1);
			Controls.Add(label5);
			Controls.Add(label6);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Controls.Add(label7);
			Controls.Add(btnAnamenü);
			ForeColor = Color.FromArgb(24, 45, 78);
			Name = "OrtamTakibi";
			Text = "ve";
			((System.ComponentModel.ISupportInitialize)pageLogo).EndInit();
			((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
			((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
			((System.ComponentModel.ISupportInitialize)grid).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Button btnAnamenü;
		private Label titleLabel;
		private PictureBox pageLogo;
		private Label label7;
		private Label label1;
		private Label label2;
		private Label label3;
		private Label label4;
		private Label label5;
		private ComboBox comboBox1;
		private Label label6;
		private ComboBox comboBox2;
		private DateTimePicker dateTimePicker1;
		private DateTimePicker dateTimePicker2;
		private NumericUpDown numericUpDown1;
		private NumericUpDown numericUpDown2;
		private Button clearButton;
		private Button saveButton;
		private TextBox noteBox;
		private DataGridView grid;
	}
}
