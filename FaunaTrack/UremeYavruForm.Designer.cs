#nullable enable
namespace FaunaTrack;

partial class UremeYavruForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label titleLabel = null!; private PictureBox pageLogo = null!;
    private Label animalLabel = null!;
    private Label partnerLabel = null!;
    private Label eventLabel = null!;
    private Label dateLabel = null!;
    private Label countLabel = null!;
    private Label statusLabel = null!;
    private Label noteLabel = null!;
    private ComboBox animalBox = null!;
    private ComboBox partnerBox = null!;
    private ComboBox eventBox = null!;
    private DateTimePicker dateBox = null!;
    private NumericUpDown countBox = null!;
    private ComboBox statusBox = null!;
    private TextBox noteBox = null!;
    private Button saveButton = null!;
    private Button clearButton = null!;
    private Button btnAnamenü = null!;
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
		partnerLabel = new Label();
		eventLabel = new Label();
		dateLabel = new Label();
		countLabel = new Label();
		statusLabel = new Label();
		noteLabel = new Label();
		animalBox = new ComboBox();
		partnerBox = new ComboBox();
		eventBox = new ComboBox();
		dateBox = new DateTimePicker();
		countBox = new NumericUpDown();
		statusBox = new ComboBox();
		noteBox = new TextBox();
		saveButton = new Button();
		clearButton = new Button();
		btnAnamenü = new Button();
		grid = new DataGridView();
		((System.ComponentModel.ISupportInitialize)pageLogo).BeginInit();
		((System.ComponentModel.ISupportInitialize)countBox).BeginInit();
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
		titleLabel.Size = new Size(360, 46);
		titleLabel.TabIndex = 1;
		titleLabel.Text = "Üreme ve Yavru Takibi";
		// 
		// pageLogo
		// 
		pageLogo.BackColor = Color.Transparent;
		pageLogo.Image = Properties.Resources.HayvanBakim;
		pageLogo.Location = new Point(791, 4);
		pageLogo.Name = "pageLogo";
		pageLogo.Size = new Size(48, 48);
		pageLogo.SizeMode = PictureBoxSizeMode.Zoom;
		pageLogo.TabIndex = 2;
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
		animalLabel.TabIndex = 2;
		animalLabel.Text = "Hayvan";
		// 
		// partnerLabel
		// 
		partnerLabel.AutoSize = true;
		partnerLabel.Font = new Font("Segoe UI", 10.5F);
		partnerLabel.ForeColor = Color.FromArgb(24, 45, 78);
		partnerLabel.Location = new Point(460, 72);
		partnerLabel.Name = "partnerLabel";
		partnerLabel.Size = new Size(160, 25);
		partnerLabel.TabIndex = 4;
		partnerLabel.Text = "Eş / Diğer ebeveyn";
		// 
		// eventLabel
		// 
		eventLabel.AutoSize = true;
		eventLabel.Font = new Font("Segoe UI", 10.5F);
		eventLabel.ForeColor = Color.FromArgb(24, 45, 78);
		eventLabel.Location = new Point(24, 120);
		eventLabel.Name = "eventLabel";
		eventLabel.Size = new Size(48, 25);
		eventLabel.TabIndex = 6;
		eventLabel.Text = "Olay";
		// 
		// dateLabel
		// 
		dateLabel.AutoSize = true;
		dateLabel.Font = new Font("Segoe UI", 10.5F);
		dateLabel.ForeColor = Color.FromArgb(24, 45, 78);
		dateLabel.Location = new Point(460, 120);
		dateLabel.Name = "dateLabel";
		dateLabel.Size = new Size(48, 25);
		dateLabel.TabIndex = 8;
		dateLabel.Text = "Tarih";
		// 
		// countLabel
		// 
		countLabel.AutoSize = true;
		countLabel.Font = new Font("Segoe UI", 10.5F);
		countLabel.ForeColor = Color.FromArgb(24, 45, 78);
		countLabel.Location = new Point(24, 168);
		countLabel.Name = "countLabel";
		countLabel.Size = new Size(101, 25);
		countLabel.TabIndex = 10;
		countLabel.Text = "Yavru sayısı";
		// 
		// statusLabel
		// 
		statusLabel.AutoSize = true;
		statusLabel.Font = new Font("Segoe UI", 10.5F);
		statusLabel.ForeColor = Color.FromArgb(24, 45, 78);
		statusLabel.Location = new Point(460, 173);
		statusLabel.Name = "statusLabel";
		statusLabel.Size = new Size(67, 25);
		statusLabel.TabIndex = 12;
		statusLabel.Text = "Durum";
		statusLabel.Click += statusLabel_Click;
		// 
		// noteLabel
		// 
		noteLabel.AutoSize = true;
		noteLabel.Font = new Font("Segoe UI", 10.5F);
		noteLabel.ForeColor = Color.FromArgb(24, 45, 78);
		noteLabel.Location = new Point(24, 216);
		noteLabel.Name = "noteLabel";
		noteLabel.Size = new Size(42, 25);
		noteLabel.TabIndex = 14;
		noteLabel.Text = "Not";
		// 
		// animalBox
		// 
		animalBox.DropDownStyle = ComboBoxStyle.DropDownList;
		animalBox.Font = new Font("Segoe UI", 10.5F);
		animalBox.ForeColor = Color.FromArgb(24, 45, 78);
		animalBox.Location = new Point(160, 68);
		animalBox.Name = "animalBox";
		animalBox.Size = new Size(260, 31);
		animalBox.TabIndex = 3;
		// 
		// partnerBox
		// 
		partnerBox.DropDownStyle = ComboBoxStyle.DropDownList;
		partnerBox.Font = new Font("Segoe UI", 10.5F);
		partnerBox.ForeColor = Color.FromArgb(24, 45, 78);
		partnerBox.Location = new Point(626, 72);
		partnerBox.Name = "partnerBox";
		partnerBox.Size = new Size(180, 31);
		partnerBox.TabIndex = 5;
		// 
		// eventBox
		// 
		eventBox.DropDownStyle = ComboBoxStyle.DropDownList;
		eventBox.Font = new Font("Segoe UI", 10.5F);
		eventBox.ForeColor = Color.FromArgb(24, 45, 78);
		eventBox.Items.AddRange(new object[] { "Eşleşme / çiftleşme", "Yumurta veya gebelik", "Doğum / yumurtlama / çıkım", "Yavru kaydı", "Yavru bakımı", "Üreme gözlemi" });
		eventBox.Location = new Point(160, 116);
		eventBox.Name = "eventBox";
		eventBox.Size = new Size(260, 31);
		eventBox.TabIndex = 7;
		// 
		// dateBox
		// 
		dateBox.Font = new Font("Segoe UI", 10.5F);
		dateBox.ForeColor = Color.FromArgb(24, 45, 78);
		dateBox.Format = DateTimePickerFormat.Short;
		dateBox.Location = new Point(626, 120);
		dateBox.Name = "dateBox";
		dateBox.Size = new Size(180, 31);
		dateBox.TabIndex = 9;
		// 
		// countBox
		// 
		countBox.Font = new Font("Segoe UI", 10.5F);
		countBox.ForeColor = Color.FromArgb(24, 45, 78);
		countBox.Location = new Point(160, 164);
		countBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
		countBox.Name = "countBox";
		countBox.Size = new Size(130, 31);
		countBox.TabIndex = 11;
		// 
		// statusBox
		// 
		statusBox.DropDownStyle = ComboBoxStyle.DropDownList;
		statusBox.Font = new Font("Segoe UI", 10.5F);
		statusBox.ForeColor = Color.FromArgb(24, 45, 78);
		statusBox.Items.AddRange(new object[] { "Takipte", "Bekleniyor", "Gerçekleşti" });
		statusBox.Location = new Point(626, 165);
		statusBox.Name = "statusBox";
		statusBox.Size = new Size(180, 31);
		statusBox.TabIndex = 13;
		// 
		// noteBox
		// 
		noteBox.BackColor = Color.FromArgb(186, 231, 204);
		noteBox.Font = new Font("Segoe UI", 10.5F);
		noteBox.ForeColor = Color.FromArgb(24, 45, 78);
		noteBox.Location = new Point(160, 208);
		noteBox.Multiline = true;
		noteBox.Name = "noteBox";
		noteBox.ScrollBars = ScrollBars.Vertical;
		noteBox.Size = new Size(282, 46);
		noteBox.TabIndex = 15;
		// 
		// saveButton
		// 
		saveButton.BackColor = Color.FromArgb(28, 166, 102);
		saveButton.FlatAppearance.BorderSize = 0;
		saveButton.FlatStyle = FlatStyle.Flat;
		saveButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		saveButton.ForeColor = Color.White;
		saveButton.Location = new Point(733, 216);
		saveButton.Name = "saveButton";
		saveButton.Size = new Size(95, 34);
		saveButton.TabIndex = 16;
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
		clearButton.Location = new Point(616, 216);
		clearButton.Name = "clearButton";
		clearButton.Size = new Size(95, 34);
		clearButton.TabIndex = 17;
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
		btnAnamenü.Location = new Point(845, 4);
		btnAnamenü.Name = "btnAnamenü";
		btnAnamenü.Size = new Size(115, 40);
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
		grid.Location = new Point(24, 290);
		grid.Name = "grid";
		grid.ReadOnly = true;
		grid.RowHeadersWidth = 51;
		grid.RowTemplate.Height = 28;
		grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		grid.Size = new Size(910, 335);
		grid.TabIndex = 18;
		// 
		// UremeYavruForm
		// 
		BackColor = Color.White;
		ClientSize = new Size(960, 650);
		Controls.Add(btnAnamenü);
		Controls.Add(titleLabel);
		Controls.Add(pageLogo);
		Controls.Add(animalLabel);
		Controls.Add(animalBox);
		Controls.Add(partnerLabel);
		Controls.Add(partnerBox);
		Controls.Add(eventLabel);
		Controls.Add(eventBox);
		Controls.Add(dateLabel);
		Controls.Add(dateBox);
		Controls.Add(countLabel);
		Controls.Add(countBox);
		Controls.Add(statusLabel);
		Controls.Add(statusBox);
		Controls.Add(noteLabel);
		Controls.Add(noteBox);
		Controls.Add(saveButton);
		Controls.Add(clearButton);
		Controls.Add(grid);
		ForeColor = Color.FromArgb(24, 45, 78);
		Name = "UremeYavruForm";
		StartPosition = FormStartPosition.CenterParent;
		Text = "Hayvan Bakım - Üreme ve Yavru Takibi";
		((System.ComponentModel.ISupportInitialize)pageLogo).EndInit();
		((System.ComponentModel.ISupportInitialize)countBox).EndInit();
		((System.ComponentModel.ISupportInitialize)grid).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
