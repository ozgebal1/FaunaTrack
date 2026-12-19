#nullable enable
namespace FaunaTrack;

partial class BeslenmeTakibiForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label titleLabel = null!; private PictureBox pageLogo = null!;
    private Label animalLabel = null!;
    private Label foodLabel = null!;
    private Label amountLabel = null!;
    private Label unitLabel = null!;
    private Label dateLabel = null!;
    private Label timeLabel = null!;
    private Label noteLabel = null!;
    private ComboBox animalBox = null!;
    private TextBox foodBox = null!;
    private NumericUpDown amountBox = null!;
    private ComboBox unitBox = null!;
    private DateTimePicker dateBox = null!;
    private DateTimePicker timeBox = null!;
    private TextBox noteBox = null!;
    private Button saveButton = null!;
    private Button clearButton = null!;
    private DataGridView grid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null) components.Dispose();
        base.Dispose(disposing);
    }

	private void InitializeComponent()
	{
		DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
		titleLabel = new Label();
		pageLogo = new PictureBox();
		animalLabel = new Label();
		foodLabel = new Label();
		amountLabel = new Label();
		unitLabel = new Label();
		dateLabel = new Label();
		timeLabel = new Label();
		noteLabel = new Label();
		animalBox = new ComboBox();
		foodBox = new TextBox();
		amountBox = new NumericUpDown();
		unitBox = new ComboBox();
		dateBox = new DateTimePicker();
		timeBox = new DateTimePicker();
		noteBox = new TextBox();
		saveButton = new Button();
		clearButton = new Button();
		grid = new DataGridView();
		btnAnamenü = new Button();
		((System.ComponentModel.ISupportInitialize)pageLogo).BeginInit();
		((System.ComponentModel.ISupportInitialize)amountBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)grid).BeginInit();
		SuspendLayout();
		// 
		// titleLabel
		// 
		titleLabel.AutoSize = true;
		titleLabel.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
		titleLabel.ForeColor = Color.FromArgb(24, 45, 78);
		titleLabel.Location = new Point(24, 18);
		titleLabel.Name = "titleLabel";
		titleLabel.Size = new Size(268, 46);
		titleLabel.TabIndex = 0;
		titleLabel.Text = "Beslenme Takibi";
		// 
		// pageLogo
		// 
		pageLogo.BackColor = Color.Transparent;
		pageLogo.Image = Properties.Resources.HayvanBakim;
		pageLogo.Location = new Point(780, 4);
		pageLogo.Name = "pageLogo";
		pageLogo.Size = new Size(48, 48);
		pageLogo.SizeMode = PictureBoxSizeMode.Zoom;
		pageLogo.TabIndex = 19;
		pageLogo.TabStop = false;
		// 
		// animalLabel
		// 
		animalLabel.AutoSize = true;
		animalLabel.Font = new Font("Segoe UI", 10.5F);
		animalLabel.ForeColor = Color.FromArgb(24, 45, 78);
		animalLabel.Location = new Point(24, 72);
		animalLabel.Name = "animalLabel";
		animalLabel.Size = new Size(71, 25);
		animalLabel.TabIndex = 1;
		animalLabel.Text = "Hayvan";
		// 
		// foodLabel
		// 
		foodLabel.AutoSize = true;
		foodLabel.Font = new Font("Segoe UI", 10.5F);
		foodLabel.ForeColor = Color.FromArgb(24, 45, 78);
		foodLabel.Location = new Point(330, 68);
		foodLabel.Name = "foodLabel";
		foodLabel.Size = new Size(112, 25);
		foodLabel.TabIndex = 3;
		foodLabel.Text = "Mama / Yem";
		// 
		// amountLabel
		// 
		amountLabel.AutoSize = true;
		amountLabel.Font = new Font("Segoe UI", 10.5F);
		amountLabel.ForeColor = Color.FromArgb(24, 45, 78);
		amountLabel.Location = new Point(24, 120);
		amountLabel.Name = "amountLabel";
		amountLabel.Size = new Size(62, 25);
		amountLabel.TabIndex = 5;
		amountLabel.Text = "Miktar";
		// 
		// unitLabel
		// 
		unitLabel.AutoSize = true;
		unitLabel.Font = new Font("Segoe UI", 10.5F);
		unitLabel.ForeColor = Color.FromArgb(24, 45, 78);
		unitLabel.Location = new Point(330, 120);
		unitLabel.Name = "unitLabel";
		unitLabel.Size = new Size(52, 25);
		unitLabel.TabIndex = 7;
		unitLabel.Text = "Birim";
		// 
		// dateLabel
		// 
		dateLabel.AutoSize = true;
		dateLabel.Font = new Font("Segoe UI", 10.5F);
		dateLabel.ForeColor = Color.FromArgb(24, 45, 78);
		dateLabel.Location = new Point(24, 168);
		dateLabel.Name = "dateLabel";
		dateLabel.Size = new Size(48, 25);
		dateLabel.TabIndex = 9;
		dateLabel.Text = "Tarih";
		// 
		// timeLabel
		// 
		timeLabel.AutoSize = true;
		timeLabel.Font = new Font("Segoe UI", 10.5F);
		timeLabel.ForeColor = Color.FromArgb(24, 45, 78);
		timeLabel.Location = new Point(330, 168);
		timeLabel.Name = "timeLabel";
		timeLabel.Size = new Size(46, 25);
		timeLabel.TabIndex = 11;
		timeLabel.Text = "Saat";
		// 
		// noteLabel
		// 
		noteLabel.AutoSize = true;
		noteLabel.Font = new Font("Segoe UI", 10.5F);
		noteLabel.ForeColor = Color.FromArgb(24, 45, 78);
		noteLabel.Location = new Point(24, 242);
		noteLabel.Name = "noteLabel";
		noteLabel.Size = new Size(42, 25);
		noteLabel.TabIndex = 13;
		noteLabel.Text = "Not";
		// 
		// animalBox
		// 
		animalBox.DropDownStyle = ComboBoxStyle.DropDownList;
		animalBox.Font = new Font("Segoe UI", 10.5F);
		animalBox.ForeColor = Color.FromArgb(24, 45, 78);
		animalBox.Location = new Point(150, 67);
		animalBox.Name = "animalBox";
		animalBox.Size = new Size(130, 31);
		animalBox.TabIndex = 2;
		// 
		// foodBox
		// 
		foodBox.Font = new Font("Segoe UI", 10.5F);
		foodBox.ForeColor = Color.FromArgb(24, 45, 78);
		foodBox.Location = new Point(448, 67);
		foodBox.Name = "foodBox";
		foodBox.Size = new Size(120, 31);
		foodBox.TabIndex = 4;
		// 
		// amountBox
		// 
		amountBox.DecimalPlaces = 2;
		amountBox.Font = new Font("Segoe UI", 10.5F);
		amountBox.ForeColor = Color.FromArgb(24, 45, 78);
		amountBox.Location = new Point(150, 116);
		amountBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
		amountBox.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
		amountBox.Name = "amountBox";
		amountBox.Size = new Size(130, 31);
		amountBox.TabIndex = 6;
		amountBox.Value = new decimal(new int[] { 1, 0, 0, 0 });
		// 
		// unitBox
		// 
		unitBox.DropDownStyle = ComboBoxStyle.DropDownList;
		unitBox.Font = new Font("Segoe UI", 10.5F);
		unitBox.ForeColor = Color.FromArgb(24, 45, 78);
		unitBox.FormattingEnabled = true;
		unitBox.Items.AddRange(new object[] { "gram", "kg", "ml", "damla", "adet", "porsiyon" });
		unitBox.Location = new Point(448, 114);
		unitBox.Name = "unitBox";
		unitBox.Size = new Size(120, 31);
		unitBox.TabIndex = 8;
		// 
		// dateBox
		// 
		dateBox.Font = new Font("Segoe UI", 10.5F);
		dateBox.ForeColor = Color.FromArgb(24, 45, 78);
		dateBox.Format = DateTimePickerFormat.Short;
		dateBox.Location = new Point(150, 164);
		dateBox.Name = "dateBox";
		dateBox.Size = new Size(130, 31);
		dateBox.TabIndex = 10;
		// 
		// timeBox
		// 
		timeBox.Font = new Font("Segoe UI", 10.5F);
		timeBox.ForeColor = Color.FromArgb(24, 45, 78);
		timeBox.Format = DateTimePickerFormat.Time;
		timeBox.Location = new Point(448, 162);
		timeBox.Name = "timeBox";
		timeBox.ShowUpDown = true;
		timeBox.Size = new Size(120, 31);
		timeBox.TabIndex = 12;
		// 
		// noteBox
		// 
		noteBox.BackColor = Color.FromArgb(186, 231, 204);
		noteBox.Font = new Font("Segoe UI", 10.5F);
		noteBox.ForeColor = Color.FromArgb(24, 45, 78);
		noteBox.Location = new Point(150, 214);
		noteBox.Multiline = true;
		noteBox.Name = "noteBox";
		noteBox.ScrollBars = ScrollBars.Vertical;
		noteBox.Size = new Size(418, 64);
		noteBox.TabIndex = 14;
		// 
		// saveButton
		// 
		saveButton.BackColor = Color.FromArgb(28, 166, 102);
		saveButton.FlatAppearance.BorderSize = 0;
		saveButton.FlatStyle = FlatStyle.Flat;
		saveButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		saveButton.ForeColor = Color.White;
		saveButton.Location = new Point(670, 233);
		saveButton.Name = "saveButton";
		saveButton.Size = new Size(90, 34);
		saveButton.TabIndex = 15;
		saveButton.Text = "Kaydet";
		saveButton.UseVisualStyleBackColor = false;
		saveButton.Click += saveButton_Click;
		// 
		// clearButton
		// 
		clearButton.BackColor = Color.FromArgb(47, 111, 91);
		clearButton.FlatAppearance.BorderSize = 0;
		clearButton.FlatStyle = FlatStyle.Flat;
		clearButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		clearButton.ForeColor = Color.White;
		clearButton.Location = new Point(574, 233);
		clearButton.Name = "clearButton";
		clearButton.Size = new Size(90, 34);
		clearButton.TabIndex = 16;
		clearButton.Text = "Temizle";
		clearButton.UseVisualStyleBackColor = false;
		clearButton.Click += clearButton_Click;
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
		grid.Location = new Point(24, 298);
		grid.Name = "grid";
		grid.ReadOnly = true;
		grid.RowHeadersWidth = 51;
		grid.RowTemplate.Height = 28;
		grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		grid.Size = new Size(910, 295);
		grid.TabIndex = 17;
		// 
		// btnAnamenü
		// 
		btnAnamenü.BackColor = Color.FromArgb(24, 45, 78);
		btnAnamenü.FlatAppearance.BorderSize = 0;
		btnAnamenü.FlatStyle = FlatStyle.Flat;
		btnAnamenü.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		btnAnamenü.ForeColor = Color.White;
		btnAnamenü.Location = new Point(834, 12);
		btnAnamenü.Name = "btnAnamenü";
		btnAnamenü.Size = new Size(114, 40);
		btnAnamenü.TabIndex = 18;
		btnAnamenü.Text = "Ana Menü";
		btnAnamenü.UseVisualStyleBackColor = false;
		btnAnamenü.Click += btnAnaMenu_Click;
		// 
		// BeslenmeTakibiForm
		// 
		BackColor = Color.White;
		ClientSize = new Size(960, 650);
		Controls.Add(btnAnamenü);
		Controls.Add(titleLabel);
		Controls.Add(pageLogo);
		Controls.Add(animalLabel);
		Controls.Add(animalBox);
		Controls.Add(foodLabel);
		Controls.Add(foodBox);
		Controls.Add(amountLabel);
		Controls.Add(amountBox);
		Controls.Add(unitLabel);
		Controls.Add(unitBox);
		Controls.Add(dateLabel);
		Controls.Add(dateBox);
		Controls.Add(timeLabel);
		Controls.Add(timeBox);
		Controls.Add(noteLabel);
		Controls.Add(noteBox);
		Controls.Add(saveButton);
		Controls.Add(clearButton);
		Controls.Add(grid);
		ForeColor = Color.FromArgb(24, 45, 78);
		Name = "BeslenmeTakibiForm";
		StartPosition = FormStartPosition.CenterParent;
		Text = "Hayvan Bakım - Beslenme Takibi";
		((System.ComponentModel.ISupportInitialize)pageLogo).EndInit();
		((System.ComponentModel.ISupportInitialize)amountBox).EndInit();
		((System.ComponentModel.ISupportInitialize)grid).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}

	private Button btnAnamenü = null!;
}
