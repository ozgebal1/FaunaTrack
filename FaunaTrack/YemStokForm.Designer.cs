#nullable enable
namespace FaunaTrack;

partial class YemStokForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label titleLabel = null!; private PictureBox pageLogo = null!; private Label foodLabel = null!; private Label amountLabel = null!;
    private Label unitLabel = null!; private Label minimumLabel = null!; private Label expiryLabel = null!; private Label noteLabel = null!;
    private Label animalLabel = null!; private ComboBox animalBox = null!;
    private TextBox foodBox = null!; private NumericUpDown amountBox = null!; private ComboBox unitBox = null!;
    private NumericUpDown minimumBox = null!; private DateTimePicker expiryBox = null!; private TextBox noteBox = null!;
    private Button saveButton = null!; private Button useButton = null!; private Button clearButton = null!; private Button btnAnamenü = null!; private DataGridView grid = null!;
    protected override void Dispose(bool disposing) { if (disposing && components is not null) components.Dispose(); base.Dispose(disposing); }
	private void InitializeComponent()
	{
		DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
		titleLabel = new Label();
		pageLogo = new PictureBox();
		foodLabel = new Label();
		amountLabel = new Label();
		unitLabel = new Label();
		minimumLabel = new Label();
		expiryLabel = new Label();
		noteLabel = new Label();
		animalLabel = new Label();
		animalBox = new ComboBox();
		foodBox = new TextBox();
		amountBox = new NumericUpDown();
		unitBox = new ComboBox();
		minimumBox = new NumericUpDown();
		expiryBox = new DateTimePicker();
		noteBox = new TextBox();
		saveButton = new Button();
		useButton = new Button();
		clearButton = new Button();
		btnAnamenü = new Button();
		grid = new DataGridView();
		((System.ComponentModel.ISupportInitialize)pageLogo).BeginInit();
		((System.ComponentModel.ISupportInitialize)amountBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)minimumBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)grid).BeginInit();
		SuspendLayout();
		// 
		// titleLabel
		// 
		titleLabel.AutoSize = true;
		titleLabel.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
		titleLabel.ForeColor = Color.FromArgb(24, 45, 78);
		titleLabel.Location = new Point(12, 12);
		titleLabel.Name = "titleLabel";
		titleLabel.Size = new Size(206, 46);
		titleLabel.TabIndex = 1;
		titleLabel.Text = "Yem ve Stok";
		// 
		// pageLogo
		// 
		pageLogo.BackColor = Color.Transparent;
		pageLogo.Image = Properties.Resources.HayvanBakim;
		pageLogo.Location = new Point(778, 10);
		pageLogo.Name = "pageLogo";
		pageLogo.Size = new Size(48, 48);
		pageLogo.SizeMode = PictureBoxSizeMode.Zoom;
		pageLogo.TabIndex = 2;
		pageLogo.TabStop = false;
		// 
		// foodLabel
		// 
		foodLabel.AutoSize = true;
		foodLabel.Font = new Font("Segoe UI", 10.5F);
		foodLabel.ForeColor = Color.FromArgb(24, 45, 78);
		foodLabel.Location = new Point(19, 128);
		foodLabel.Name = "foodLabel";
		foodLabel.Size = new Size(112, 25);
		foodLabel.TabIndex = 2;
		foodLabel.Text = "Yem / Mama";
		// 
		// amountLabel
		// 
		amountLabel.AutoSize = true;
		amountLabel.Font = new Font("Segoe UI", 10.5F);
		amountLabel.ForeColor = Color.FromArgb(24, 45, 78);
		amountLabel.Location = new Point(405, 68);
		amountLabel.Name = "amountLabel";
		amountLabel.Size = new Size(62, 25);
		amountLabel.TabIndex = 4;
		amountLabel.Text = "Miktar";
		// 
		// unitLabel
		// 
		unitLabel.AutoSize = true;
		unitLabel.Font = new Font("Segoe UI", 10.5F);
		unitLabel.ForeColor = Color.FromArgb(24, 45, 78);
		unitLabel.Location = new Point(415, 180);
		unitLabel.Name = "unitLabel";
		unitLabel.Size = new Size(52, 25);
		unitLabel.TabIndex = 6;
		unitLabel.Text = "Birim";
		// 
		// minimumLabel
		// 
		minimumLabel.AutoSize = true;
		minimumLabel.Font = new Font("Segoe UI", 10.5F);
		minimumLabel.ForeColor = Color.FromArgb(24, 45, 78);
		minimumLabel.Location = new Point(350, 119);
		minimumLabel.Name = "minimumLabel";
		minimumLabel.Size = new Size(117, 25);
		minimumLabel.TabIndex = 8;
		minimumLabel.Text = "Uyarı alt sınırı";
		// 
		// expiryLabel
		// 
		expiryLabel.AutoSize = true;
		expiryLabel.Font = new Font("Segoe UI", 10.5F);
		expiryLabel.ForeColor = Color.FromArgb(24, 45, 78);
		expiryLabel.Location = new Point(12, 177);
		expiryLabel.Name = "expiryLabel";
		expiryLabel.Size = new Size(119, 25);
		expiryLabel.TabIndex = 10;
		expiryLabel.Text = "Son kullanma";
		// 
		// noteLabel
		// 
		noteLabel.AutoSize = true;
		noteLabel.Font = new Font("Segoe UI", 10.5F);
		noteLabel.ForeColor = Color.FromArgb(24, 45, 78);
		noteLabel.Location = new Point(54, 217);
		noteLabel.Name = "noteLabel";
		noteLabel.Size = new Size(42, 25);
		noteLabel.TabIndex = 12;
		noteLabel.Text = "Not";
		// 
		// animalLabel
		// 
		animalLabel.AutoSize = true;
		animalLabel.Font = new Font("Segoe UI", 10.5F);
		animalLabel.ForeColor = Color.FromArgb(24, 45, 78);
		animalLabel.Location = new Point(12, 78);
		animalLabel.Name = "animalLabel";
		animalLabel.Size = new Size(128, 25);
		animalLabel.TabIndex = 18;
		animalLabel.Text = "Hangi hayvan?";
		// 
		// animalBox
		// 
		animalBox.DropDownStyle = ComboBoxStyle.DropDownList;
		animalBox.Font = new Font("Segoe UI", 10.5F);
		animalBox.ForeColor = Color.FromArgb(24, 45, 78);
		animalBox.Location = new Point(146, 78);
		animalBox.Name = "animalBox";
		animalBox.Size = new Size(137, 31);
		animalBox.TabIndex = 19;
		// 
		// foodBox
		// 
		foodBox.Font = new Font("Segoe UI", 10.5F);
		foodBox.ForeColor = Color.FromArgb(24, 45, 78);
		foodBox.Location = new Point(146, 128);
		foodBox.Name = "foodBox";
		foodBox.Size = new Size(137, 31);
		foodBox.TabIndex = 3;
		// 
		// amountBox
		// 
		amountBox.DecimalPlaces = 2;
		amountBox.Font = new Font("Segoe UI", 10.5F);
		amountBox.ForeColor = Color.FromArgb(24, 45, 78);
		amountBox.Location = new Point(492, 62);
		amountBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
		amountBox.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
		amountBox.Name = "amountBox";
		amountBox.Size = new Size(130, 31);
		amountBox.TabIndex = 5;
		amountBox.Value = new decimal(new int[] { 1, 0, 0, 0 });
		// 
		// unitBox
		// 
		unitBox.DropDownStyle = ComboBoxStyle.DropDownList;
		unitBox.Font = new Font("Segoe UI", 10.5F);
		unitBox.ForeColor = Color.FromArgb(24, 45, 78);
		unitBox.Items.AddRange(new object[] { "gram", "kg", "ml", "litre", "adet", "paket", "kutu" });
		unitBox.Location = new Point(492, 171);
		unitBox.Name = "unitBox";
		unitBox.Size = new Size(130, 31);
		unitBox.TabIndex = 7;
		// 
		// minimumBox
		// 
		minimumBox.DecimalPlaces = 2;
		minimumBox.Font = new Font("Segoe UI", 10.5F);
		minimumBox.ForeColor = Color.FromArgb(24, 45, 78);
		minimumBox.Location = new Point(492, 114);
		minimumBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
		minimumBox.Name = "minimumBox";
		minimumBox.Size = new Size(130, 31);
		minimumBox.TabIndex = 9;
		// 
		// expiryBox
		// 
		expiryBox.Checked = false;
		expiryBox.Font = new Font("Segoe UI", 10.5F);
		expiryBox.ForeColor = Color.FromArgb(24, 45, 78);
		expiryBox.Format = DateTimePickerFormat.Short;
		expiryBox.Location = new Point(146, 177);
		expiryBox.Name = "expiryBox";
		expiryBox.ShowCheckBox = true;
		expiryBox.Size = new Size(158, 31);
		expiryBox.TabIndex = 11;
		// 
		// noteBox
		// 
		noteBox.BackColor = Color.FromArgb(186, 231, 204);
		noteBox.Font = new Font("Segoe UI", 10.5F);
		noteBox.ForeColor = Color.FromArgb(24, 45, 78);
		noteBox.Location = new Point(144, 214);
		noteBox.Multiline = true;
		noteBox.Name = "noteBox";
		noteBox.ScrollBars = ScrollBars.Vertical;
		noteBox.Size = new Size(172, 40);
		noteBox.TabIndex = 13;
		// 
		// saveButton
		// 
		saveButton.BackColor = Color.FromArgb(28, 166, 102);
		saveButton.FlatAppearance.BorderSize = 0;
		saveButton.FlatStyle = FlatStyle.Flat;
		saveButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		saveButton.ForeColor = Color.White;
		saveButton.Location = new Point(339, 220);
		saveButton.Name = "saveButton";
		saveButton.Size = new Size(117, 34);
		saveButton.TabIndex = 14;
		saveButton.Text = "Stok Ekle";
		saveButton.UseVisualStyleBackColor = false;
		saveButton.Click += saveButton_Click;
		// 
		// useButton
		// 
		useButton.BackColor = Color.FromArgb(47, 111, 91);
		useButton.FlatAppearance.BorderSize = 0;
		useButton.FlatStyle = FlatStyle.Flat;
		useButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		useButton.ForeColor = Color.White;
		useButton.Location = new Point(471, 220);
		useButton.Name = "useButton";
		useButton.Size = new Size(117, 34);
		useButton.TabIndex = 15;
		useButton.Text = "Stoktan Düş";
		useButton.UseVisualStyleBackColor = false;
		useButton.Click += useButton_Click;
		// 
		// clearButton
		// 
		clearButton.BackColor = Color.FromArgb(47, 111, 91);
		clearButton.FlatAppearance.BorderSize = 0;
		clearButton.FlatStyle = FlatStyle.Flat;
		clearButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		clearButton.ForeColor = Color.White;
		clearButton.Location = new Point(605, 220);
		clearButton.Name = "clearButton";
		clearButton.Size = new Size(117, 34);
		clearButton.TabIndex = 16;
		clearButton.Text = "Temizle";
		clearButton.UseVisualStyleBackColor = false;
		clearButton.Click += clearButton_Click;
		// 
		// btnAnamenü
		// 
		btnAnamenü.BackColor = Color.FromArgb(24, 45, 78);
		btnAnamenü.FlatAppearance.BorderSize = 0;
		btnAnamenü.FlatStyle = FlatStyle.Flat;
		btnAnamenü.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		btnAnamenü.ForeColor = Color.White;
		btnAnamenü.Location = new Point(832, 12);
		btnAnamenü.Name = "btnAnamenü";
		btnAnamenü.Size = new Size(116, 40);
		btnAnamenü.TabIndex = 0;
		btnAnamenü.Text = "Ana Menü";
		btnAnamenü.UseVisualStyleBackColor = false;
		btnAnamenü.Click += btnAnaMenu_Click;
		// 
		// grid
		// 
		grid.AllowUserToAddRows = false;
		grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		grid.BackgroundColor = Color.FromArgb(247, 250, 247);
		dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = Color.FromArgb(24, 45, 78);
		dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		dataGridViewCellStyle3.ForeColor = Color.White;
		dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
		grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		grid.ColumnHeadersHeight = 29;
		dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = SystemColors.Window;
		dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F);
		dataGridViewCellStyle4.ForeColor = Color.FromArgb(24, 45, 78);
		dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(210, 232, 218);
		dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(24, 45, 78);
		dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
		grid.DefaultCellStyle = dataGridViewCellStyle4;
		grid.EnableHeadersVisualStyles = false;
		grid.Location = new Point(24, 260);
		grid.Name = "grid";
		grid.ReadOnly = true;
		grid.RowHeadersWidth = 51;
		grid.RowTemplate.Height = 28;
		grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		grid.Size = new Size(910, 365);
		grid.TabIndex = 17;
		// 
		// YemStokForm
		// 
		BackColor = Color.White;
		ClientSize = new Size(960, 650);
		Controls.Add(btnAnamenü);
		Controls.Add(titleLabel);
		Controls.Add(pageLogo);
		Controls.Add(foodLabel);
		Controls.Add(foodBox);
		Controls.Add(amountLabel);
		Controls.Add(amountBox);
		Controls.Add(unitLabel);
		Controls.Add(unitBox);
		Controls.Add(minimumLabel);
		Controls.Add(minimumBox);
		Controls.Add(expiryLabel);
		Controls.Add(expiryBox);
		Controls.Add(noteLabel);
		Controls.Add(noteBox);
		Controls.Add(animalLabel);
		Controls.Add(animalBox);
		Controls.Add(saveButton);
		Controls.Add(useButton);
		Controls.Add(clearButton);
		Controls.Add(grid);
		ForeColor = Color.FromArgb(24, 45, 78);
		Name = "YemStokForm";
		StartPosition = FormStartPosition.CenterParent;
		Text = "Hayvan Bakım - Yem ve Stok";
		((System.ComponentModel.ISupportInitialize)pageLogo).EndInit();
		((System.ComponentModel.ISupportInitialize)amountBox).EndInit();
		((System.ComponentModel.ISupportInitialize)minimumBox).EndInit();
		((System.ComponentModel.ISupportInitialize)grid).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
