using Microsoft.Data.SqlClient;
using System.Data;

namespace FaunaTrack;

public partial class BakimTakvimiForm : Form
{
	private const string MasterConnectionString = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=30;";
	private const string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=FaunaTrackDb;Integrated Security=true;Connect Timeout=30;";

	public BakimTakvimiForm()
	{
		InitializeComponent();
		KayitTablosuAraclari.Ekle(this, grid, ConnectionString, "BakimKayitlari", "Tarih ve Saat", LoadRows,
			new("Bakım İşlemi", "BakimIslemi", "Bakım işlemi", SqlDbType.NVarChar, true),
			new("Tarih ve Saat", "TarihSaat", "Tarih ve saat", SqlDbType.DateTime2, true),
			new("Tekrar", "TekrarAraligi", "Tekrar aralığı", SqlDbType.NVarChar, true),
			new("Not", "Notlar", "Not", SqlDbType.NVarChar));
		
		Icon = new Icon(Path.Combine(AppContext.BaseDirectory, "HayvanBakim.ico"));
		Load += BakimTakvimiForm_Load;
	}

	private void BakimTakvimiForm_Load(object? sender, EventArgs e)
	{
		try
		{
			EnsureDatabase();
			using var connection = new SqlConnection(ConnectionString);
			connection.Open();
			using (var create = new SqlCommand(@"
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
IF OBJECT_ID(N'dbo.BakimKayitlari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BakimKayitlari (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id),
        BakimIslemi NVARCHAR(120) NOT NULL,
        TarihSaat DATETIME2 NOT NULL,
        TekrarAraligi NVARCHAR(30) NOT NULL,
        Notlar NVARCHAR(500) NULL,
        Tamamlandi BIT NOT NULL DEFAULT 0
    );
END;", connection))
			{
				create.ExecuteNonQuery();
			}

			using var adapter = new SqlDataAdapter("SELECT Id, Ad, Tur FROM dbo.Hayvanlar ORDER BY Ad", connection);
			var animals = new System.Data.DataTable();
			adapter.Fill(animals);
			animalBox.DisplayMember = "Ad";
			animalBox.ValueMember = "Id";
			animalBox.DataSource = animals;
			LoadRows();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Bakım takvimi yüklenemedi. LocalDB bağlantısını kontrol et.\n\n" + ex.Message,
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
		using var adapter = new SqlDataAdapter("SELECT b.Id, h.Ad AS Hayvan, h.Tur, b.BakimIslemi AS [Bakım İşlemi], b.TarihSaat AS [Tarih ve Saat], b.TekrarAraligi AS Tekrar, b.Notlar AS [Not] FROM dbo.BakimKayitlari b JOIN dbo.Hayvanlar h ON h.Id = b.HayvanId ORDER BY b.TarihSaat", connection);
		var table = new System.Data.DataTable();
		adapter.Fill(table);
		grid.DataSource = table;
		if (grid.Columns.Contains("Id")) grid.Columns["Id"]!.Visible = false;
	}

	private void SaveRecord()
	{
		if (animalBox.SelectedValue is null || string.IsNullOrWhiteSpace(taskBox.Text))
		{
			MessageBox.Show("Hayvan seç ve bakım işlemini yaz.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		try
		{
			using var connection = new SqlConnection(ConnectionString);
			connection.Open();
			using var command = new SqlCommand("INSERT INTO dbo.BakimKayitlari (HayvanId, BakimIslemi, TarihSaat, TekrarAraligi, Notlar) VALUES (@animal, @task, @when, @repeat, @notes)", connection);
			command.Parameters.AddWithValue("@animal", animalBox.SelectedValue);
			command.Parameters.AddWithValue("@task", taskBox.Text.Trim());
			command.Parameters.AddWithValue("@when", dateBox.Value.Date + timeBox.Value.TimeOfDay);
			command.Parameters.AddWithValue("@repeat", repeatBox.Text);
			command.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(noteBox.Text) ? DBNull.Value : noteBox.Text.Trim());
			command.ExecuteNonQuery();
			LoadRows();
			ClearInputs();
			MessageBox.Show("Bakım takvimine kayıt eklendi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Bakım kaydı eklenemedi.\n\n" + ex.Message, "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private void saveButton_Click(object? sender, EventArgs e) => SaveRecord();
	private void clearButton_Click(object? sender, EventArgs e) => ClearInputs();

	private void ClearInputs()
	{
		taskBox.SelectedIndex = -1;
		taskBox.Text = string.Empty;
		dateBox.Value = DateTime.Today;
		timeBox.Value = DateTime.Now;
		repeatBox.SelectedIndex = 0;
		noteBox.Clear();
		taskBox.Focus();
	}

	private void label1_Click(object sender, EventArgs e)
	{

	}

	private void btnAnaMenu_Click(object? sender, EventArgs e)
	{
		this.Close();
	}
}
