using System.Drawing.Imaging;

namespace FaunaTrack;

/// <summary>Applies the shared Hayvan Bakım page heading, logo and colors.</summary>
internal static class FormGorselStil
{
    private static readonly Color Lacivert = Color.FromArgb(24, 45, 78);
    private static readonly Color Yesil = Color.FromArgb(28, 166, 102);
    private static readonly Color AcikYesil = Color.FromArgb(218, 241, 224);

    public static void Uygula(Form form, string sayfaAdi, Label baslik, bool ustBolumAyir = false, bool anaSayfa = false)
    {
        form.Text = anaSayfa ? "Hayvan Bakım - Ana Menü" : $"Hayvan Bakım - {sayfaAdi}";
        baslik.Text = sayfaAdi;
        baslik.Font = new Font("Segoe UI Semibold", anaSayfa ? 22F : 20F, FontStyle.Bold);
        baslik.ForeColor = Lacivert;
        baslik.AutoSize = true;
        baslik.Location = anaSayfa ? new Point(318, 16) : new Point(24, 12);
        baslik.BringToFront();

        if (ustBolumAyir)
            FormBolumunuAsagiAl(form, baslik);

        string logoYolu = Path.Combine(AppContext.BaseDirectory, "HayvanBakim.png");
        if (File.Exists(logoYolu) && form.Controls["pageLogo"] is null)
        {
            var logo = new PictureBox
            {
                Name = "pageLogo",
                Image = Image.FromFile(logoYolu),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Size = new Size(48, 48),
                Location = anaSayfa ? new Point(266, 12) : new Point(form.ClientSize.Width - 162, 7),
                TabStop = false
            };
            form.Controls.Add(logo);
            logo.BringToFront();
            form.Disposed += (_, _) => logo.Image?.Dispose();
        }

        foreach (Control control in TumKontroller(form))
        {
            if (control == baslik || control.Name == "pageLogo")
                continue;

            if (control is Label)
            {
                control.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                control.ForeColor = Lacivert;
            }
            else if (control is TextBox textBox)
            {
                textBox.Font = new Font("Segoe UI", 10.5F);
                textBox.ForeColor = Lacivert;
                if (textBox.Multiline)
                    textBox.BackColor = Color.FromArgb(186, 231, 204);
            }
            else if (control is ComboBox or DateTimePicker or NumericUpDown)
            {
                control.Font = new Font("Segoe UI", 10.5F);
                control.ForeColor = Lacivert;
            }
            else if (control is Button button)
            {
                button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.ForeColor = Color.White;

                if (button.Text.Contains("Ana Menü", StringComparison.OrdinalIgnoreCase))
                    button.BackColor = Lacivert;
                else if (button.Text.Contains("Kaydet", StringComparison.OrdinalIgnoreCase) || button.Text.Contains("Ekle", StringComparison.OrdinalIgnoreCase))
                    button.BackColor = Yesil;
                else
                    button.BackColor = Color.FromArgb(47, 111, 91);

                button.UseVisualStyleBackColor = false;
            }
            else if (control is DataGridView grid)
            {
                grid.BackgroundColor = Color.FromArgb(247, 250, 247);
                grid.BorderStyle = BorderStyle.FixedSingle;
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Lacivert;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
                grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
                grid.DefaultCellStyle.ForeColor = Lacivert;
                grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 232, 218);
                grid.DefaultCellStyle.SelectionForeColor = Lacivert;
                grid.RowTemplate.Height = 28;
            }
        }

        if (anaSayfa)
        {
            form.BackColor = Color.White;
            foreach (Button button in TumKontroller(form).OfType<Button>())
            {
                button.BackColor = AcikYesil;
                button.ForeColor = Lacivert;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = Color.FromArgb(185, 211, 190);
                button.FlatAppearance.BorderSize = 1;
                button.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
                button.UseVisualStyleBackColor = false;
            }

            string watermarkPath = Path.Combine(AppContext.BaseDirectory, "HayvanBakim.png");
            if (File.Exists(watermarkPath) && form.Controls["pageWatermark"] is null)
            {
                Image watermarkImage = Image.FromFile(watermarkPath);
                var watermark = new WatermarkControl
                    (watermarkImage)
                { Name = "pageWatermark", Location = new Point(190, 72),
                  Size = new Size(Math.Max(400, form.ClientSize.Width - 205), form.ClientSize.Height - 86),
                  Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
                form.Controls.Add(watermark);
                watermark.SendToBack();
                watermark.Disposed += (_, _) => watermarkImage.Dispose();
            }
        }
    }

    private static void FormBolumunuAsagiAl(Form form, Control baslik)
    {
        const int kaydirma = 58;
        foreach (Control control in form.Controls)
        {
            if (control == baslik || control.Name == "pageLogo" ||
                (control is Button button && button.Text.Contains("Ana Menü", StringComparison.OrdinalIgnoreCase)))
                continue;

            control.Top += kaydirma;
        }

        int altSinir = form.Controls.Cast<Control>()
            .Where(control => control != baslik && control.Name != "pageLogo")
            .Select(control => control.Bottom)
            .DefaultIfEmpty(form.ClientSize.Height)
            .Max();
        if (altSinir + 16 > form.ClientSize.Height)
            form.ClientSize = new Size(form.ClientSize.Width, altSinir + 16);
    }

    private static IEnumerable<Control> TumKontroller(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            yield return control;
            foreach (Control child in TumKontroller(control))
                yield return child;
        }
    }

    private sealed class WatermarkControl : Control
    {
        private readonly Image _image;

        public WatermarkControl(Image image)
        {
            _image = image;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            float scale = Math.Min((float)ClientSize.Width / _image.Width, (float)ClientSize.Height / _image.Height);
            int width = (int)(_image.Width * scale);
            int height = (int)(_image.Height * scale);
            var target = new Rectangle((ClientSize.Width - width) / 2, (ClientSize.Height - height) / 2, width, height);
            using var attributes = new ImageAttributes();
            var matrix = new ColorMatrix { Matrix33 = 0.13f };
            attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
            e.Graphics.DrawImage(_image, target, 0, 0, _image.Width, _image.Height, GraphicsUnit.Pixel, attributes);
        }
    }
}
