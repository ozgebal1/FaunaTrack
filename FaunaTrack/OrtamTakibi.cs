
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace FaunaTrack
{
	public partial class OrtamTakibi : Form
	{
		private const string DatabaseConnection =
			@"Server=(localdb)\MSSQLLocalDB;Database=FaunaTrackDb;Integrated Security=true;Connect Timeout=30;";

		private DataGridView? gridControl;
		private ComboBox? ortamCombo;
		private ComboBox? temizlikCombo;
		private DateTimePicker? tarihPicker;
		private DateTimePicker? saatPicker;
		private NumericUpDown? sicaklikPicker;
		private NumericUpDown? nemPicker;
		private TextBox? notTextBox;
		private Button? kaydetButton;
		private Button? temizleButton;
		private Button? anaMenuButton;

		public OrtamTakibi()
		{
			InitializeComponent();
			

			KontrolleriBul();
			if (gridControl != null)
				KayitTablosuAraclari.Ekle(this, gridControl, DatabaseConnection, "OrtamTakibi", "Tarih", KayitlariYukle,
					new("Ortam / Yaşam Alanı", "Ortam", "Ortam", SqlDbType.NVarChar, true),
					new("Tarih", "Tarih", "Tarih", SqlDbType.Date, true),
					new("Saat", "Saat", "Saat (SS:DD)", SqlDbType.Time, true),
					new("Sıcaklık (°C)", "Sicaklik", "Sıcaklık (°C)", SqlDbType.Decimal),
					new("Nem (%)", "Nem", "Nem (%)", SqlDbType.Decimal),
					new("Temizlik Durumu", "TemizlikDurumu", "Temizlik durumu", SqlDbType.NVarChar),
					new("Not", "Notlar", "Not", SqlDbType.NVarChar));
			KontrolleriAyarla();
			BaglantilariKur();

			Load -= OrtamTakibi_Load;
			Load += OrtamTakibi_Load;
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
			List<Control> controls = TumKontrolleriGetir(this);

			gridControl = controls
				.OfType<DataGridView>()
				.FirstOrDefault();

			List<ComboBox> comboList = controls
				.OfType<ComboBox>()
				.OrderBy(c => c.Top)
				.ThenBy(c => c.Left)
				.ToList();

			if (comboList.Count >= 1)
				ortamCombo = comboList[0];

			if (comboList.Count >= 2)
				temizlikCombo = comboList[1];

			List<DateTimePicker> dateList = controls
				.OfType<DateTimePicker>()
				.OrderBy(c => c.Top)
				.ThenBy(c => c.Left)
				.ToList();

			if (dateList.Count >= 1)
				tarihPicker = dateList[0];

			if (dateList.Count >= 2)
				saatPicker = dateList[1];

			List<NumericUpDown> numericList = controls
				.OfType<NumericUpDown>()
				.OrderBy(c => c.Top)
				.ThenBy(c => c.Left)
				.ToList();

			if (numericList.Count >= 1)
				sicaklikPicker = numericList[0];

			if (numericList.Count >= 2)
				nemPicker = numericList[1];

			notTextBox = controls
				.OfType<TextBox>()
				.OrderByDescending(t => t.Width * t.Height)
				.FirstOrDefault();

			List<Button> buttons = controls
				.OfType<Button>()
				.ToList();

			kaydetButton = buttons.FirstOrDefault(b =>
				b.Text.Contains("Kaydet",
					StringComparison.OrdinalIgnoreCase));

			temizleButton = buttons.FirstOrDefault(b =>
				b.Text.Contains("Temizle",
					StringComparison.OrdinalIgnoreCase));

			anaMenuButton = buttons.FirstOrDefault(b =>
				b.Text.Contains("Ana Menü",
					StringComparison.OrdinalIgnoreCase));
		}

		private void KontrolleriAyarla()
		{
			if (ortamCombo != null)
			{
				ortamCombo.Items.Clear();
				ortamCombo.Items.AddRange(new object[]
				{
					"Kafes",
					"Akvaryum",
					"Teraryum",
					"Bahçe",
					"Ahır",
					"Kümes",
					"Diğer"
				});

				ortamCombo.DropDownStyle =
					ComboBoxStyle.DropDownList;
			}

			if (temizlikCombo != null)
			{
				temizlikCombo.Items.Clear();
				temizlikCombo.Items.AddRange(new object[]
				{
					"Temiz",
					"Temizlenmeli",
					"Kirli"
				});

				temizlikCombo.DropDownStyle =
					ComboBoxStyle.DropDownList;
			}

			if (tarihPicker != null)
			{
				tarihPicker.Format =
					DateTimePickerFormat.Short;

				tarihPicker.Value = DateTime.Today;
			}

			if (saatPicker != null)
			{
				saatPicker.Format =
					DateTimePickerFormat.Time;

				saatPicker.ShowUpDown = true;
				saatPicker.Value = DateTime.Now;
			}

			if (sicaklikPicker != null)
			{
				sicaklikPicker.DecimalPlaces = 1;
				sicaklikPicker.Minimum = -50;
				sicaklikPicker.Maximum = 100;
			}

			if (nemPicker != null)
			{
				nemPicker.DecimalPlaces = 1;
				nemPicker.Minimum = 0;
				nemPicker.Maximum = 100;
			}

			if (gridControl != null)
			{
				gridControl.ReadOnly = true;
				gridControl.AllowUserToAddRows = false;
				gridControl.AllowUserToDeleteRows = false;
				gridControl.SelectionMode =
					DataGridViewSelectionMode.FullRowSelect;

				gridControl.AutoSizeColumnsMode =
					DataGridViewAutoSizeColumnsMode.Fill;
			}
		}

		private void BaglantilariKur()
		{
			if (kaydetButton != null)
			{
				kaydetButton.Click -= Kaydet_Click;
				kaydetButton.Click += Kaydet_Click;
			}

			if (temizleButton != null)
			{
				temizleButton.Click -= Temizle_Click;
				temizleButton.Click += Temizle_Click;
			}

			if (anaMenuButton != null)
			{
				anaMenuButton.Click -= AnaMenu_Click;
				anaMenuButton.Click += AnaMenu_Click;
			}
		}

		private void OrtamTakibi_Load(object? sender, EventArgs e)
		{
			try
			{
				TabloyuOlustur();
				KayitlariYukle();
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Ortam Takibi açılırken hata oluştu:\n\n" +
					ex.Message,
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
IF OBJECT_ID(N'dbo.OrtamTakibi', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrtamTakibi
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Ortam NVARCHAR(100) NOT NULL,
        Tarih DATE NOT NULL,
        Saat TIME NOT NULL,
        Sicaklik DECIMAL(5,2) NULL,
        Nem DECIMAL(5,2) NULL,
        TemizlikDurumu NVARCHAR(50) NULL,
        Notlar NVARCHAR(500) NULL,
        KayitTarihi DATETIME2 NOT NULL
            DEFAULT SYSDATETIME()
    );
END";

			using SqlCommand command =
				new SqlCommand(sql, connection);

			command.ExecuteNonQuery();
		}

		private void KayitlariYukle()
		{
			if (gridControl == null)
				return;

			using SqlConnection connection =
				new SqlConnection(DatabaseConnection);

			string sql = @"
SELECT
    Id,
    Ortam AS [Ortam / Yaşam Alanı],
    Tarih,
    CONVERT(VARCHAR(5), Saat, 108) AS Saat,
    Sicaklik AS [Sıcaklık (°C)],
    Nem AS [Nem (%)],
    TemizlikDurumu AS [Temizlik Durumu],
    Notlar AS [Not]
FROM dbo.OrtamTakibi
ORDER BY Tarih DESC, Saat DESC";

			using SqlDataAdapter adapter =
				new SqlDataAdapter(sql, connection);

			DataTable table = new DataTable();
			adapter.Fill(table);

			DataGridView? grid = gridControl;
			if (grid is null) return;
			grid.DataSource = table;

			if (grid.Columns["Id"] is DataGridViewColumn idColumn)
				idColumn.Visible = false;

			if (grid.Columns["Tarih"] is DataGridViewColumn dateColumn)
			{
				dateColumn.DefaultCellStyle.Format = "dd.MM.yyyy";
			}
		}

		private void Kaydet_Click(object? sender, EventArgs e)
		{
			if (ortamCombo == null ||
				tarihPicker == null ||
				saatPicker == null)
			{
				MessageBox.Show(
					"Ortam, tarih veya saat kontrolü bulunamadı.");

				return;
			}

			if (ortamCombo.SelectedIndex == -1)
			{
				MessageBox.Show("Ortam / yaşam alanı seç.");
				return;
			}

			try
			{
				using SqlConnection connection =
					new SqlConnection(DatabaseConnection);

				connection.Open();

				string sql = @"
INSERT INTO dbo.OrtamTakibi
(
    Ortam,
    Tarih,
    Saat,
    Sicaklik,
    Nem,
    TemizlikDurumu,
    Notlar
)
VALUES
(
    @Ortam,
    @Tarih,
    @Saat,
    @Sicaklik,
    @Nem,
    @TemizlikDurumu,
    @Notlar
)";

				using SqlCommand command =
					new SqlCommand(sql, connection);

				command.Parameters.Add(
					"@Ortam",
					SqlDbType.NVarChar,
					100).Value = ortamCombo.Text;

				command.Parameters.Add(
					"@Tarih",
					SqlDbType.Date).Value =
					tarihPicker.Value.Date;

				command.Parameters.Add(
					"@Saat",
					SqlDbType.Time).Value =
					saatPicker.Value.TimeOfDay;

				SqlParameter sicaklikParam =
					command.Parameters.Add(
						"@Sicaklik",
						SqlDbType.Decimal);

				sicaklikParam.Precision = 5;
				sicaklikParam.Scale = 2;

				sicaklikParam.Value =
					sicaklikPicker == null
						? DBNull.Value
						: (object)sicaklikPicker.Value;

				SqlParameter nemParam =
					command.Parameters.Add(
						"@Nem",
						SqlDbType.Decimal);

				nemParam.Precision = 5;
				nemParam.Scale = 2;

				nemParam.Value =
					nemPicker == null
						? DBNull.Value
						: (object)nemPicker.Value;

				command.Parameters.Add(
					"@TemizlikDurumu",
					SqlDbType.NVarChar,
					50).Value =
					temizlikCombo == null ||
					temizlikCombo.SelectedIndex == -1
						? DBNull.Value
						: (object)temizlikCombo.Text;

				command.Parameters.Add(
					"@Notlar",
					SqlDbType.NVarChar,
					500).Value =
					notTextBox == null ||
					string.IsNullOrWhiteSpace(notTextBox.Text)
						? DBNull.Value
						: (object)notTextBox.Text.Trim();

				command.ExecuteNonQuery();

				KayitlariYukle();
				AlanlariTemizle();

				MessageBox.Show(
					"Ortam takibi kaydedildi.",
					"Başarılı",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Kayıt sırasında hata oluştu:\n\n" +
					ex.Message,
					"Kayıt Hatası",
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
			if (ortamCombo != null)
				ortamCombo.SelectedIndex = -1;

			if (temizlikCombo != null)
				temizlikCombo.SelectedIndex = -1;

			if (tarihPicker != null)
				tarihPicker.Value = DateTime.Today;

			if (saatPicker != null)
				saatPicker.Value = DateTime.Now;

			if (sicaklikPicker != null)
				sicaklikPicker.Value = 0;

			if (nemPicker != null)
				nemPicker.Value = 0;

			if (notTextBox != null)
				notTextBox.Clear();
		}

		private void AnaMenu_Click(object? sender, EventArgs e)
		{
			Close();
		}
	}
}
