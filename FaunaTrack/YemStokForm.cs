using Microsoft.Data.SqlClient;
using System.Data;

namespace FaunaTrack;

public partial class YemStokForm : Form
{
    private const string MasterConnection = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=30;";
    private const string DatabaseConnection = @"Server=(localdb)\MSSQLLocalDB;Database=FaunaTrackDb;Integrated Security=true;Connect Timeout=30;";

    public YemStokForm()
    {
        InitializeComponent();
        KayitTablosuAraclari.Ekle(this, grid, DatabaseConnection, "YemStoklari", "Son kullanma tarihi", LoadRows,
            new("Yem / Mama", "YemAdi", "Yem / mama", SqlDbType.NVarChar, true),
            new("Miktar", "Miktar", "Miktar", SqlDbType.Decimal, true),
            new("Birim", "Birim", "Birim", SqlDbType.NVarChar, true),
            new("Uyarı alt sınırı", "MinimumStok", "Uyarı alt sınırı", SqlDbType.Decimal, true),
            new("Son kullanma tarihi", "SonKullanmaTarihi", "Son kullanma tarihi", SqlDbType.Date),
            new("Not", "Notlar", "Not", SqlDbType.NVarChar));
        Icon = new Icon(Path.Combine(AppContext.BaseDirectory, "HayvanBakim.ico"));
        Load += (_, _) => InitializeAndLoad();
    }

    private void InitializeAndLoad()
    {
        try
        {
            using (var master = new SqlConnection(MasterConnection))
            {
                master.Open();
                using var createDb = new SqlCommand("IF DB_ID(N'FaunaTrackDb') IS NULL CREATE DATABASE FaunaTrackDb;", master);
                createDb.ExecuteNonQuery();
            }

            using var connection = new SqlConnection(DatabaseConnection);
            connection.Open();
            using (var command = new SqlCommand(@"
IF OBJECT_ID(N'dbo.Hayvanlar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Hayvanlar (
        Id INT IDENTITY(1,1) PRIMARY KEY, Tur NVARCHAR(80) NOT NULL, Ad NVARCHAR(100) NOT NULL,
        AltTurIrk NVARCHAR(100) NULL, DogumTarihi DATE NOT NULL, Cinsiyet NVARCHAR(20) NOT NULL,
        KayitTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );
END;
IF OBJECT_ID(N'dbo.YemStoklari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.YemStoklari (
        Id INT IDENTITY(1,1) PRIMARY KEY, HayvanId INT NULL REFERENCES dbo.Hayvanlar(Id),
        YemAdi NVARCHAR(120) NOT NULL, Miktar DECIMAL(12,2) NOT NULL DEFAULT 0,
        Birim NVARCHAR(20) NOT NULL, MinimumStok DECIMAL(12,2) NOT NULL DEFAULT 0,
        SonKullanmaTarihi DATE NULL, Notlar NVARCHAR(500) NULL,
        GuncellemeTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );
END;
IF COL_LENGTH(N'dbo.YemStoklari', N'HayvanId') IS NULL
    ALTER TABLE dbo.YemStoklari ADD HayvanId INT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name=N'FK_YemStoklari_Hayvanlar')
    ALTER TABLE dbo.YemStoklari ADD CONSTRAINT FK_YemStoklari_Hayvanlar FOREIGN KEY (HayvanId) REFERENCES dbo.Hayvanlar(Id);", connection))
            {
                command.ExecuteNonQuery();
            }

            using (var seed = new SqlCommand(@"
INSERT INTO dbo.YemStoklari (HayvanId, YemAdi, Miktar, Birim, MinimumStok, Notlar)
SELECT h.Id,
       CASE
           WHEN h.Tur=N'Kedi' THEN N'Kuru kedi maması'
           WHEN h.Tur=N'Köpek' THEN N'Kuru köpek maması'
           WHEN h.Tur=N'Yılan' THEN N'Uygun boy kemirgen yemi'
           WHEN h.Tur=N'Karınca' THEN N'Karınca yemi / şekerli su'
           WHEN h.Tur=N'Balık' THEN N'Akvaryum balık yemi'
           WHEN h.Tur=N'Kaplumbağa' THEN N'Kaplumbağa yemi'
           WHEN h.Tur=N'Aksolotl' THEN N'Aksolotl peleti'
           WHEN h.Tur=N'Kertenkele' THEN N'Kertenkele yemi / böcek'
           WHEN h.Tur=N'Örümcek' THEN N'Canlı yem böceği'
           WHEN h.Tur=N'Kuş' THEN N'Kuş yemi'
           ELSE h.Tur + N' için uygun yem'
       END,
       CASE WHEN h.Tur IN (N'Yılan', N'Örümcek') THEN 2 ELSE 250 END,
       CASE WHEN h.Tur IN (N'Yılan', N'Örümcek') THEN N'adet' ELSE N'gram' END,
       CASE WHEN h.Tur IN (N'Yılan', N'Örümcek') THEN 1 ELSE 50 END,
       N'Örnek başlangıç stoğu — gerçek miktara göre güncelle'
FROM dbo.Hayvanlar h
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.YemStoklari s
    WHERE s.HayvanId=h.Id AND s.Notlar=N'Örnek başlangıç stoğu — gerçek miktara göre güncelle'
);", connection))
            {
                seed.ExecuteNonQuery();
            }

            LoadAnimals(connection);
            LoadRows();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Yem ve stok listesi yüklenemedi. LocalDB bağlantısını kontrol et.\n\n" + ex.Message,
                "Veritabanı", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadAnimals(SqlConnection connection)
    {
        using var adapter = new SqlDataAdapter("SELECT Id, Ad, Tur FROM dbo.Hayvanlar ORDER BY Ad", connection);
        var animals = new DataTable();
        adapter.Fill(animals);
        animals.Columns["Id"]!.AllowDBNull = true;
        var common = animals.NewRow();
        common["Id"] = DBNull.Value;
        common["Ad"] = "Ortak stok";
        common["Tur"] = "Tüm hayvanlar";
        animals.Rows.InsertAt(common, 0);
        animalBox.DisplayMember = "Ad";
        animalBox.ValueMember = "Id";
        animalBox.DataSource = animals;
        animalBox.SelectedIndex = 0;
    }

    private void LoadRows()
    {
        using var connection = new SqlConnection(DatabaseConnection);
        using var adapter = new SqlDataAdapter(@"SELECT s.Id, COALESCE(h.Ad + N' (' + h.Tur + N')', N'Ortak stok') AS Hayvan,
s.YemAdi AS [Yem / Mama], s.Miktar, s.Birim, s.MinimumStok AS [Uyarı alt sınırı],
s.SonKullanmaTarihi AS [Son kullanma tarihi], s.Notlar AS [Not],
CASE WHEN s.Miktar <= s.MinimumStok THEN N'Stok az' ELSE N'Yeterli' END AS Durum
FROM dbo.YemStoklari s LEFT JOIN dbo.Hayvanlar h ON h.Id=s.HayvanId ORDER BY Hayvan, s.YemAdi", connection);
        var table = new DataTable();
        adapter.Fill(table);
        grid.DataSource = table;
        if (grid.Columns.Contains("Id")) grid.Columns["Id"]!.Visible = false;
        if (grid.Columns.Contains("Son kullanma tarihi")) grid.Columns["Son kullanma tarihi"]!.DefaultCellStyle.Format = "dd.MM.yyyy";
    }

    private object SelectedAnimalId => animalBox.SelectedValue is int id ? id : DBNull.Value;

    private void AddStock()
    {
        if (string.IsNullOrWhiteSpace(foodBox.Text))
        {
            MessageBox.Show("Yem / mama adını yaz.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            using var connection = new SqlConnection(DatabaseConnection);
            connection.Open();
            using var command = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.YemStoklari WHERE YemAdi=@food AND Birim=@unit AND (HayvanId=@animal OR (HayvanId IS NULL AND @animal IS NULL)))
    UPDATE dbo.YemStoklari SET Miktar=Miktar+@amount, MinimumStok=@minimum, SonKullanmaTarihi=@expiry, Notlar=@notes, GuncellemeTarihi=SYSDATETIME()
    WHERE YemAdi=@food AND Birim=@unit AND (HayvanId=@animal OR (HayvanId IS NULL AND @animal IS NULL));
ELSE
    INSERT INTO dbo.YemStoklari (HayvanId, YemAdi, Miktar, Birim, MinimumStok, SonKullanmaTarihi, Notlar)
    VALUES (@animal, @food, @amount, @unit, @minimum, @expiry, @notes);", connection);
            AddParameters(command);
            command.ExecuteNonQuery();
            LoadRows();
            ClearInputs();
            MessageBox.Show("Stok miktarı eklendi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show("Stok eklenemedi.\n\n" + ex.Message, "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void UseStock()
    {
        if (string.IsNullOrWhiteSpace(foodBox.Text))
        {
            MessageBox.Show("Stoktan düşülecek yem / mama adını yaz.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            using var connection = new SqlConnection(DatabaseConnection);
            connection.Open();
            using var command = new SqlCommand(@"UPDATE dbo.YemStoklari SET Miktar=Miktar-@amount, GuncellemeTarihi=SYSDATETIME()
WHERE YemAdi=@food AND Birim=@unit AND (HayvanId=@animal OR (HayvanId IS NULL AND @animal IS NULL)) AND Miktar>=@amount", connection);
            command.Parameters.AddWithValue("@amount", amountBox.Value);
            command.Parameters.AddWithValue("@food", foodBox.Text.Trim());
            command.Parameters.AddWithValue("@unit", unitBox.Text);
            command.Parameters.AddWithValue("@animal", SelectedAnimalId);
            if (command.ExecuteNonQuery() == 0)
            {
                MessageBox.Show("Seçilen hayvan için bu yem/birim stokta yok veya miktar yetersiz.", "Stok yetersiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadRows();
            ClearInputs();
            MessageBox.Show("Kullanılan miktar stoktan düşüldü.", "Güncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show("Stok güncellenemedi.\n\n" + ex.Message, "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void AddParameters(SqlCommand command)
    {
        command.Parameters.AddWithValue("@animal", SelectedAnimalId);
        command.Parameters.AddWithValue("@food", foodBox.Text.Trim());
        command.Parameters.AddWithValue("@amount", amountBox.Value);
        command.Parameters.AddWithValue("@unit", unitBox.Text);
        command.Parameters.AddWithValue("@minimum", minimumBox.Value);
        command.Parameters.AddWithValue("@expiry", expiryBox.Checked ? expiryBox.Value.Date : DBNull.Value);
        command.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(noteBox.Text) ? DBNull.Value : noteBox.Text.Trim());
    }

    private void ClearInputs()
    {
        foodBox.Clear();
        amountBox.Value = 1;
        minimumBox.Value = 0;
        expiryBox.Value = DateTime.Today;
        expiryBox.Checked = false;
        noteBox.Clear();
        if (unitBox.Items.Count > 0) unitBox.SelectedIndex = 0;
        if (animalBox.Items.Count > 0) animalBox.SelectedIndex = 0;
        foodBox.Focus();
    }

    private void saveButton_Click(object? sender, EventArgs e) => AddStock();
    private void useButton_Click(object? sender, EventArgs e) => UseStock();
    private void clearButton_Click(object? sender, EventArgs e) => ClearInputs();
    private void btnAnaMenu_Click(object? sender, EventArgs e) => Close();
}
