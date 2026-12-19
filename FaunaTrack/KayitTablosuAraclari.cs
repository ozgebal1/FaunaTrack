using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace FaunaTrack;

internal sealed record KayitAlani(string Kolon, string SqlKolon, string Baslik, SqlDbType Tur, bool Zorunlu = false);

internal static class KayitTablosuAraclari
{
    private sealed class FiltreDurumu
    {
        public string Metin { get; set; } = string.Empty;
        public DateTime? Baslangic { get; set; }
        public DateTime? Bitis { get; set; }
    }

    public static void Ekle(Form form, DataGridView grid, string connectionString, string table,
        string tarihKolonu, Action yenile, params KayitAlani[] alanlar) =>
        EkleConCrud(form, grid, connectionString, table, tarihKolonu, yenile, true, alanlar);

    public static void EkleConCrud(Form form, DataGridView grid, string connectionString, string table,
        string tarihKolonu, Action yenile, bool crud, params KayitAlani[] alanlar)
    {
        var filterState = new FiltreDurumu();
        var existingSearch = form.Controls.Find("searchBox", true).OfType<TextBox>().FirstOrDefault();

        void ApplyFilter()
        {
            if (grid.DataSource is not DataTable data) return;
            var clauses = new List<string>();
            var term = (existingSearch?.Text ?? filterState.Metin).Trim()
                .Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            if (term.Length > 0)
            {
                var searchClauses = new List<string>();
                foreach (DataColumn column in data.Columns)
                {
                    if (column.ColumnName.Equals("Id", StringComparison.OrdinalIgnoreCase)) continue;
                    if (column.DataType != typeof(string) && column.DataType != typeof(int) && column.DataType != typeof(long) && column.DataType != typeof(decimal)) continue;
                    var escaped = column.ColumnName.Replace("]", "]]" );
                    searchClauses.Add($"CONVERT([{escaped}], 'System.String') LIKE '%{term}%'");
                }
                if (searchClauses.Count > 0) clauses.Add("(" + string.Join(" OR ", searchClauses) + ")");
            }
            if (data.Columns.Contains(tarihKolonu) && data.Columns[tarihKolonu]!.DataType == typeof(DateTime))
            {
                var escapedDate = tarihKolonu.Replace("]", "]]" );
                if (filterState.Baslangic.HasValue) clauses.Add($"[{escapedDate}] >= #{filterState.Baslangic.Value.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture)}#");
                if (filterState.Bitis.HasValue) clauses.Add($"[{escapedDate}] < #{filterState.Bitis.Value.AddDays(1).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture)}#");
            }
            data.DefaultView.RowFilter = string.Join(" AND ", clauses);
            foreach (DataGridViewColumn column in grid.Columns)
                if (column is DataGridViewTextBoxColumn) column.SortMode = DataGridViewColumnSortMode.Automatic;
        }

        var menu = new ContextMenuStrip();
        menu.Items.Add("Ara / tarih aralığı filtresi...", null, (_, _) => ShowFilterDialog(form, existingSearch, filterState, ApplyFilter));
        menu.Items.Add("Filtreyi temizle", null, (_, _) =>
        {
            filterState.Metin = string.Empty;
            filterState.Baslangic = null;
            filterState.Bitis = null;
            if (existingSearch is not null) existingSearch.Clear();
            ApplyFilter();
            yenile();
        });
        if (crud)
        {
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Seçili kaydı düzenle...", null, (_, _) => EditSelected(form, grid, connectionString, table, yenile, alanlar));
            menu.Items.Add("Seçili kaydı sil", null, (_, _) => DeleteSelected(form, grid, connectionString, table, yenile));
        }
        grid.ContextMenuStrip = menu;
        grid.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Right) return;
            var hit = grid.HitTest(e.X, e.Y);
            if (hit.RowIndex >= 0) grid.CurrentCell = grid.Rows[hit.RowIndex].Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
        };
        grid.DataBindingComplete += (_, _) => ApplyFilter();
        if (existingSearch is not null) existingSearch.TextChanged += (_, _) => ApplyFilter();
    }

    private static void ShowFilterDialog(Form owner, TextBox? existingSearch, FiltreDurumu filterState, Action apply)
    {
        using var dialog = new Form
        {
            Text = "Kayıtları Filtrele",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ClientSize = new Size(440, 205),
            BackColor = Color.White,
            Font = new Font("Segoe UI", 9.5F)
        };
        dialog.Controls.Add(new Label { Text = "Aranacak kelime", Location = new Point(16, 16), Size = new Size(125, 26), ForeColor = Color.FromArgb(24, 45, 78) });
        var search = new TextBox { Text = existingSearch?.Text ?? filterState.Metin, Location = new Point(150, 13), Size = new Size(270, 28) };
        dialog.Controls.Add(search);
        dialog.Controls.Add(new Label { Text = "Başlangıç tarihi", Location = new Point(16, 58), Size = new Size(125, 26), ForeColor = Color.FromArgb(24, 45, 78) });
        var from = new DateTimePicker { Location = new Point(150, 55), Size = new Size(160, 28), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = filterState.Baslangic.HasValue, Value = filterState.Baslangic ?? DateTime.Today };
        dialog.Controls.Add(from);
        dialog.Controls.Add(new Label { Text = "Bitiş tarihi", Location = new Point(16, 98), Size = new Size(125, 26), ForeColor = Color.FromArgb(24, 45, 78) });
        var to = new DateTimePicker { Location = new Point(150, 95), Size = new Size(160, 28), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = filterState.Bitis.HasValue, Value = filterState.Bitis ?? DateTime.Today };
        dialog.Controls.Add(to);
        var applyButton = MakeButton("Uygula", 250, Color.FromArgb(28, 166, 102));
        applyButton.Location = new Point(246, 151);
        applyButton.Click += (_, _) => { filterState.Metin = search.Text; filterState.Baslangic = from.Checked ? from.Value.Date : null; filterState.Bitis = to.Checked ? to.Value.Date : null; dialog.DialogResult = DialogResult.OK; dialog.Close(); };
        var cancelButton = MakeButton("Vazgeç", 334, Color.FromArgb(24, 45, 78));
        cancelButton.Location = new Point(334, 151);
        cancelButton.Click += (_, _) => dialog.Close();
        dialog.Controls.Add(applyButton);
        dialog.Controls.Add(cancelButton);
        if (dialog.ShowDialog(owner) == DialogResult.OK)
        {
            if (existingSearch is not null && existingSearch.Text != filterState.Metin) existingSearch.Text = filterState.Metin;
            apply();
        }
    }

    private static Button MakeButton(string text, int left, Color color) => new()
    {
        Text = text, Location = new Point(left, 5), Size = new Size(76, 30), FlatStyle = FlatStyle.Flat,
        BackColor = color, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold), UseVisualStyleBackColor = false
    };

    private static DataRowView? SelectedRow(DataGridView grid) => grid.CurrentRow?.DataBoundItem as DataRowView;

    private static void DeleteSelected(Form form, DataGridView grid, string connectionString, string table, Action reload)
    {
        var row = SelectedRow(grid);
        if (row is null || !row.Row.Table.Columns.Contains("Id"))
        {
            MessageBox.Show(form, "Önce tablodan bir kayıt seç.", "Kayıt seç", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show(form, "Seçili kaydı silmek istiyor musun?", "Kaydı sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            using var command = new SqlCommand($"DELETE FROM dbo.[{table}] WHERE Id=@id", connection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = row["Id"];
            command.ExecuteNonQuery();
            reload();
        }
        catch (Exception ex) { MessageBox.Show(form, "Kayıt silinemedi.\n\n" + ex.Message, "Silme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private static void EditSelected(Form owner, DataGridView grid, string connectionString, string table, Action reload, KayitAlani[] fields)
    {
        var row = SelectedRow(grid);
        if (row is null || !row.Row.Table.Columns.Contains("Id"))
        {
            MessageBox.Show(owner, "Önce tablodan bir kayıt seç.", "Kayıt seç", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new Form
        {
            Text = "Kaydı Düzenle", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false, ClientSize = new Size(470, Math.Max(170, fields.Length * 48 + 62)),
            BackColor = Color.White, Font = new Font("Segoe UI", 9.5F)
        };
        var edits = new List<(KayitAlani field, TextBox box)>();
        for (var i = 0; i < fields.Length; i++)
        {
            var field = fields[i];
            if (!row.Row.Table.Columns.Contains(field.Kolon)) continue;
            var y = 14 + i * 44;
            dialog.Controls.Add(new Label { Text = field.Baslik, Location = new Point(14, y + 4), Size = new Size(150, 26), ForeColor = Color.FromArgb(24, 45, 78) });
            var value = row[field.Kolon] is DBNull ? "" : Convert.ToString(row[field.Kolon], CultureInfo.CurrentCulture) ?? "";
            var box = new TextBox { Text = value, Location = new Point(170, y), Size = new Size(280, 29) };
            dialog.Controls.Add(box);
            edits.Add((field, box));
        }
        var save = MakeButton("Kaydet", 270, Color.FromArgb(28, 166, 102));
        save.Location = new Point(272, dialog.ClientSize.Height - 42);
        save.Click += (_, _) =>
        {
            try
            {
                using var connection = new SqlConnection(connectionString);
                connection.Open();
                var setters = string.Join(", ", edits.Select((e, i) => $"[{e.field.SqlKolon}]=@p{i}"));
                using var command = new SqlCommand($"UPDATE dbo.[{table}] SET {setters} WHERE Id=@id", connection);
                for (var i = 0; i < edits.Count; i++)
                {
                    var (field, box) = edits[i];
                    if (field.Zorunlu && string.IsNullOrWhiteSpace(box.Text)) throw new InvalidOperationException($"{field.Baslik} boş bırakılamaz.");
                    command.Parameters.Add($"@p{i}", field.Tur).Value = ParseValue(box.Text, field.Tur);
                }
                command.Parameters.Add("@id", SqlDbType.Int).Value = row["Id"];
                command.ExecuteNonQuery();
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            }
            catch (Exception ex) { MessageBox.Show(dialog, ex.Message, "Güncelleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        };
        var cancel = MakeButton("Vazgeç", 356, Color.FromArgb(24, 45, 78));
        cancel.Location = new Point(356, dialog.ClientSize.Height - 42);
        cancel.Click += (_, _) => dialog.Close();
        dialog.Controls.Add(save);
        dialog.Controls.Add(cancel);
        if (dialog.ShowDialog(owner) == DialogResult.OK) reload();
    }

    private static object ParseValue(string value, SqlDbType type)
    {
        if (string.IsNullOrWhiteSpace(value)) return DBNull.Value;
        return type switch
        {
            SqlDbType.Date or SqlDbType.DateTime or SqlDbType.DateTime2 => DateTime.Parse(value, CultureInfo.CurrentCulture),
            SqlDbType.Time => TimeSpan.Parse(value, CultureInfo.CurrentCulture),
            SqlDbType.Decimal or SqlDbType.Money => decimal.Parse(value, CultureInfo.CurrentCulture),
            SqlDbType.Int => int.Parse(value, CultureInfo.CurrentCulture),
            SqlDbType.Bit => bool.Parse(value),
            _ => value.Trim()
        };
    }
}
