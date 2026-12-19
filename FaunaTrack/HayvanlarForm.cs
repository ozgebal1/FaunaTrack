using Microsoft.Data.SqlClient;
using System.Data;

namespace FaunaTrack
{
	public partial class HayvanlarForm : Form
	{
		private const string MasterConnection = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=30;";
		private const string DatabaseConnection = @"Server=(localdb)\MSSQLLocalDB;Database=FaunaTrackDb;Integrated Security=true;Connect Timeout=30;";
		private int? selectedAnimalId;

		public HayvanlarForm()
		{
			InitializeComponent();
			
			Icon = new Icon(Path.Combine(AppContext.BaseDirectory, "HayvanBakim.ico"));
			ConfigureGrid();
			KayitTablosuAraclari.EkleConCrud(this, dataGridView1, DatabaseConnection, "Hayvanlar", "DogumTarihi", LoadAnimals, false,
				new("Tur", "Tur", "Hayvan türü", SqlDbType.NVarChar, true),
				new("Ad", "Ad", "Hayvan adı", SqlDbType.NVarChar, true),
				new("AltTurIrk", "AltTurIrk", "Alt tür / ırk", SqlDbType.NVarChar),
				new("DogumTarihi", "DogumTarihi", "Doğum tarihi", SqlDbType.Date, true),
				new("Cinsiyet", "Cinsiyet", "Cinsiyet", SqlDbType.NVarChar, true));
			button2.Click += button2_Click;
			dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
			Load += HayvanlarForm_Load;
		}

		private void HayvanlarForm_Load(object? sender, EventArgs e)
		{
			try
			{
				EnsureDatabase();
				LoadAnimals();
			}
			catch (Exception ex)
			{
				MessageBox.Show("LocalDB'ye bağlanırken bir hata oluştu. LocalDB'nin kurulu olduğundan emin olun.\n\n" + ex.Message,
					"Veritabanı bağlantı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private static void EnsureDatabase()
		{
			using (var connection = new SqlConnection(MasterConnection))
			{
				connection.Open();
				using var command = new SqlCommand("IF DB_ID(N'FaunaTrackDb') IS NULL CREATE DATABASE FaunaTrackDb;", connection);
				command.ExecuteNonQuery();
			}

			using (var connection = new SqlConnection(DatabaseConnection))
			{
				connection.Open();
				const string sql = @"
IF OBJECT_ID(N'dbo.Hayvanlar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Hayvanlar (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Tur NVARCHAR(80) NOT NULL,
        Ad NVARCHAR(100) NOT NULL,
        AltTurIrk NVARCHAR(100) NULL,
        DogumTarihi DATE NOT NULL,
        Cinsiyet NVARCHAR(20) NOT NULL,
        KayitTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );
END";
				using var command = new SqlCommand(sql, connection);
				command.ExecuteNonQuery();
			}
		}

		private void ConfigureGrid()
		{
			dataGridView1.Columns.Clear();
			dataGridView1.AutoGenerateColumns = false;
			dataGridView1.AllowUserToAddRows = false;
			dataGridView1.ReadOnly = true;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", HeaderText = "No", Visible = false });
			dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tur", DataPropertyName = "Tur", HeaderText = "Hayvan Türü" });
			dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ad", DataPropertyName = "Ad", HeaderText = "Hayvan Adı" });
			dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "AltTurIrk", DataPropertyName = "AltTurIrk", HeaderText = "Alt tür / Irk" });
			dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "DogumTarihi", DataPropertyName = "DogumTarihi", HeaderText = "Doğum Tarihi", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" } });
			dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cinsiyet", DataPropertyName = "Cinsiyet", HeaderText = "Cinsiyet" });
		}

		private void LoadAnimals()
		{
			using var connection = new SqlConnection(DatabaseConnection);
			using var adapter = new SqlDataAdapter("SELECT Id, Tur, Ad, AltTurIrk, DogumTarihi, Cinsiyet FROM dbo.Hayvanlar WHERE @search=N'' OR Tur LIKE @like OR Ad LIKE @like OR AltTurIrk LIKE @like ORDER BY Id DESC", connection);
			adapter.SelectCommand!.Parameters.AddWithValue("@search", searchBox.Text.Trim());
			adapter.SelectCommand.Parameters.AddWithValue("@like", "%" + searchBox.Text.Trim() + "%");
			var table = new System.Data.DataTable();
			adapter.Fill(table);
			dataGridView1.DataSource = table;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(comboBox1.Text) || string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(comboBox2.Text))
			{
				MessageBox.Show("Hayvan türü, adı ve cinsiyet alanlarını doldur.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				using var connection = new SqlConnection(DatabaseConnection);
				connection.Open();
				const string sql = "INSERT INTO dbo.Hayvanlar (Tur, Ad, AltTurIrk, DogumTarihi, Cinsiyet) VALUES (@Tur, @Ad, @AltTurIrk, @DogumTarihi, @Cinsiyet)";
				using var command = new SqlCommand(sql, connection);
				command.Parameters.AddWithValue("@Tur", comboBox1.Text.Trim());
				command.Parameters.AddWithValue("@Ad", textBox1.Text.Trim());
				command.Parameters.AddWithValue("@AltTurIrk", string.IsNullOrWhiteSpace(textBox2.Text) ? DBNull.Value : textBox2.Text.Trim());
				command.Parameters.AddWithValue("@DogumTarihi", dateTimePicker1.Value.Date);
				command.Parameters.AddWithValue("@Cinsiyet", comboBox2.Text);
				command.ExecuteNonQuery();
				LoadAnimals();
				ClearInputs();
				MessageBox.Show("Hayvan kaydı LocalDB'ye eklendi.", "Kayıt başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Kayıt sırasında hata oluştu.\n\n" + ex.Message, "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void button2_Click(object? sender, EventArgs e) => ClearInputs();

		private void searchBox_TextChanged(object? sender, EventArgs e) { if (IsHandleCreated && dataGridView1.IsHandleCreated) LoadAnimals(); }

		private void dataGridView1_SelectionChanged(object? sender, EventArgs e)
		{
			if (dataGridView1.CurrentRow?.Cells["Id"].Value is not int id) return;
			selectedAnimalId = id;
			comboBox1.Text = Convert.ToString(dataGridView1.CurrentRow.Cells["Tur"].Value) ?? "";
			textBox1.Text = Convert.ToString(dataGridView1.CurrentRow.Cells["Ad"].Value) ?? "";
			textBox2.Text = Convert.ToString(dataGridView1.CurrentRow.Cells["AltTurIrk"].Value) ?? "";
			if (dataGridView1.CurrentRow.Cells["DogumTarihi"].Value is DateTime birthDate) dateTimePicker1.Value = birthDate;
			comboBox2.Text = Convert.ToString(dataGridView1.CurrentRow.Cells["Cinsiyet"].Value) ?? "";
		}

		private void updateButton_Click(object? sender, EventArgs e)
		{
			if (selectedAnimalId is null) { MessageBox.Show("Önce tablodan bir hayvan seç.", "Hayvan seç", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
			if (string.IsNullOrWhiteSpace(comboBox1.Text) || string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(comboBox2.Text))
			{ MessageBox.Show("Tür, ad ve cinsiyet alanlarını doldur.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
			using var connection = new SqlConnection(DatabaseConnection);
			connection.Open();
			using var command = new SqlCommand("UPDATE dbo.Hayvanlar SET Tur=@Tur, Ad=@Ad, AltTurIrk=@Breed, DogumTarihi=@Birth, Cinsiyet=@Sex WHERE Id=@Id", connection);
			command.Parameters.AddWithValue("@Tur", comboBox1.Text.Trim());
			command.Parameters.AddWithValue("@Ad", textBox1.Text.Trim());
			command.Parameters.AddWithValue("@Breed", string.IsNullOrWhiteSpace(textBox2.Text) ? DBNull.Value : textBox2.Text.Trim());
			command.Parameters.AddWithValue("@Birth", dateTimePicker1.Value.Date);
			command.Parameters.AddWithValue("@Sex", comboBox2.Text);
			command.Parameters.AddWithValue("@Id", selectedAnimalId.Value);
			command.ExecuteNonQuery();
			LoadAnimals();
			MessageBox.Show("Hayvan bilgileri güncellendi.", "Güncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private void deleteButton_Click(object? sender, EventArgs e)
		{
			if (selectedAnimalId is null) { MessageBox.Show("Önce tablodan bir hayvan seç.", "Hayvan seç", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
			if (MessageBox.Show("Seçili hayvan kaydını silmek istiyor musun? İlişkili kayıt varsa silme engellenir.", "Kaydı sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
			try
			{
				using var connection = new SqlConnection(DatabaseConnection);
				connection.Open();
				using var command = new SqlCommand("DELETE FROM dbo.Hayvanlar WHERE Id=@Id", connection);
				command.Parameters.AddWithValue("@Id", selectedAnimalId.Value);
				command.ExecuteNonQuery();
				selectedAnimalId = null;
				ClearInputs();
				LoadAnimals();
			}
			catch (SqlException ex) when (ex.Number == 547)
			{ MessageBox.Show("Bu hayvana bakım veya takip kaydı bağlı. Önce ilişkili kayıtları silmelisin.", "Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Information); }
		}

		private void ClearInputs()
		{
			comboBox1.SelectedIndex = -1;
			comboBox2.SelectedIndex = -1;
			textBox1.Clear();
			textBox2.Clear();
			dateTimePicker1.Value = DateTime.Today;
			comboBox1.Focus();
			selectedAnimalId = null;
		}

		private void textBox1_TextChanged(object sender, EventArgs e) { }

		private void HayvanlarForm_Load_1(object sender, EventArgs e)
		{

		}
		private void btnAnaMenu_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}

