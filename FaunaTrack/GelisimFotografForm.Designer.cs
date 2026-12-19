#nullable enable
namespace FaunaTrack;

partial class GelisimFotografForm
{
	private System.ComponentModel.IContainer? components = null;
	private Label titleLabel = null!;
	private PictureBox pageLogo = null!;
	private Button menuButton = null!;
	private Label animalLabel = null!;
	private ComboBox animalBox = null!;
	private Label dateLabel = null!;
	private DateTimePicker dateBox = null!;
	private Label weightLabel = null!;
	private NumericUpDown weightBox = null!;
	private Label lengthLabel = null!;
	private NumericUpDown lengthBox = null!;
	private Label noteLabel = null!;
	private TextBox noteBox = null!;
	private Button photoButton = null!;
	private PictureBox photoPreview = null!;
	private Button saveButton = null!;
	private Button clearButton = null!;
	private Button deleteButton = null!;
	private Label searchLabel = null!;
	private TextBox searchBox = null!;
	private DataGridView grid = null!;

	protected override void Dispose(bool disposing)
	{
		if (disposing && components is not null) components.Dispose();
		photoPreview?.Image?.Dispose();
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GelisimFotografForm));
		DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
		titleLabel = new Label();
		pageLogo = new PictureBox();
		menuButton = new Button();
		animalLabel = new Label();
		animalBox = new ComboBox();
		dateLabel = new Label();
		dateBox = new DateTimePicker();
		weightLabel = new Label();
		weightBox = new NumericUpDown();
		lengthLabel = new Label();
		lengthBox = new NumericUpDown();
		noteLabel = new Label();
		noteBox = new TextBox();
		photoButton = new Button();
		photoPreview = new PictureBox();
		saveButton = new Button();
		clearButton = new Button();
		deleteButton = new Button();
		searchLabel = new Label();
		searchBox = new TextBox();
		grid = new DataGridView();
		((System.ComponentModel.ISupportInitialize)pageLogo).BeginInit();
		((System.ComponentModel.ISupportInitialize)weightBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)lengthBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)photoPreview).BeginInit();
		((System.ComponentModel.ISupportInitialize)grid).BeginInit();
		SuspendLayout();
		// 
		// titleLabel
		// 
		titleLabel.AutoSize = true;
		titleLabel.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
		titleLabel.ForeColor = Color.FromArgb(24, 45, 78);
		titleLabel.Location = new Point(3, 9);
		titleLabel.Name = "titleLabel";
		titleLabel.Size = new Size(319, 46);
		titleLabel.TabIndex = 0;
		titleLabel.Text = "Gelişim ve Fotoğraf";
		// 
		// pageLogo
		// 
		pageLogo.BackColor = Color.Transparent;
		pageLogo.Image = Properties.Resources.HayvanBakim;
		pageLogo.Location = new Point(771, 10);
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
		animalLabel.Location = new Point(12, 74);
		animalLabel.Name = "animalLabel";
		animalLabel.Size = new Size(71, 25);
		animalLabel.TabIndex = 3;
		animalLabel.Text = "Hayvan";
		// 
		// animalBox
		// 
		animalBox.DropDownStyle = ComboBoxStyle.DropDownList;
		animalBox.Location = new Point(132, 68);
		animalBox.Name = "animalBox";
		animalBox.Size = new Size(147, 31);
		animalBox.TabIndex = 4;
		// 
		// dateLabel
		// 
		dateLabel.AutoSize = true;
		dateLabel.Location = new Point(12, 219);
		dateLabel.Name = "dateLabel";
		dateLabel.Size = new Size(48, 25);
		dateLabel.TabIndex = 5;
		dateLabel.Text = "Tarih";
		// 
		// dateBox
		// 
		dateBox.Format = DateTimePickerFormat.Short;
		dateBox.Location = new Point(132, 213);
		dateBox.Name = "dateBox";
		dateBox.Size = new Size(147, 31);
		dateBox.TabIndex = 6;
		// 
		// weightLabel
		// 
		weightLabel.AutoSize = true;
		weightLabel.Location = new Point(12, 115);
		weightLabel.Name = "weightLabel";
		weightLabel.Size = new Size(88, 25);
		weightLabel.TabIndex = 7;
		weightLabel.Text = "Ağırlık (g)";
		// 
		// weightBox
		// 
		weightBox.DecimalPlaces = 2;
		weightBox.Location = new Point(132, 113);
		weightBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
		weightBox.Name = "weightBox";
		weightBox.Size = new Size(147, 31);
		weightBox.TabIndex = 8;
		weightBox.ThousandsSeparator = true;
		// 
		// lengthLabel
		// 
		lengthLabel.AutoSize = true;
		lengthLabel.Location = new Point(12, 274);
		lengthLabel.Name = "lengthLabel";
		lengthLabel.Size = new Size(114, 25);
		lengthLabel.TabIndex = 9;
		lengthLabel.Text = "Uzunluk (cm)";
		// 
		// lengthBox
		// 
		lengthBox.DecimalPlaces = 2;
		lengthBox.Location = new Point(135, 274);
		lengthBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
		lengthBox.Name = "lengthBox";
		lengthBox.Size = new Size(150, 31);
		lengthBox.TabIndex = 10;
		// 
		// noteLabel
		// 
		noteLabel.AutoSize = true;
		noteLabel.Location = new Point(315, 71);
		noteLabel.Name = "noteLabel";
		noteLabel.Size = new Size(114, 25);
		noteLabel.TabIndex = 11;
		noteLabel.Text = "Gelişim Notu";
		// 
		// noteBox
		// 
		noteBox.BackColor = Color.FromArgb(186, 231, 204);
		noteBox.Location = new Point(435, 61);
		noteBox.Multiline = true;
		noteBox.Name = "noteBox";
		noteBox.ScrollBars = ScrollBars.Vertical;
		noteBox.Size = new Size(147, 38);
		noteBox.TabIndex = 12;
		// 
		// photoButton
		// 
		photoButton.BackColor = Color.FromArgb(47, 111, 91);
		photoButton.FlatStyle = FlatStyle.Flat;
		photoButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		photoButton.ForeColor = Color.White;
		photoButton.Location = new Point(315, 115);
		photoButton.Name = "photoButton";
		photoButton.Size = new Size(267, 36);
		photoButton.TabIndex = 13;
		photoButton.Text = "Fotoğraf Seç";
		photoButton.UseVisualStyleBackColor = false;
		photoButton.Click += photoButton_Click;
		// 
		// photoPreview
		// 
		photoPreview.BackColor = Color.LightSteelBlue;
		photoPreview.BorderStyle = BorderStyle.FixedSingle;
		photoPreview.Location = new Point(306, 157);
		photoPreview.Name = "photoPreview";
		photoPreview.Size = new Size(288, 155);
		photoPreview.SizeMode = PictureBoxSizeMode.Zoom;
		photoPreview.TabIndex = 14;
		photoPreview.TabStop = false;
		photoPreview.Click += photoPreview_Click;
		// 
		// saveButton
		// 
		saveButton.BackColor = Color.FromArgb(28, 166, 102);
		saveButton.FlatStyle = FlatStyle.Flat;
		saveButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
		saveButton.ForeColor = Color.White;
		saveButton.Location = new Point(600, 261);
		saveButton.Name = "saveButton";
		saveButton.Size = new Size(145, 38);
		saveButton.TabIndex = 15;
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
		clearButton.Location = new Point(600, 206);
		clearButton.Name = "clearButton";
		clearButton.Size = new Size(145, 38);
		clearButton.TabIndex = 16;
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
		deleteButton.Location = new Point(600, 150);
		deleteButton.Name = "deleteButton";
		deleteButton.Size = new Size(145, 38);
		deleteButton.TabIndex = 17;
		deleteButton.Text = "Seçili Kaydı Sil";
		deleteButton.UseVisualStyleBackColor = false;
		deleteButton.Click += deleteButton_Click;
		// 
		// searchLabel
		// 
		searchLabel.AutoSize = true;
		searchLabel.Location = new Point(12, 168);
		searchLabel.Name = "searchLabel";
		searchLabel.Size = new Size(82, 25);
		searchLabel.TabIndex = 18;
		searchLabel.Text = "Kayıt Ara";
		// 
		// searchBox
		// 
		searchBox.Location = new Point(132, 162);
		searchBox.Name = "searchBox";
		searchBox.Size = new Size(147, 31);
		searchBox.TabIndex = 19;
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
		grid.Location = new Point(12, 311);
		grid.Name = "grid";
		grid.ReadOnly = true;
		grid.RowHeadersWidth = 51;
		grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		grid.Size = new Size(928, 310);
		grid.TabIndex = 20;
		grid.SelectionChanged += grid_SelectionChanged;
		// 
		// GelisimFotografForm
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
		Controls.Add(dateLabel);
		Controls.Add(dateBox);
		Controls.Add(weightLabel);
		Controls.Add(weightBox);
		Controls.Add(lengthLabel);
		Controls.Add(lengthBox);
		Controls.Add(noteLabel);
		Controls.Add(noteBox);
		Controls.Add(photoButton);
		Controls.Add(photoPreview);
		Controls.Add(saveButton);
		Controls.Add(clearButton);
		Controls.Add(deleteButton);
		Controls.Add(searchLabel);
		Controls.Add(searchBox);
		Controls.Add(grid);
		Font = new Font("Segoe UI", 10.5F);
		ForeColor = Color.FromArgb(24, 45, 78);
		Name = "GelisimFotografForm";
		Text = "Hayvan Bakım - Gelişim ve Fotoğraf";
		((System.ComponentModel.ISupportInitialize)pageLogo).EndInit();
		((System.ComponentModel.ISupportInitialize)weightBox).EndInit();
		((System.ComponentModel.ISupportInitialize)lengthBox).EndInit();
		((System.ComponentModel.ISupportInitialize)photoPreview).EndInit();
		((System.ComponentModel.ISupportInitialize)grid).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
