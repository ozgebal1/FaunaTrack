using Microsoft.Data.SqlClient;
using System.Data;

namespace FaunaTrack;

public partial class UremeYavruForm : Form
{
	private const string MasterConnection = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=30;";
	private const string DatabaseConnection = @"Server=(localdb)\MSSQLLocalDB;Database=FaunaTrackDb;Integrated Security=true;Connect Timeout=30;";

	public UremeYavruForm()
	{
		InitializeComponent();
		KayitTablosuAraclari.Ekle(this, grid, DatabaseConnection, "UremeKayitlari", "Tarih", LoadRows,
			new("Olay", "OlayTuru", "Olay türü", SqlDbType.NVarChar, true),
			new("Tarih", "Tarih", "Tarih", SqlDbType.Date, true),
			new("Yavru sayısı", "YavruSayisi", "Yavru sayısı", SqlDbType.Int, true),
			new("Durum", "Durum", "Durum", SqlDbType.NVarChar, true),
			new("Not", "Notlar", "Not", SqlDbType.NVarChar));
		
		Icon = new Icon(Path.Combine(AppContext.BaseDirectory, "HayvanBakim.ico"));
		Load += (_, _) => InitializeAndLoad();
	}

	private void InitializeAndLoad()
	{
		try
		{
			EnsureDatabase();
			using var connection = new SqlConnection(DatabaseConnection);
			connection.Open();
			using var command = new SqlCommand(@"
IF OBJECT_ID(N'dbo.Hayvanlar', N'U') IS NULL
BEGIN CREATE TABLE dbo.Hayvanlar (Id INT IDENTITY(1,1) PRIMARY KEY, Tur NVARCHAR(80) NOT NULL, Ad NVARCHAR(100) NOT NULL, AltTurIrk NVARCHAR(100) NULL, DogumTarihi DATE NOT NULL, Cinsiyet NVARCHAR(20) NOT NULL, KayitTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()); END;
IF OBJECT_ID(N'dbo.Hayvanlar', N'U') IS NULL
BEGIN CREATE TABLE dbo.Hayvanlar (Id INT IDENTITY(1,1) PRIMARY KEY, Tur NVARCHAR(80) NOT NULL, Ad NVARCHAR(100) NOT NULL, AltTurIrk NVARCHAR(100) NULL, DogumTarihi DATE NOT NULL, Cinsiyet NVARCHAR(20) NOT NULL, KayitTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()); END;
IF OBJECT_ID(N'dbo.UremeKayitlari', N'U') IS NULL
BEGIN CREATE TABLE dbo.UremeKayitlari (Id INT IDENTITY(1,1) PRIMARY KEY, HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id), EsHayvanId INT NULL REFERENCES dbo.Hayvanlar(Id), OlayTuru NVARCHAR(100) NOT NULL, Tarih DATE NOT NULL, YavruSayisi INT NOT NULL DEFAULT 0, Durum NVARCHAR(30) NOT NULL, Notlar NVARCHAR(500) NULL); END;", connection);
			command.ExecuteNonQuery();
			var animals = new DataTable();
			using (var adapter = new SqlDataAdapter("SELECT Id, Ad, Tur FROM dbo.Hayvanlar ORDER BY Ad", connection)) adapter.Fill(animals);
			animalBox.DisplayMember = "Ad"; animalBox.ValueMember = "Id"; animalBox.DataSource = animals;
			var partners = animals.Copy();
			partners.Rows.InsertAt(partners.NewRow(), 0);
			partners.Rows[0]["Id"] = DBNull.Value; partners.Rows[0]["Ad"] = "Yok / bilinmiyor";
			partnerBox.DisplayMember = "Ad"; partnerBox.ValueMember = "Id"; partnerBox.DataSource = partners;
			if (eventBox.Items.Count > 0) eventBox.SelectedIndex = 0;
			statusBox.SelectedIndex = 0;
			LoadRows();
		}
		catch (Exception ex) { MessageBox.Show("Üreme ve yavru kayıtları yüklenemedi.\n\n" + ex.Message, "Veritabanı", MessageBoxButtons.OK, MessageBoxIcon.Error); }
	}

	private static void EnsureDatabase()
	{
		using var connection = new SqlConnection(MasterConnection); connection.Open();
		using var command = new SqlCommand("IF DB_ID(N'FaunaTrackDb') IS NULL CREATE DATABASE FaunaTrackDb;", connection); command.ExecuteNonQuery();
	}

	private void LoadRows()
	{
		using var connection = new SqlConnection(DatabaseConnection);
		using var adapter = new SqlDataAdapter(@"SELECT u.Id, h.Ad AS Hayvan, h.Tur, ISNULL(e.Ad, N'') AS [Eş / Diğer ebeveyn], u.OlayTuru AS Olay, u.Tarih, u.YavruSayisi AS [Yavru sayısı], u.Durum, u.Notlar AS [Not] FROM dbo.UremeKayitlari u JOIN dbo.Hayvanlar h ON h.Id=u.HayvanId LEFT JOIN dbo.Hayvanlar e ON e.Id=u.EsHayvanId ORDER BY u.Tarih DESC, u.Id DESC", connection);
		var table = new DataTable(); adapter.Fill(table); grid.DataSource = table;
		if (grid.Columns.Contains("Id")) grid.Columns["Id"]!.Visible = false;
		if (grid.Columns.Contains("Tarih")) grid.Columns["Tarih"]!.DefaultCellStyle.Format = "dd.MM.yyyy";
	}

	private void SaveRecord()
	{
		if (animalBox.SelectedValue is null || eventBox.SelectedItem is null || statusBox.SelectedItem is null)
		{ MessageBox.Show("Hayvan, olay ve durum seç.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
		try
		{
			using var connection = new SqlConnection(DatabaseConnection); connection.Open();
			using var command = new SqlCommand("INSERT INTO dbo.UremeKayitlari (HayvanId, EsHayvanId, OlayTuru, Tarih, YavruSayisi, Durum, Notlar) VALUES (@animal, @partner, @event, @date, @count, @status, @notes)", connection);
			command.Parameters.AddWithValue("@animal", animalBox.SelectedValue);
			command.Parameters.AddWithValue("@partner", partnerBox.SelectedValue is null or DBNull ? DBNull.Value : partnerBox.SelectedValue);
			command.Parameters.AddWithValue("@event", eventBox.Text); command.Parameters.AddWithValue("@date", dateBox.Value.Date);
			command.Parameters.AddWithValue("@count", countBox.Value); command.Parameters.AddWithValue("@status", statusBox.Text);
			command.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(noteBox.Text) ? DBNull.Value : noteBox.Text.Trim());
			command.ExecuteNonQuery(); LoadRows(); ClearInputs();
			MessageBox.Show("Üreme / yavru kaydı eklendi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
		catch (Exception ex) { MessageBox.Show("Kayıt eklenemedi.\n\n" + ex.Message, "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error); }
	}
	private void saveButton_Click(object? sender, EventArgs e) => SaveRecord();
	private void clearButton_Click(object? sender, EventArgs e) => ClearInputs();
	private void ClearInputs() { if (eventBox.Items.Count > 0) eventBox.SelectedIndex = 0; dateBox.Value = DateTime.Today; countBox.Value = 0; statusBox.SelectedIndex = 0; noteBox.Clear(); if (partnerBox.Items.Count > 0) partnerBox.SelectedIndex = 0; }
	private void btnAnaMenu_Click(object? sender, EventArgs e) => Close();

	private void statusLabel_Click(object? sender, EventArgs e)
	{

	}
}
