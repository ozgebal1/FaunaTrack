
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace FaunaTrack
{
	public partial class SaglikKayitlariForm : Form
	{
		private const string MasterConnectionString =
			@"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=30;";

		private const string ConnectionString =
			@"Server=(localdb)\MSSQLLocalDB;Database=FaunaTrackDb;Integrated Security=true;Connect Timeout=30;";

		public SaglikKayitlariForm()
		{
			InitializeComponent();
			KayitTablosuAraclari.Ekle(this, dgvSaglik, ConnectionString, "SaglikKayitlari", "Tarih", LoadRows,
				new("KayitTuru", "KayitTuru", "Kayıt türü", SqlDbType.NVarChar, true),
				new("Tarih", "Tarih", "Tarih", SqlDbType.Date, true),
				new("Veteriner", "Veteriner", "Veteriner", SqlDbType.NVarChar),
				new("Teshis", "Teshis", "Teşhis", SqlDbType.NVarChar),
				new("Tedavi", "Tedavi", "Tedavi", SqlDbType.NVarChar),
				new("Notlar", "Notlar", "Not", SqlDbType.NVarChar));
			

			Text = "Hayvan Bakım - Sağlık Kayıtları";

			Load += SaglikKayitlariForm_Load;

			tnKaydet.Click += btnKaydet_Click;
			btnTemizle.Click += btnTemizle_Click;

			dgvSaglik.AutoGenerateColumns = false;
			dgvSaglik.Columns.Clear();

			dgvSaglik.Columns.Add("colHayvan", "Hayvan Adı");
			dgvSaglik.Columns.Add("colKayitTuru", "Kayıt Türü");
			dgvSaglik.Columns.Add("colTarih", "Tarih");
			dgvSaglik.Columns.Add("colVeteriner", "Veteriner");
			dgvSaglik.Columns.Add("colTeshis", "Teşhis");
			dgvSaglik.Columns.Add("colTedavi", "Tedavi");

			dgvSaglik.Columns["colHayvan"]!.DataPropertyName = "Hayvan";
			dgvSaglik.Columns["colKayitTuru"]!.DataPropertyName = "KayitTuru";
			dgvSaglik.Columns["colTarih"]!.DataPropertyName = "Tarih";
			dgvSaglik.Columns["colVeteriner"]!.DataPropertyName = "Veteriner";
			dgvSaglik.Columns["colTeshis"]!.DataPropertyName = "Teshis";
			dgvSaglik.Columns["colTedavi"]!.DataPropertyName = "Tedavi";
		}

		private void SaglikKayitlariForm_Load(object? sender, EventArgs e)
		{
			try
			{
				using (var master = new SqlConnection(MasterConnectionString))
				{
					master.Open();

					using var createDb = new SqlCommand(
						"IF DB_ID(N'FaunaTrackDb') IS NULL CREATE DATABASE FaunaTrackDb;",
						master);

					createDb.ExecuteNonQuery();
				}

				using var connection = new SqlConnection(ConnectionString);
				connection.Open();

				using (var create = new SqlCommand(@"
IF OBJECT_ID(N'dbo.SaglikKayitlari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SaglikKayitlari
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id),
        KayitTuru NVARCHAR(80) NOT NULL,
        Tarih DATE NOT NULL,
        Veteriner NVARCHAR(120) NULL,
        Teshis NVARCHAR(250) NULL,
        Tedavi NVARCHAR(250) NULL,
        Notlar NVARCHAR(500) NULL
    );
END;", connection))
				{
					create.ExecuteNonQuery();
				}

				using var adapter = new SqlDataAdapter(
					"SELECT Id, Ad FROM dbo.Hayvanlar ORDER BY Ad",
					connection);

				var animals = new DataTable();
				adapter.Fill(animals);

				cmbHayvan.DisplayMember = "Ad";
				cmbHayvan.ValueMember = "Id";
				cmbHayvan.DataSource = animals;
				cmbHayvan.SelectedIndex = -1;

				cmbKayitTürü.Items.Clear();

				cmbKayitTürü.Items.AddRange(new object[]
				{
					"Muayene",
					"Aşı",
					"Hastalık",
					"Yaralanma",
					"İlaç Kullanımı",
					"Veteriner Kontrolü"
				});

				cmbKayitTürü.SelectedIndex = -1;

				LoadRows();
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Sağlık kayıtları yüklenemedi.\n\n" + ex.Message,
					"Veritabanı Hatası",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
		}

		private void LoadRows()
		{
			using var connection = new SqlConnection(ConnectionString);

			using var adapter = new SqlDataAdapter(@"
SELECT
    s.Id,
    h.Ad AS Hayvan,
    s.KayitTuru,
    s.Tarih,
    s.Veteriner,
    s.Teshis,
    s.Tedavi,
    s.Notlar
FROM dbo.SaglikKayitlari s
INNER JOIN dbo.Hayvanlar h ON h.Id = s.HayvanId
ORDER BY s.Tarih DESC;", connection);

			var table = new DataTable();
			adapter.Fill(table);

			dgvSaglik.DataSource = table;
		}

		private void SaveRecord()
		{
			if (cmbHayvan.SelectedValue == null ||
				cmbKayitTürü.SelectedIndex == -1)
			{
				MessageBox.Show(
					"Lütfen hayvan ve kayıt türü seç.",
					"Eksik Bilgi",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning);
				return;
			}

			try
			{
				using var connection = new SqlConnection(ConnectionString);
				connection.Open();

				using var command = new SqlCommand(@"
INSERT INTO dbo.SaglikKayitlari
(HayvanId, KayitTuru, Tarih, Veteriner, Teshis, Tedavi, Notlar)
VALUES
(@HayvanId, @KayitTuru, @Tarih, @Veteriner, @Teshis, @Tedavi, @Notlar);",
					connection);

				command.Parameters.AddWithValue("@HayvanId", cmbHayvan.SelectedValue);
				command.Parameters.AddWithValue("@KayitTuru", cmbKayitTürü.Text);
				command.Parameters.AddWithValue("@Tarih", dtpTarih.Value.Date);

				command.Parameters.AddWithValue("@Veteriner",
					string.IsNullOrWhiteSpace(txtVeteriner.Text)
					? (object)DBNull.Value : txtVeteriner.Text.Trim());

				command.Parameters.AddWithValue("@Teshis",
					string.IsNullOrWhiteSpace(txtTeshis.Text)
					? (object)DBNull.Value : txtTeshis.Text.Trim());

				command.Parameters.AddWithValue("@Tedavi",
					string.IsNullOrWhiteSpace(txtTedavi.Text)
					? (object)DBNull.Value : txtTedavi.Text.Trim());

				command.Parameters.AddWithValue("@Notlar",
					string.IsNullOrWhiteSpace(txtNotlar.Text)
					? (object)DBNull.Value : txtNotlar.Text.Trim());

				command.ExecuteNonQuery();

				LoadRows();
				ClearInputs();

				MessageBox.Show(
					"Sağlık kaydı başarıyla eklendi!",
					"Kaydedildi",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Kayıt eklenemedi.\n\n" + ex.Message,
					"Kayıt Hatası",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
		}

		private void btnKaydet_Click(object? sender, EventArgs e)
		{
			SaveRecord();
		}

		private void btnTemizle_Click(object? sender, EventArgs e)
		{
			ClearInputs();
		}

		private void ClearInputs()
		{
			cmbHayvan.SelectedIndex = -1;
			cmbKayitTürü.SelectedIndex = -1;

			dtpTarih.Value = DateTime.Today;

			txtVeteriner.Clear();
			txtTeshis.Clear();
			txtTedavi.Clear();
			txtNotlar.Clear();

			cmbHayvan.Focus();
		}

		private void btnAnaMenu_Click(object sender, EventArgs e)
		{
			this.Close();

		}

		private void SaglikKayitlariForm_Load_1(object sender, EventArgs e)
		{

		}
	}
}
