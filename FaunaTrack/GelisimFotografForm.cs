using Microsoft.Data.SqlClient;
using System.ComponentModel;
using System.Data;

namespace FaunaTrack;

public partial class  GelisimFotografForm : Form
{
	private const string MasterConnectionString = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=30;";
	private const string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=FaunaTrackDb;Integrated Security=true;Connect Timeout=30;";
	private byte[]? photoBytes;
	private string? photoFileName;
	private int? selectedRecordId;

	public GelisimFotografForm()
	{
		InitializeComponent();
		if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			photoPreview.Image = new Bitmap(Properties.Resources.OrnekAksolotl);
		KayitTablosuAraclari.EkleConCrud(this, grid, ConnectionString, "GelisimKayitlari", "Tarih", LoadRows, false);
		Icon = new Icon(Path.Combine(AppContext.BaseDirectory, "HayvanBakim.ico"));
		Load += GelisimFotografForm_Load;
	}

	private void GelisimFotografForm_Load(object? sender, EventArgs e)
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
IF OBJECT_ID(N'dbo.GelisimKayitlari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GelisimKayitlari (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id),
        Tarih DATE NOT NULL,
        AgirlikGrami DECIMAL(10,2) NULL,
        UzunlukCm DECIMAL(10,2) NULL,
        Notlar NVARCHAR(1000) NULL,
        FotoDosyaAdi NVARCHAR(260) NULL,
        FotoVerisi VARBINARY(MAX) NULL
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
			MessageBox.Show("Gelişim kayıtları yüklenemedi. LocalDB bağlantısını kontrol et.\n\n" + ex.Message,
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
		using var adapter = new SqlDataAdapter(@"SELECT g.Id, h.Ad AS Hayvan, h.Tur, g.Tarih, g.AgirlikGrami AS [Ağırlık (g)],
g.UzunlukCm AS [Uzunluk (cm)], g.Notlar AS [Gelişim Notu], g.FotoDosyaAdi AS Fotoğraf
FROM dbo.GelisimKayitlari g JOIN dbo.Hayvanlar h ON h.Id = g.HayvanId
WHERE @search = N'' OR h.Ad LIKE @like OR h.Tur LIKE @like OR g.Notlar LIKE @like
ORDER BY g.Tarih DESC", connection);
		adapter.SelectCommand!.Parameters.AddWithValue("@search", searchBox.Text.Trim());
		adapter.SelectCommand.Parameters.AddWithValue("@like", "%" + searchBox.Text.Trim() + "%");
		var table = new DataTable();
		adapter.Fill(table);
		grid.DataSource = table;
		if (grid.Columns.Contains("Id")) grid.Columns["Id"]!.Visible = false;
	}

	private void SaveRecord()
	{
		if (animalBox.SelectedValue is null)
		{
			MessageBox.Show("Önce bir hayvan seç.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}
		if (weightBox.Value == 0 && lengthBox.Value == 0 && string.IsNullOrWhiteSpace(noteBox.Text) && photoBytes is null)
		{
			MessageBox.Show("Gelişim ölçüsü, not veya fotoğraftan en az birini ekle.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		try
		{
			using var connection = new SqlConnection(ConnectionString);
			connection.Open();
			var sql = selectedRecordId is null
				? "INSERT INTO dbo.GelisimKayitlari (HayvanId, Tarih, AgirlikGrami, UzunlukCm, Notlar, FotoDosyaAdi, FotoVerisi) VALUES (@animal, @date, @weight, @length, @notes, @photoName, @photo)"
				: "UPDATE dbo.GelisimKayitlari SET HayvanId=@animal, Tarih=@date, AgirlikGrami=@weight, UzunlukCm=@length, Notlar=@notes, FotoDosyaAdi=@photoName, FotoVerisi=@photo WHERE Id=@id";
			using var command = new SqlCommand(sql, connection);
			command.Parameters.AddWithValue("@animal", animalBox.SelectedValue);
			command.Parameters.AddWithValue("@date", dateBox.Value.Date);
			command.Parameters.AddWithValue("@weight", weightBox.Value == 0 ? DBNull.Value : weightBox.Value);
			command.Parameters.AddWithValue("@length", lengthBox.Value == 0 ? DBNull.Value : lengthBox.Value);
			command.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(noteBox.Text) ? DBNull.Value : noteBox.Text.Trim());
			command.Parameters.AddWithValue("@photoName", photoFileName is null ? DBNull.Value : photoFileName);
			command.Parameters.Add("@photo", SqlDbType.VarBinary, -1).Value = photoBytes is null ? DBNull.Value : photoBytes;
			if (selectedRecordId is not null) command.Parameters.AddWithValue("@id", selectedRecordId.Value);
			command.ExecuteNonQuery();
			LoadRows();
			ClearInputs();
			MessageBox.Show("Gelişim kaydı eklendi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Gelişim kaydı eklenemedi.\n\n" + ex.Message, "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private void ChoosePhoto()
	{
		using var dialog = new OpenFileDialog { Title = "Hayvan fotoğrafı seç", Filter = "Görsel dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tüm dosyalar|*.*" };
		if (dialog.ShowDialog(this) != DialogResult.OK) return;
		try
		{
			photoBytes = File.ReadAllBytes(dialog.FileName);
			photoFileName = Path.GetFileName(dialog.FileName);
			using var stream = new MemoryStream(photoBytes);
			using var image = Image.FromStream(stream);
			photoPreview.Image?.Dispose();
			photoPreview.Image = new Bitmap(image);
		}
		catch (Exception ex)
		{
			photoBytes = null;
			photoFileName = null;
			MessageBox.Show("Bu fotoğraf açılamadı. JPG, PNG veya BMP dosyası dene.\n\n" + ex.Message,
				"Fotoğraf", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		}
	}

	private void DeleteSelected()
	{
		if (grid.CurrentRow?.Cells["Id"].Value is not int id) return;
		if (MessageBox.Show("Seçili gelişim kaydını silmek istiyor musun?", "Kaydı sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
		using var connection = new SqlConnection(ConnectionString);
		connection.Open();
		using var command = new SqlCommand("DELETE FROM dbo.GelisimKayitlari WHERE Id=@id", connection);
		command.Parameters.AddWithValue("@id", id);
		command.ExecuteNonQuery();
		LoadRows();
		ClearInputs();
	}

	private void ClearInputs()
	{
		selectedRecordId = null;
		dateBox.Value = DateTime.Today;
		weightBox.Value = 0;
		lengthBox.Value = 0;
		noteBox.Clear();
		photoBytes = null;
		photoFileName = null;
		photoPreview.Image?.Dispose();
		photoPreview.Image = new Bitmap(Properties.Resources.OrnekAksolotl);
	}

	private void saveButton_Click(object? sender, EventArgs e) => SaveRecord();
	private void clearButton_Click(object? sender, EventArgs e) => ClearInputs();
	private void deleteButton_Click(object? sender, EventArgs e) => DeleteSelected();
	private void photoButton_Click(object? sender, EventArgs e) => ChoosePhoto();
	private void grid_SelectionChanged(object? sender, EventArgs e)
	{
		if (!IsHandleCreated || !grid.Columns.Contains("Id") || grid.CurrentRow?.Cells["Id"].Value is not int id) return;
		selectedRecordId = id;
		using var connection = new SqlConnection(ConnectionString);
		connection.Open();
		using var command = new SqlCommand("SELECT HayvanId, Tarih, AgirlikGrami, UzunlukCm, Notlar, FotoDosyaAdi, FotoVerisi FROM dbo.GelisimKayitlari WHERE Id=@id", connection);
		command.Parameters.AddWithValue("@id", id);
		using var reader = command.ExecuteReader();
		if (!reader.Read()) return;
		animalBox.SelectedValue = reader.GetInt32(0);
		dateBox.Value = reader.GetDateTime(1);
		weightBox.Value = reader.IsDBNull(2) ? 0 : Math.Min(weightBox.Maximum, reader.GetDecimal(2));
		lengthBox.Value = reader.IsDBNull(3) ? 0 : Math.Min(lengthBox.Maximum, reader.GetDecimal(3));
		noteBox.Text = reader.IsDBNull(4) ? "" : reader.GetString(4);
		photoFileName = reader.IsDBNull(5) ? null : reader.GetString(5);
		photoBytes = reader.IsDBNull(6) ? null : (byte[])reader[6];
		reader.Close();
		if (photoBytes is null)
		{
			photoPreview.Image?.Dispose();
			photoPreview.Image = null;
		}
		else
		{
			using var stream = new MemoryStream(photoBytes);
			using var image = Image.FromStream(stream);
			photoPreview.Image?.Dispose();
			photoPreview.Image = new Bitmap(image);
		}
	}
	private void searchBox_TextChanged(object? sender, EventArgs e) { if (IsHandleCreated && grid.IsHandleCreated) LoadRows(); }
	private void menuButton_Click(object? sender, EventArgs e) => Close();

	private void photoPreview_Click(object? sender, EventArgs e)
	{

	}
}
