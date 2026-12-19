
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace FaunaTrack
{
	public partial class BeslenmeTakibiForm : Form
	{
		private const string MasterConnectionString =
			@"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=30;";

		private const string ConnectionString =
			@"Server=(localdb)\MSSQLLocalDB;Database=FaunaTrackDb;Integrated Security=true;Connect Timeout=30;";

		public BeslenmeTakibiForm()
		{
			InitializeComponent();
			KayitTablosuAraclari.Ekle(this, grid, ConnectionString, "BeslenmeKayitlari", "Tarih ve Saat", LoadRows,
				new("Mama / Yem", "MamaYem", "Mama / yem", SqlDbType.NVarChar, true),
				new("Miktar", "Miktar", "Miktar", SqlDbType.Decimal, true),
				new("Birim", "Birim", "Birim", SqlDbType.NVarChar, true),
				new("Tarih ve Saat", "TarihSaat", "Tarih ve saat", SqlDbType.DateTime2, true),
				new("Not", "Notlar", "Not", SqlDbType.NVarChar));
			

			Text = "Hayvan Bakım - Beslenme Takibi";
			Icon = new Icon(Path.Combine(AppContext.BaseDirectory, "HayvanBakim.ico"));

			Load += (_, _) => InitializeAndLoad();
		}

		private void InitializeAndLoad()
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

IF OBJECT_ID(N'dbo.BeslenmeKayitlari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BeslenmeKayitlari (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id),
        MamaYem NVARCHAR(120) NOT NULL,
        Miktar DECIMAL(10,2) NOT NULL,
        Birim NVARCHAR(20) NOT NULL,
        TarihSaat DATETIME2 NOT NULL,
        Notlar NVARCHAR(500) NULL
    );
END;", connection))
				{
					create.ExecuteNonQuery();
				}

				using var adapter = new SqlDataAdapter(
					"SELECT Id, Ad, Tur FROM dbo.Hayvanlar ORDER BY Ad",
					connection);

				var animals = new DataTable();
				adapter.Fill(animals);

				animalBox.DisplayMember = "Ad";
				animalBox.ValueMember = "Id";
				animalBox.DataSource = animals;

				LoadRows();
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Beslenme kaydı başlatılamadı.\n\n" + ex.Message,
					"Veritabanı",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
		}

		private static void EnsureDatabase()
		{
			using var connection =
				new SqlConnection(MasterConnectionString);

			connection.Open();

			using var command = new SqlCommand(
				"IF DB_ID(N'FaunaTrackDb') IS NULL CREATE DATABASE FaunaTrackDb;",
				connection);

			command.ExecuteNonQuery();
		}

		private void LoadRows()
		{
			using var connection = new SqlConnection(ConnectionString);

			using var adapter = new SqlDataAdapter(@"
SELECT
    b.Id,
    h.Ad AS Hayvan,
    h.Tur,
    b.MamaYem AS [Mama / Yem],
    b.Miktar,
    b.Birim,
    b.TarihSaat AS [Tarih ve Saat],
    b.Notlar AS [Not]
FROM dbo.BeslenmeKayitlari b
JOIN dbo.Hayvanlar h ON h.Id = b.HayvanId
ORDER BY b.TarihSaat DESC;", connection);

			var table = new DataTable();
			adapter.Fill(table);

			grid.DataSource = table;

			if (grid.Columns.Contains("Id"))
				grid.Columns["Id"]!.Visible = false;
		}

		private void SaveFeeding()
		{
			if (animalBox.SelectedValue == null ||
				string.IsNullOrWhiteSpace(foodBox.Text))
			{
				MessageBox.Show(
					"Hayvan seç ve mama/yem adını gir.",
					"Eksik bilgi",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning);

				return;
			}

			try
			{
				using var connection = new SqlConnection(ConnectionString);
				connection.Open();

				using var command = new SqlCommand(@"
INSERT INTO dbo.BeslenmeKayitlari
(HayvanId, MamaYem, Miktar, Birim, TarihSaat, Notlar)
VALUES
(@animal, @food, @amount, @unit, @when, @notes);", connection);

				command.Parameters.AddWithValue("@animal", animalBox.SelectedValue);
				command.Parameters.AddWithValue("@food", foodBox.Text.Trim());
				command.Parameters.AddWithValue("@amount", amountBox.Value);
				command.Parameters.AddWithValue("@unit", unitBox.Text);
				command.Parameters.AddWithValue(
					"@when", dateBox.Value.Date + timeBox.Value.TimeOfDay);

				command.Parameters.AddWithValue(
					"@notes",
					string.IsNullOrWhiteSpace(noteBox.Text)
						? DBNull.Value
						: noteBox.Text.Trim());

				command.ExecuteNonQuery();

				LoadRows();
				ClearInputs();

				MessageBox.Show(
					"Beslenme kaydı eklendi.",
					"Kaydedildi",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Kayıt sırasında hata oluştu.\n\n" + ex.Message,
					"Kayıt hatası",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
		}

		private void saveButton_Click(object? sender, EventArgs e)
		{
			SaveFeeding();
		}

		private void clearButton_Click(object? sender, EventArgs e)
		{
			ClearInputs();
		}

		private void ClearInputs()
		{
			foodBox.Clear();
			amountBox.Value = amountBox.Minimum;
			dateBox.Value = DateTime.Today;
			timeBox.Value = DateTime.Now;
			noteBox.Clear();
			foodBox.Focus();
		}

		private void btnAnaMenu_Click(object? sender, EventArgs e)
		{
			this.Close();
		}
	}
}
