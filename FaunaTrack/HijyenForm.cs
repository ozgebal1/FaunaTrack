 using Microsoft.Data.SqlClient;
using System.Data;

namespace FaunaTrack;

public partial class HijyenForm : Form
{
	private const string MasterConnectionString = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=30;";
	private const string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=FaunaTrackDb;Integrated Security=true;Connect Timeout=30;";

	public HijyenForm()
	{
		InitializeComponent();
		KayitTablosuAraclari.Ekle(this, grid, ConnectionString, "HijyenKayitlari", "Tarih ve Saat", LoadRows,
			new("Temizlik İşlemi", "Islem", "Temizlik işlemi", SqlDbType.NVarChar, true),
			new("Tarih ve Saat", "TarihSaat", "Tarih ve saat", SqlDbType.DateTime2, true),
			new("Tekrar", "TekrarAraligi", "Tekrar aralığı", SqlDbType.NVarChar, true),
			new("Notlar", "Notlar", "Not", SqlDbType.NVarChar));
		
		Icon = new Icon(Path.Combine(AppContext.BaseDirectory, "HayvanBakim.ico"));
		Load += HijyenForm_Load;
	}

	private void HijyenForm_Load(object? sender, EventArgs e)
	{
		try
		{
			EnsureDatabase();
			using var connection = new SqlConnection(ConnectionString);
			connection.Open();
			using var create = new SqlCommand(@"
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
END;
IF OBJECT_ID(N'dbo.HijyenKayitlari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HijyenKayitlari (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id),
        Islem NVARCHAR(120) NOT NULL,
        TarihSaat DATETIME2 NOT NULL,
        TekrarAraligi NVARCHAR(30) NOT NULL,
        Tamamlandi BIT NOT NULL DEFAULT 0,
        Notlar NVARCHAR(500) NULL
    );
END;", connection);
			create.ExecuteNonQuery();

			using var adapter = new SqlDataAdapter("SELECT Id, Ad, Tur FROM dbo.Hayvanlar ORDER BY Ad", connection);
			var animals = new DataTable();
			adapter.Fill(animals);
			animalBox.DisplayMember = "Ad";
			animalBox.ValueMember = "Id";
			animalBox.DataSource = animals;
			LoadRows();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Temizlik kayıtları yüklenemedi. LocalDB bağlantısını kontrol et.\n\n" + ex.Message,
				"Veritabanı", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private static void EnsureDatabase()
	{
		using var connection = new SqlConnection(MasterConnectionString);
		connection.Open();
		using var command = new SqlCommand("IF DB_ID(N'FaunaTrackDb') IS NULL CREATE DATABASE FaunaTrackDb;", connection);
		command.ExecuteNonQuery();
	}

	private void LoadRows()
	{
		using var connection = new SqlConnection(ConnectionString);
		using var adapter = new SqlDataAdapter(@"SELECT h.Id, a.Ad AS Hayvan, a.Tur, h.Islem AS [Temizlik İşlemi],
h.TarihSaat AS [Tarih ve Saat], h.TekrarAraligi AS Tekrar, h.Notlar AS Notlar
FROM dbo.HijyenKayitlari h JOIN dbo.Hayvanlar a ON a.Id = h.HayvanId
WHERE @search = N'' OR a.Ad LIKE @like OR a.Tur LIKE @like OR h.Islem LIKE @like OR h.Notlar LIKE @like
ORDER BY h.TarihSaat DESC", connection);
		adapter.SelectCommand!.Parameters.AddWithValue("@search", searchBox.Text.Trim());
		adapter.SelectCommand.Parameters.AddWithValue("@like", "%" + searchBox.Text.Trim() + "%");
		var table = new DataTable();
		adapter.Fill(table);
		grid.DataSource = table;
		if (grid.Columns.Contains("Id")) grid.Columns["Id"]!.Visible = false;
	}

	private void SaveRecord()
	{
		if (animalBox.SelectedValue is null || string.IsNullOrWhiteSpace(taskBox.Text))
		{
			MessageBox.Show("Hayvanı ve temizlik işlemini seç.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		try
		{
			using var connection = new SqlConnection(ConnectionString);
			connection.Open();
			using var command = new SqlCommand("INSERT INTO dbo.HijyenKayitlari (HayvanId, Islem, TarihSaat, TekrarAraligi, Notlar) VALUES (@animal, @task, @when, @repeat, @notes)", connection);
			command.Parameters.AddWithValue("@animal", animalBox.SelectedValue);
			command.Parameters.AddWithValue("@task", taskBox.Text);
			command.Parameters.AddWithValue("@when", dateBox.Value.Date + timeBox.Value.TimeOfDay);
			command.Parameters.AddWithValue("@repeat", repeatBox.Text);
			command.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(noteBox.Text) ? DBNull.Value : noteBox.Text.Trim());
			command.ExecuteNonQuery();
			LoadRows();
			ClearInputs();
			MessageBox.Show("Temizlik kaydı eklendi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Temizlik kaydı eklenemedi.\n\n" + ex.Message, "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private void DeleteSelected()
	{
		if (grid.CurrentRow?.Cells["Id"].Value is not int id) return;
		if (MessageBox.Show("Seçili temizlik kaydını silmek istiyor musun?", "Kaydı sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
		using var connection = new SqlConnection(ConnectionString);
		connection.Open();
		using var command = new SqlCommand("DELETE FROM dbo.HijyenKayitlari WHERE Id=@id", connection);
		command.Parameters.AddWithValue("@id", id);
		command.ExecuteNonQuery();
		LoadRows();
	}

	private void ClearInputs()
	{
		taskBox.SelectedIndex = -1;
		dateBox.Value = DateTime.Today;
		timeBox.Value = DateTime.Now;
		repeatBox.SelectedIndex = 0;
		noteBox.Clear();
		taskBox.Focus();
	}

	private void saveButton_Click(object? sender, EventArgs e) => SaveRecord();
	private void clearButton_Click(object? sender, EventArgs e) => ClearInputs();
	private void deleteButton_Click(object? sender, EventArgs e) => DeleteSelected();
	private void searchBox_TextChanged(object? sender, EventArgs e) { if (IsHandleCreated) LoadRows(); }
	private void menuButton_Click(object? sender, EventArgs e) => Close();
}
