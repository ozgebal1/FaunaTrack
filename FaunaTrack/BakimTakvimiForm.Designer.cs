#nullable enable
namespace FaunaTrack;

partial class BakimTakvimiForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label titleLabel = null!; private PictureBox pageLogo = null!;
    private Label animalLabel = null!;
    private Label taskLabel = null!;
    private Label dateLabel = null!;
    private Label timeLabel = null!;
    private Label repeatLabel = null!;
    private Label noteLabel = null!;
    private ComboBox animalBox = null!;
    private ComboBox taskBox = null!;
    private DateTimePicker dateBox = null!;
    private DateTimePicker timeBox = null!;
    private ComboBox repeatBox = null!;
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
		taskLabel = new Label();
		dateLabel = new Label();
		timeLabel = new Label();
		repeatLabel = new Label();
		noteLabel = new Label();
		animalBox = new ComboBox();
		taskBox = new ComboBox();
		dateBox = new DateTimePicker();
		timeBox = new DateTimePicker();
		repeatBox = new ComboBox();
		noteBox = new TextBox();
		saveButton = new Button();
		clearButton = new Button();
		grid = new DataGridView();
		btnAnamenü = new Button();
		((System.ComponentModel.ISupportInitialize)pageLogo).BeginInit();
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
		titleLabel.Size = new Size(242, 46);
		titleLabel.TabIndex = 0;
		titleLabel.Text = "Bakım Takvimi";
		// 
		// pageLogo
		// 
		pageLogo.BackColor = Color.Transparent;
		pageLogo.Image = Properties.Resources.HayvanBakim;
		pageLogo.Location = new Point(786, 12);
		pageLogo.Name = "pageLogo";
		pageLogo.Size = new Size(48, 48);
		pageLogo.SizeMode = PictureBoxSizeMode.Zoom;
		pageLogo.TabIndex = 20;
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
		// taskLabel
		// 
		taskLabel.AutoSize = true;
		taskLabel.Font = new Font("Segoe UI", 10.5F);
		taskLabel.ForeColor = Color.FromArgb(24, 45, 78);
		taskLabel.Location = new Point(309, 69);
		taskLabel.Name = "taskLabel";
		taskLabel.Size = new Size(111, 25);
		taskLabel.TabIndex = 3;
		taskLabel.Text = "Bakım İşlemi";
		// 
		// dateLabel
		// 
		dateLabel.AutoSize = true;
		dateLabel.Font = new Font("Segoe UI", 10.5F);
		dateLabel.ForeColor = Color.FromArgb(24, 45, 78);
		dateLabel.Location = new Point(24, 120);
		dateLabel.Name = "dateLabel";
		dateLabel.Size = new Size(48, 25);
		dateLabel.TabIndex = 5;
		dateLabel.Text = "Tarih";
		// 
		// timeLabel
		// 
		timeLabel.AutoSize = true;
		timeLabel.Font = new Font("Segoe UI", 10.5F);
		timeLabel.ForeColor = Color.FromArgb(24, 45, 78);
		timeLabel.Location = new Point(26, 175);
		timeLabel.Name = "timeLabel";
		timeLabel.Size = new Size(46, 25);
		timeLabel.TabIndex = 7;
		timeLabel.Text = "Saat";
		// 
		// repeatLabel
		// 
		repeatLabel.AutoSize = true;
		repeatLabel.Font = new Font("Segoe UI", 10.5F);
		repeatLabel.ForeColor = Color.FromArgb(24, 45, 78);
		repeatLabel.Location = new Point(309, 123);
		repeatLabel.Name = "repeatLabel";
		repeatLabel.Size = new Size(58, 25);
		repeatLabel.TabIndex = 9;
		repeatLabel.Text = "Tekrar";
		// 
		// noteLabel
		// 
		noteLabel.AutoSize = true;
		noteLabel.Font = new Font("Segoe UI", 10.5F);
		noteLabel.ForeColor = Color.FromArgb(24, 45, 78);
		noteLabel.Location = new Point(309, 175);
		noteLabel.Name = "noteLabel";
		noteLabel.Size = new Size(42, 25);
		noteLabel.TabIndex = 11;
		noteLabel.Text = "Not";
		// 
		// animalBox
		// 
		animalBox.DropDownStyle = ComboBoxStyle.DropDownList;
		animalBox.Font = new Font("Segoe UI", 10.5F);
		animalBox.ForeColor = Color.FromArgb(24, 45, 78);
		animalBox.Location = new Point(101, 69);
		animalBox.Name = "animalBox";
		animalBox.Size = new Size(158, 31);
		animalBox.TabIndex = 2;
		// 
		// taskBox
		// 
		taskBox.Font = new Font("Segoe UI", 10.5F);
		taskBox.ForeColor = Color.FromArgb(24, 45, 78);
		taskBox.FormattingEnabled = true;
		taskBox.Items.AddRange(new object[] { "Genel kontrol", "Yaşam alanı temizliği", "Su değişimi", "Banyo", "Tırnak bakımı", "Filtre bakımı", "Veteriner kontrolü", "Diğer" });
		taskBox.Location = new Point(433, 66);
		taskBox.Name = "taskBox";
		taskBox.Size = new Size(180, 31);
		taskBox.TabIndex = 4;
		// 
		// dateBox
		// 
		dateBox.Font = new Font("Segoe UI", 10.5F);
		dateBox.ForeColor = Color.FromArgb(24, 45, 78);
		dateBox.Format = DateTimePickerFormat.Short;
		dateBox.Location = new Point(104, 117);
		dateBox.Name = "dateBox";
		dateBox.Size = new Size(150, 31);
		dateBox.TabIndex = 6;
		// 
		// timeBox
		// 
		timeBox.Font = new Font("Segoe UI", 10.5F);
		timeBox.ForeColor = Color.FromArgb(24, 45, 78);
		timeBox.Format = DateTimePickerFormat.Time;
		timeBox.Location = new Point(104, 169);
		timeBox.Name = "timeBox";
		timeBox.ShowUpDown = true;
		timeBox.Size = new Size(150, 31);
		timeBox.TabIndex = 8;
		// 
		// repeatBox
		// 
		repeatBox.DropDownStyle = ComboBoxStyle.DropDownList;
		repeatBox.Font = new Font("Segoe UI", 10.5F);
		repeatBox.ForeColor = Color.FromArgb(24, 45, 78);
		repeatBox.FormattingEnabled = true;
		repeatBox.Items.AddRange(new object[] { "Tek seferlik", "Her gün", "Haftalık", "Aylık", "3 ayda bir", "Yıllık" });
		repeatBox.Location = new Point(433, 114);
		repeatBox.Name = "repeatBox";
		repeatBox.Size = new Size(180, 31);
		repeatBox.TabIndex = 10;
		// 
		// noteBox
		// 
		noteBox.BackColor = Color.FromArgb(186, 231, 204);
		noteBox.Font = new Font("Segoe UI", 10.5F);
		noteBox.ForeColor = Color.FromArgb(24, 45, 78);
		noteBox.Location = new Point(433, 160);
		noteBox.Multiline = true;
		noteBox.Name = "noteBox";
		noteBox.ScrollBars = ScrollBars.Vertical;
		noteBox.Size = new Size(192, 49);
		noteBox.TabIndex = 12;
		// 
		// saveButton
		// 
		saveButton.BackColor = Color.FromArgb(28, 166, 102);
		saveButton.FlatAppearance.BorderSize = 0;
		saveButton.FlatStyle = FlatStyle.Flat;
		saveButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		saveButton.ForeColor = Color.White;
		saveButton.Location = new Point(739, 175);
		saveButton.Name = "saveButton";
		saveButton.Size = new Size(95, 34);
		saveButton.TabIndex = 14;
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
		clearButton.Location = new Point(631, 175);
		clearButton.Name = "clearButton";
		clearButton.Size = new Size(95, 34);
		clearButton.TabIndex = 15;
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
		grid.Location = new Point(26, 234);
		grid.Name = "grid";
		grid.ReadOnly = true;
		grid.RowHeadersWidth = 51;
		grid.RowTemplate.Height = 28;
		grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		grid.Size = new Size(910, 365);
		grid.TabIndex = 16;
		// 
		// btnAnamenü
		// 
		btnAnamenü.BackColor = Color.FromArgb(24, 45, 78);
		btnAnamenü.FlatAppearance.BorderSize = 0;
		btnAnamenü.FlatStyle = FlatStyle.Flat;
		btnAnamenü.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		btnAnamenü.ForeColor = Color.White;
		btnAnamenü.Location = new Point(840, 18);
		btnAnamenü.Name = "btnAnamenü";
		btnAnamenü.Size = new Size(108, 40);
		btnAnamenü.TabIndex = 19;
		btnAnamenü.Text = "Ana Menü";
		btnAnamenü.UseVisualStyleBackColor = false;
		btnAnamenü.Click += btnAnaMenu_Click;
		// 
		// BakimTakvimiForm
		// 
		BackColor = Color.White;
		ClientSize = new Size(960, 650);
		Controls.Add(btnAnamenü);
		Controls.Add(titleLabel);
		Controls.Add(pageLogo);
		Controls.Add(animalLabel);
		Controls.Add(animalBox);
		Controls.Add(taskLabel);
		Controls.Add(taskBox);
		Controls.Add(dateLabel);
		Controls.Add(dateBox);
		Controls.Add(timeLabel);
		Controls.Add(timeBox);
		Controls.Add(repeatLabel);
		Controls.Add(repeatBox);
		Controls.Add(noteLabel);
		Controls.Add(noteBox);
		Controls.Add(saveButton);
		Controls.Add(clearButton);
		Controls.Add(grid);
		ForeColor = Color.FromArgb(24, 45, 78);
		Name = "BakimTakvimiForm";
		StartPosition = FormStartPosition.CenterParent;
		Text = "Hayvan Bakım - Bakım Takvimi";
		((System.ComponentModel.ISupportInitialize)pageLogo).EndInit();
		((System.ComponentModel.ISupportInitialize)grid).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}

	private Button btnAnamenü = null!;
}
