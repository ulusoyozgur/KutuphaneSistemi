using KutuphaneSistemi.Data;
using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Forms;

/// <summary>Kitapları listeler; arama, ekleme, düzenleme ve silme işlemlerini sunar.</summary>
public class KitapListeForm : Form
{
    private readonly KitapRepository repo = new();

    private readonly TextBox txtArama = new();
    private readonly DataGridView grid = new();
    private readonly Button btnEkle = new();
    private readonly Button btnDuzenle = new();
    private readonly Button btnSil = new();
    private readonly Label lblDurum = new();

    public KitapListeForm()
    {
        ArayuzuKur();
        Load += (_, _) => Listele();
    }

    private void ArayuzuKur()
    {
        Text = "Kitaplar";
        ClientSize = new Size(1000, 600);
        MinimumSize = new Size(800, 450);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(248, 250, 252);

        // --- Üst çubuk: arama kutusu solda, işlem düğmeleri sağda ---
        var ustPanel = new Panel { Dock = DockStyle.Top, Height = 64, Padding = new Padding(16, 14, 16, 10) };

        txtArama.PlaceholderText = "🔍  Başlık, yazar veya türe göre ara...";
        txtArama.Width = 360;
        txtArama.Font = new Font("Segoe UI", 11F);
        txtArama.BorderStyle = BorderStyle.FixedSingle;
        txtArama.Location = new Point(16, 16);
        txtArama.TextChanged += (_, _) => Listele();

        // Ekle: yeşil dolu düğme
        DuzenleDugme(btnEkle, "+ Yeni Kitap", Color.FromArgb(22, 163, 74), Color.White, dolu: true);
        btnEkle.Click += (_, _) => Ekle();

        // Düzenle: mavi çerçeveli düğme
        DuzenleDugme(btnDuzenle, "Düzenle", Color.FromArgb(37, 99, 235), Color.FromArgb(37, 99, 235), dolu: false);
        btnDuzenle.Click += (_, _) => Duzenle();

        // Sil: kırmızı yazılı, zemini olmayan düğme
        DuzenleDugme(btnSil, "Sil", Color.Transparent, Color.FromArgb(220, 38, 38), dolu: false);
        btnSil.FlatAppearance.BorderSize = 0;
        btnSil.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
        btnSil.Click += (_, _) => Sil();

        var dugmeler = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            WrapContents = false
        };
        dugmeler.Controls.Add(btnEkle);
        dugmeler.Controls.Add(btnDuzenle);
        dugmeler.Controls.Add(btnSil);

        ustPanel.Controls.Add(txtArama);
        ustPanel.Controls.Add(dugmeler);

        // --- Tablo ---
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoGenerateColumns = false;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(226, 232, 240);
        grid.RowTemplate.Height = 34;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 65, 85);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 252);
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Duzenle(); };
        grid.CellFormatting += Grid_CellFormatting;

        SutunEkle(nameof(Kitap.Baslik), "Başlık", 30);
        SutunEkle(nameof(Kitap.Yazar), "Yazar", 20);
        SutunEkle(nameof(Kitap.Tur), "Tür", 12);
        SutunEkle(nameof(Kitap.Yayinevi), "Yayınevi", 14);
        SutunEkle(nameof(Kitap.BasimYili), "Yıl", 7, ortala: true);
        SutunEkle(nameof(Kitap.Adet), "Adet", 7, ortala: true);
        SutunEkle(nameof(Kitap.Mevcut), "Rafta", 7, ortala: true);

        var gridKap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 16, 0) };
        gridKap.Controls.Add(grid);

        // --- Alt durum çubuğu ---
        lblDurum.Dock = DockStyle.Bottom;
        lblDurum.Height = 32;
        lblDurum.Padding = new Padding(16, 0, 0, 0);
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.ForeColor = Color.FromArgb(100, 116, 139);

        Controls.Add(gridKap);
        Controls.Add(lblDurum);
        Controls.Add(ustPanel);
    }

    private static void DuzenleDugme(Button b, string metin, Color zemin, Color yazi, bool dolu)
    {
        b.Text = metin;
        b.AutoSize = false;
        b.Size = new Size(dolu ? 140 : 100, 36);
        b.Margin = new Padding(8, 0, 0, 0);
        b.FlatStyle = FlatStyle.Flat;
        b.Cursor = Cursors.Hand;
        b.ForeColor = yazi;
        if (dolu)
        {
            b.BackColor = zemin;
            b.FlatAppearance.BorderSize = 0;
            b.Font = new Font("Segoe UI Semibold", 10F);
        }
        else
        {
            b.BackColor = Color.White;
            b.FlatAppearance.BorderColor = zemin == Color.Transparent ? Color.White : zemin;
        }
    }

    private void SutunEkle(string ozellik, string baslik, int agirlik, bool ortala = false)
    {
        var sutun = new DataGridViewTextBoxColumn
        {
            DataPropertyName = ozellik,
            HeaderText = baslik,
            Name = ozellik,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            FillWeight = agirlik
        };
        if (ortala)
        {
            sutun.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            sutun.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        grid.Columns.Add(sutun);
    }

    /// <summary>Rafta hiç kalmayan kitapların "Rafta" hücresini kırmızı gösterir.</summary>
    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (grid.Columns[e.ColumnIndex].Name == nameof(Kitap.Mevcut) && e.Value is int mevcut && mevcut == 0)
        {
            e.CellStyle!.ForeColor = Color.FromArgb(220, 38, 38);
            e.CellStyle.Font = new Font("Segoe UI Semibold", 10F);
        }
    }

    private void Listele()
    {
        try
        {
            var metin = txtArama.Text.Trim();
            var kitaplar = metin.Length == 0 ? repo.TumunuGetir() : repo.Ara(metin);
            grid.DataSource = kitaplar;

            var toplam = kitaplar.Sum(k => k.Adet);
            var rafta = kitaplar.Sum(k => k.Mevcut);
            lblDurum.Text = $"{kitaplar.Count} kitap  •  {toplam} kopya  •  {rafta} rafta  •  {toplam - rafta} ödünçte";
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private Kitap? SeciliKitap() => grid.CurrentRow?.DataBoundItem as Kitap;

    private void Ekle()
    {
        using var form = new KitapDuzenleForm();
        if (form.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            repo.Ekle(form.Kitap);
            Listele();
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private void Duzenle()
    {
        var secili = SeciliKitap();
        if (secili == null)
        {
            MessageBox.Show("Lütfen düzenlenecek kitabı seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new KitapDuzenleForm(secili);
        if (form.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            repo.Guncelle(form.Kitap);
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
        Listele();
    }

    private void Sil()
    {
        var secili = SeciliKitap();
        if (secili == null)
        {
            MessageBox.Show("Lütfen silinecek kitabı seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var onay = MessageBox.Show($"\"{secili.Baslik}\" silinsin mi?", "Silme onayı",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (onay != DialogResult.Yes) return;

        try
        {
            repo.Sil(secili.Id);
            Listele();
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private void Hata(Exception ex) =>
        MessageBox.Show(this, ex.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
