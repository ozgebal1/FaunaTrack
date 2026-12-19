#nullable enable
namespace FaunaTrack;

partial class HijyenForm
{
	private System.ComponentModel.IContainer? components = null;
	private Label titleLabel = null!;
	private PictureBox pageLogo = null!;
	private Button menuButton = null!;
	private Label animalLabel = null!;
	private ComboBox animalBox = null!;
	private Label taskLabel = null!;
	private ComboBox taskBox = null!;
	private Label dateLabel = null!;
	private DateTimePicker dateBox = null!;
	private Label timeLabel = null!;
	private DateTimePicker timeBox = null!;
	private Label repeatLabel = null!;
	private ComboBox repeatBox = null!;
	private Label noteLabel = null!;
	private TextBox noteBox = null!;
	private Button saveButton = null!;
	private Button clearButton = null!;
	private Button deleteButton = null!;
	private Label searchLabel = null!;
	private TextBox searchBox = null!;
	private DataGridView grid = null!;

	protected override void Dispose(bool disposing)
	{
		if (disposing && components is not null) components.Dispose();
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
		titleLabel = new Label();
		pageLogo = new PictureBox();
		menuButton = new Button();
		animalLabel = new Label();
		animalBox = new ComboBox();
		taskLabel = new Label();
		taskBox = new ComboBox();
		dateLabel = new Label();
		dateBox = new DateTimePicker();
		timeLabel = new Label();
		timeBox = new DateTimePicker();
		repeatLabel = new Label();
		repeatBox = new ComboBox();
		noteLabel = new Label();
		noteBox = new TextBox();
		saveButton = new Button();
		clearButton = new Button();
		deleteButton = new Button();
		searchLabel = new Label();
		searchBox = new TextBox();
		grid = new DataGridView();
		((System.ComponentModel.ISupportInitialize)pageLogo).BeginInit();
		((System.ComponentModel.ISupportInitialize)grid).BeginInit();
		SuspendLayout();
		// 
		// titleLabel
		// 
		titleLabel.AutoSize = true;
		titleLabel.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
		titleLabel.ForeColor = Color.FromArgb(24, 45, 78);
		titleLabel.Location = new Point(24, 12);
		titleLabel.Name = "titleLabel";
		titleLabel.Size = new Size(296, 46);
		titleLabel.TabIndex = 0;
		titleLabel.Text = "Temizlik ve Hijyen";
		// 
		// pageLogo
		// 
		pageLogo.BackColor = Color.Transparent;
		pageLogo.Image = Properties.Resources.HayvanBakim;
		pageLogo.Location = new Point(786, 10);
		pageLogo.Name = "pageLogo";
		pageLogo.Size = new Size(48, 48);
		pageLogo.SizeMode = PictureBoxSizeMode.Zoom;
		pageLogo.TabIndex = 1;
		pageLogo.TabStop = false;
		// 
		// menuButton
		// 
		menuButton.BackColor = Color.FromArgb(24, 45, 78);
		menuButton.FlatStyle = FlatStyle.Flat;
		menuButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		menuButton.ForeColor = Color.White;
		menuButton.Location = new Point(840, 15);
		menuButton.Name = "menuButton";
		menuButton.Size = new Size(100, 36);
		menuButton.TabIndex = 2;
		menuButton.Text = "Ana Menü";
		menuButton.UseVisualStyleBackColor = false;
		menuButton.Click += menuButton_Click;
		// 
		// animalLabel
		// 
		animalLabel.AutoSize = true;
		animalLabel.Location = new Point(24, 72);
		animalLabel.Name = "animalLabel";
		animalLabel.Size = new Size(71, 25);
		animalLabel.TabIndex = 3;
		animalLabel.Text = "Hayvan";
		// 
		// animalBox
		// 
		animalBox.DropDownStyle = ComboBoxStyle.DropDownList;
		animalBox.Location = new Point(115, 68);
		animalBox.Name = "animalBox";
		animalBox.Size = new Size(180, 31);
		animalBox.TabIndex = 4;
		// 
		// taskLabel
		// 
		taskLabel.AutoSize = true;
		taskLabel.Location = new Point(329, 71);
		taskLabel.Name = "taskLabel";
		taskLabel.Size = new Size(124, 25);
		taskLabel.TabIndex = 5;
		taskLabel.Text = "Temizlik İşlemi";
		// 
		// taskBox
		// 
		taskBox.DropDownStyle = ComboBoxStyle.DropDownList;
		taskBox.Items.AddRange(new object[] { "Yaşam alanı temizliği", "Altlık / zemin değişimi", "Mama ve su kabı temizliği", "Akvaryum su değişimi", "Filtre temizliği", "Dekor / ekipman temizliği", "Banyo", "Diğer" });
		taskBox.Location = new Point(459, 65);
		taskBox.Name = "taskBox";
		taskBox.Size = new Size(165, 31);
		taskBox.TabIndex = 6;
		// 
		// dateLabel
		// 
		dateLabel.AutoSize = true;
		dateLabel.Location = new Point(24, 131);
		dateLabel.Name = "dateLabel";
		dateLabel.Size = new Size(48, 25);
		dateLabel.TabIndex = 7;
		dateLabel.Text = "Tarih";
		// 
		// dateBox
		// 
		dateBox.Format = DateTimePickerFormat.Short;
		dateBox.Location = new Point(115, 125);
		dateBox.Name = "dateBox";
		dateBox.Size = new Size(180, 31);
		dateBox.TabIndex = 8;
		// 
		// timeLabel
		// 
		timeLabel.AutoSize = true;
		timeLabel.Location = new Point(338, 131);
		timeLabel.Name = "timeLabel";
		timeLabel.Size = new Size(46, 25);
		timeLabel.TabIndex = 9;
		timeLabel.Text = "Saat";
		// 
		// timeBox
		// 
		timeBox.Format = DateTimePickerFormat.Time;
		timeBox.Location = new Point(459, 125);
		timeBox.Name = "timeBox";
		timeBox.ShowUpDown = true;
		timeBox.Size = new Size(165, 31);
		timeBox.TabIndex = 10;
		// 
		// repeatLabel
		// 
		repeatLabel.AutoSize = true;
		repeatLabel.Location = new Point(24, 196);
		repeatLabel.Name = "repeatLabel";
		repeatLabel.Size = new Size(58, 25);
		repeatLabel.TabIndex = 11;
		repeatLabel.Text = "Tekrar";
		// 
		// repeatBox
		// 
		repeatBox.DropDownStyle = ComboBoxStyle.DropDownList;
		repeatBox.Items.AddRange(new object[] { "Gerektikçe", "Her gün", "Haftalık", "Aylık" });
		repeatBox.Location = new Point(115, 190);
		repeatBox.Name = "repeatBox";
		repeatBox.Size = new Size(180, 31);
		repeatBox.TabIndex = 12;
		// 
		// noteLabel
		// 
		noteLabel.AutoSize = true;
		noteLabel.Location = new Point(24, 266);
		noteLabel.Name = "noteLabel";
		noteLabel.Size = new Size(42, 25);
		noteLabel.TabIndex = 14;
		noteLabel.Text = "Not";
		// 
		// noteBox
		// 
		noteBox.BackColor = Color.FromArgb(186, 231, 204);
		noteBox.Location = new Point(115, 253);
		noteBox.Multiline = true;
		noteBox.Name = "noteBox";
		noteBox.ScrollBars = ScrollBars.Vertical;
		noteBox.Size = new Size(509, 52);
		noteBox.TabIndex = 15;
		// 
		// saveButton
		// 
		saveButton.BackColor = Color.FromArgb(28, 166, 102);
		saveButton.FlatStyle = FlatStyle.Flat;
		saveButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		saveButton.ForeColor = Color.White;
		saveButton.Location = new Point(751, 266);
		saveButton.Name = "saveButton";
		saveButton.Size = new Size(105, 38);
		saveButton.TabIndex = 16;
		saveButton.Text = "Kaydet";
		saveButton.UseVisualStyleBackColor = false;
		saveButton.Click += saveButton_Click;
		// 
		// clearButton
		// 
		clearButton.BackColor = Color.FromArgb(47, 111, 91);
		clearButton.FlatStyle = FlatStyle.Flat;
		clearButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		clearButton.ForeColor = Color.White;
		clearButton.Location = new Point(640, 266);
		clearButton.Name = "clearButton";
		clearButton.Size = new Size(105, 38);
		clearButton.TabIndex = 17;
		clearButton.Text = "Temizle";
		clearButton.UseVisualStyleBackColor = false;
		clearButton.Click += clearButton_Click;
		// 
		// deleteButton
		// 
		deleteButton.BackColor = Color.FromArgb(47, 111, 91);
		deleteButton.FlatStyle = FlatStyle.Flat;
		deleteButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		deleteButton.ForeColor = Color.White;
		deleteButton.Location = new Point(670, 222);
		deleteButton.Name = "deleteButton";
		deleteButton.Size = new Size(150, 38);
		deleteButton.TabIndex = 18;
		deleteButton.Text = "Seçili Kaydı Sil";
		deleteButton.UseVisualStyleBackColor = false;
		deleteButton.Click += deleteButton_Click;
		// 
		// searchLabel
		// 
		searchLabel.AutoSize = true;
		searchLabel.Location = new Point(338, 196);
		searchLabel.Name = "searchLabel";
		searchLabel.Size = new Size(82, 25);
		searchLabel.TabIndex = 19;
		searchLabel.Text = "Kayıt Ara";
		// 
		// searchBox
		// 
		searchBox.Location = new Point(459, 190);
		searchBox.Name = "searchBox";
		searchBox.Size = new Size(165, 31);
		searchBox.TabIndex = 20;
		searchBox.TextChanged += searchBox_TextChanged;
		// 
		// grid
		// 
		grid.AllowUserToAddRows = false;
		grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		grid.BackgroundColor = Color.FromArgb(247, 250, 247);
		dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 45, 78);
		dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.5F);
		dataGridViewCellStyle1.ForeColor = Color.White;
		dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
		grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
		grid.ColumnHeadersHeight = 29;
		grid.EnableHeadersVisualStyles = false;
		grid.Location = new Point(24, 311);
		grid.Name = "grid";
		grid.ReadOnly = true;
		grid.RowHeadersWidth = 51;
		grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		grid.Size = new Size(910, 270);
		grid.TabIndex = 21;
		// 
		// HijyenForm
		// 
		AutoScaleDimensions = new SizeF(9F, 23F);
		AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		ClientSize = new Size(960, 650);
		Controls.Add(titleLabel);
		Controls.Add(pageLogo);
		Controls.Add(menuButton);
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
		Controls.Add(deleteButton);
		Controls.Add(searchLabel);
		Controls.Add(searchBox);
		Controls.Add(grid);
		Font = new Font("Segoe UI", 10.5F);
		ForeColor = Color.FromArgb(24, 45, 78);
		Name = "HijyenForm";
		Text = "Hayvan Bakım - Temizlik ve Hijyen";
		((System.ComponentModel.ISupportInitialize)pageLogo).EndInit();
		((System.ComponentModel.ISupportInitialize)grid).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
