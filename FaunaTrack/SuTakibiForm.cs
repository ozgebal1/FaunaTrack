using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace FaunaTrack
{
	public partial class SuTakibiForm : Form
	{
		private const string DatabaseConnection =
			@"Server=(localdb)\MSSQLLocalDB;Database=FaunaTrackDb;Integrated Security=true;Connect Timeout=30;";

		private DateTimePicker? tarihPicker;
		private DateTimePicker? saatPicker;
		private NumericUpDown? miktarPicker;
		private TextBox? notTextBox;
		private Button? kaydetButton;
		private Button? temizleButton;

		public SuTakibiForm()
		{
			InitializeComponent();
			

			// Su işlemi seçenekleri
			comboBox2.Items.Clear();
			comboBox2.Items.Add("Su değişimi");
			comboBox2.Items.Add("Su ekleme");
			comboBox2.Items.Add("Su kabı temizliği");
			comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;

			// Formdaki kontrolleri türlerine göre bul
			KontrolleriBul();
			KayitTablosuAraclari.Ekle(this, grid, DatabaseConnection, "SuTakibi", "Tarih", KayitlariYukle,
				new("Su İşlemi", "SuIslemi", "Su işlemi", SqlDbType.NVarChar, true),
				new("Tarih", "Tarih", "Tarih", SqlDbType.Date, true),
				new("Saat", "Saat", "Saat (SS:DD)", SqlDbType.Time, true),
				new("Su Miktarı (ml)", "SuMiktariMl", "Su miktarı (ml)", SqlDbType.Decimal),
				new("Not", "Notlar", "Not", SqlDbType.NVarChar));

			// Saat kontrolünü saat biçimine ayarla
			if (saatPicker != null)
			{
				saatPicker.Format = DateTimePickerFormat.Time;
				saatPicker.ShowUpDown = true;
			}

			// Ana menüye dön
			btnAnamenü.Click -= button5_Click;
			btnAnamenü.Click += button5_Click;

			// Kaydet butonu
			if (kaydetButton != null)
			{
				kaydetButton.Click -= Kaydet_Click;
				kaydetButton.Click += Kaydet_Click;
			}

			// Temizle butonu
			if (temizleButton != null)
			{
				temizleButton.Click -= Temizle_Click;
				temizleButton.Click += Temizle_Click;
			}

			Load += SuTakibiForm_Load;
		}

		private List<Control> TumKontrolleriGetir(Control parent)
		{
			List<Control> liste = new List<Control>();

			foreach (Control control in parent.Controls)
			{
				liste.Add(control);
				liste.AddRange(TumKontrolleriGetir(control));
			}

			return liste;
		}

		private void KontrolleriBul()
		{
			List<Control> kontroller = TumKontrolleriGetir(this);

			// Formdaki iki tarih/saat kontrolünü bul
			DateTimePicker[] tarihSaatKontrolleri =
				kontroller.OfType<DateTimePicker>()
					.OrderBy(x => x.Top)
					.ToArray();

			if (tarihSaatKontrolleri.Length >= 2)
			{
				tarihPicker = tarihSaatKontrolleri[0];
				saatPicker = tarihSaatKontrolleri[1];
			}

			// Su miktarı
			miktarPicker = kontroller
				.OfType<NumericUpDown>()
				.FirstOrDefault();

			// Not alanı
			notTextBox = kontroller
				.OfType<TextBox>()
				.FirstOrDefault();

			// Kaydet ve Temizle butonlarını yazılarına göre bul
			kaydetButton = kontroller
				.OfType<Button>()
				.FirstOrDefault(x =>
					x.Text.Trim().Equals(
						"Kaydet",
						StringComparison.OrdinalIgnoreCase));

			temizleButton = kontroller
				.OfType<Button>()
				.FirstOrDefault(x =>
					x.Text.Trim().Equals(
						"Temizle",
						StringComparison.OrdinalIgnoreCase));
		}

		private void SuTakibiForm_Load(object? sender, EventArgs e)
		{
			try
			{
				TabloyuOlustur();
				HayvanlariYukle();
				KayitlariYukle();
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Su Takibi açılırken hata oluştu:\n\n" + ex.Message,
					"Hata",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
		}

		private void TabloyuOlustur()
		{
			using SqlConnection connection =
				new SqlConnection(DatabaseConnection);

			connection.Open();

			string sql = @"
IF OBJECT_ID(N'dbo.SuTakibi', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SuTakibi
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        HayvanId INT NOT NULL,
        SuIslemi NVARCHAR(50) NOT NULL,
        Tarih DATE NOT NULL,
        Saat TIME NOT NULL,
        SuMiktariMl DECIMAL(10,2) NULL,
        Notlar NVARCHAR(500) NULL,
        KayitTarihi DATETIME2 NOT NULL
            DEFAULT SYSDATETIME(),

        CONSTRAINT FK_SuTakibi_Hayvanlar
        FOREIGN KEY (HayvanId)
        REFERENCES dbo.Hayvanlar(Id)
    );
END";

			using SqlCommand command =
				new SqlCommand(sql, connection);

			command.ExecuteNonQuery();
		}

		private void HayvanlariYukle()
		{
			using SqlConnection connection =
				new SqlConnection(DatabaseConnection);

			using SqlDataAdapter adapter =
				new SqlDataAdapter(
					"SELECT Id, Ad FROM dbo.Hayvanlar ORDER BY Ad",
					connection);

			DataTable table = new DataTable();
			adapter.Fill(table);

			comboBox1.DataSource = null;
			comboBox1.DisplayMember = "Ad";
			comboBox1.ValueMember = "Id";
			comboBox1.DataSource = table;
			comboBox1.SelectedIndex = -1;
		}

		private void KayitlariYukle()
		{
			using SqlConnection connection =
				new SqlConnection(DatabaseConnection);

			string sql = @"
SELECT
    s.Id,
    h.Ad AS Hayvan,
    s.SuIslemi AS [Su İşlemi],
    s.Tarih,
    CONVERT(VARCHAR(5), s.Saat, 108) AS Saat,
    s.SuMiktariMl AS [Su Miktarı (ml)],
    s.Notlar AS [Not]
FROM dbo.SuTakibi s
INNER JOIN dbo.Hayvanlar h
    ON h.Id = s.HayvanId
ORDER BY s.Tarih DESC, s.Saat DESC";

			using SqlDataAdapter adapter =
				new SqlDataAdapter(sql, connection);

			DataTable table = new DataTable();
			adapter.Fill(table);

			// Designer'daki grid kullanılıyor
			grid.DataSource = table;
			grid.ReadOnly = true;
			grid.AllowUserToAddRows = false;
			grid.SelectionMode =
				DataGridViewSelectionMode.FullRowSelect;
			grid.AutoSizeColumnsMode =
				DataGridViewAutoSizeColumnsMode.Fill;

			if (grid.Columns["Id"] is DataGridViewColumn idColumn)
				idColumn.Visible = false;

			if (grid.Columns["Tarih"] is DataGridViewColumn dateColumn)
				dateColumn.DefaultCellStyle.Format = "dd.MM.yyyy";
		}

		private void Kaydet_Click(object? sender, EventArgs e)
		{
			if (comboBox1.SelectedIndex == -1)
			{
				MessageBox.Show("Önce hayvan seç.");
				return;
			}

			if (comboBox2.SelectedIndex == -1)
			{
				MessageBox.Show("Su işlemini seç.");
				return;
			}

			if (tarihPicker == null ||
				saatPicker == null ||
				miktarPicker == null ||
				notTextBox == null)
			{
				MessageBox.Show(
					"Tarih, saat, miktar veya not kontrolü bulunamadı.");
				return;
			}

			try
			{
				int hayvanId =
					Convert.ToInt32(comboBox1.SelectedValue);

				using SqlConnection connection =
					new SqlConnection(DatabaseConnection);

				connection.Open();

				string sql = @"
INSERT INTO dbo.SuTakibi
(
    HayvanId,
    SuIslemi,
    Tarih,
    Saat,
    SuMiktariMl,
    Notlar
)
VALUES
(
    @HayvanId,
    @SuIslemi,
    @Tarih,
    @Saat,
    @SuMiktariMl,
    @Notlar
)";

				using SqlCommand command =
					new SqlCommand(sql, connection);

				command.Parameters.AddWithValue(
					"@HayvanId", hayvanId);

				command.Parameters.AddWithValue(
					"@SuIslemi", comboBox2.Text);

				command.Parameters.AddWithValue(
					"@Tarih", tarihPicker.Value.Date);

				command.Parameters.AddWithValue(
					"@Saat", saatPicker.Value.TimeOfDay);

				object suMiktari =
					miktarPicker.Value == 0
						? DBNull.Value
						: (object)miktarPicker.Value;

				command.Parameters.AddWithValue(
					"@SuMiktariMl", suMiktari);

				object notlar =
					string.IsNullOrWhiteSpace(notTextBox.Text)
						? DBNull.Value
						: (object)notTextBox.Text.Trim();

				command.Parameters.AddWithValue(
					"@Notlar", notlar);

				command.ExecuteNonQuery();

				KayitlariYukle();
				AlanlariTemizle();

				MessageBox.Show(
					"Su takibi kaydedildi.",
					"Başarılı",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Kayıt sırasında hata oluştu:\n\n" + ex.Message,
					"Kayıt hatası",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
		}

		private void Temizle_Click(object? sender, EventArgs e)
		{
			AlanlariTemizle();
		}

		private void AlanlariTemizle()
		{
			comboBox1.SelectedIndex = -1;
			comboBox2.SelectedIndex = -1;

			if (tarihPicker != null)
				tarihPicker.Value = DateTime.Today;

			if (saatPicker != null)
				saatPicker.Value = DateTime.Now;

			if (miktarPicker != null)
				miktarPicker.Value = 0;

			if (notTextBox != null)
				notTextBox.Clear();
		}

		private void button5_Click(object? sender, EventArgs e)
		{
			Close();
		}

		private void comboBox2_SelectedIndexChanged(
			object? sender, EventArgs e)
		{
		}
	}
}
