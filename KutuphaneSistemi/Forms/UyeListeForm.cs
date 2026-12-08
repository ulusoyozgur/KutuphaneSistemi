using KutuphaneSistemi.Data;
using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Forms;

/// <summary>Üyeleri listeler; tipe göre süzme, arama, ekleme, düzenleme ve silme sunar.</summary>
public class UyeListeForm : Form
{
    private readonly UyeRepository repo = new();

    private readonly TextBox txtArama = new();
    private readonly ComboBox cmbTip = new();
    private readonly DataGridView grid = new();
    private readonly Button btnEkle = new();
    private readonly Button btnDuzenle = new();
    private readonly Button btnSil = new();
    private readonly Label lblDurum = new();

    private const string TipTumu = "Tüm üyeler";
    private const string TipOgrenci = "Öğrenciler";
    private const string TipPersonel = "Personel";

    public UyeListeForm()
    {
        ArayuzuKur();
        Load += (_, _) => Listele();
    }

    private void ArayuzuKur()
    {
        Text = "Üyeler";
        ClientSize = new Size(1000, 600);
        MinimumSize = new Size(820, 450);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(248, 250, 252);

        // --- Üst çubuk ---
        var ustPanel = new Panel { Dock = DockStyle.Top, Height = 64, Padding = new Padding(16, 14, 16, 10) };

        txtArama.PlaceholderText = "🔍  Ad, soyad, numara veya e-posta...";
        txtArama.Width = 320;
        txtArama.Font = new Font("Segoe UI", 11F);
        txtArama.BorderStyle = BorderStyle.FixedSingle;
        txtArama.Location = new Point(16, 16);
        txtArama.TextChanged += (_, _) => Listele();

        // Tip süzgeci: açılır liste, arama kutusundan farklı olarak gri zeminli
        cmbTip.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTip.FlatStyle = FlatStyle.Flat;
        cmbTip.BackColor = Color.FromArgb(241, 245, 249);
        cmbTip.Width = 150;
        cmbTip.Location = new Point(348, 17);
        cmbTip.Items.AddRange(new object[] { TipTumu, TipOgrenci, TipPersonel });
        cmbTip.SelectedIndex = 0;
        cmbTip.SelectedIndexChanged += (_, _) => Listele();

        DugmeHazirla(btnEkle, "+ Yeni Üye", 140);
        btnEkle.BackColor = Color.FromArgb(22, 163, 74);
        btnEkle.ForeColor = Color.White;
        btnEkle.FlatAppearance.BorderSize = 0;
        btnEkle.Font = new Font("Segoe UI Semibold", 10F);
        btnEkle.Click += (_, _) => Ekle();

        DugmeHazirla(btnDuzenle, "Düzenle", 100);
        btnDuzenle.BackColor = Color.White;
        btnDuzenle.ForeColor = Color.FromArgb(37, 99, 235);
        btnDuzenle.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
        btnDuzenle.Click += (_, _) => Duzenle();

        DugmeHazirla(btnSil, "Sil", 80);
        btnSil.BackColor = Color.FromArgb(248, 250, 252);
        btnSil.ForeColor = Color.FromArgb(220, 38, 38);
        btnSil.FlatAppearance.BorderSize = 0;
        btnSil.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
        btnSil.Click += (_, _) => Sil();

        // Düğmeler sağa yaslı; pencere boyutu değişince birlikte kayarlar
        var dugmeler = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true
        };
        dugmeler.Controls.Add(btnEkle);
        dugmeler.Controls.Add(btnDuzenle);
        dugmeler.Controls.Add(btnSil);

        ustPanel.Controls.Add(txtArama);
        ustPanel.Controls.Add(cmbTip);
        ustPanel.Controls.Add(dugmeler);

        // --- Tablo ---
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 65, 85);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 252);
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Duzenle(); };
        grid.CellFormatting += Grid_CellFormatting;

        SutunEkle("AdSoyad", "Ad Soyad", 22);
        SutunEkle("Tip", "Tip", 10);
        SutunEkle("No", "Numara", 12);
        SutunEkle("Birim", "Bölüm / Birim", 18);
        SutunEkle("Telefon", "Telefon", 14);
        SutunEkle("Eposta", "E-posta", 20);
        SutunEkle("Odunc", "Ödünçte", 9, ortala: true);

        var gridKap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 16, 0) };
        gridKap.Controls.Add(grid);

        lblDurum.Dock = DockStyle.Bottom;
        lblDurum.Height = 32;
        lblDurum.Padding = new Padding(16, 0, 0, 0);
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.ForeColor = Color.FromArgb(100, 116, 139);

        Controls.Add(gridKap);
        Controls.Add(lblDurum);
        Controls.Add(ustPanel);
    }

    private static void DugmeHazirla(Button b, string metin, int genislik)
    {
        b.Text = metin;
        b.Size = new Size(genislik, 36);
        b.Margin = new Padding(8, 0, 0, 0);
        b.FlatStyle = FlatStyle.Flat;
        b.Cursor = Cursors.Hand;
    }

    private void SutunEkle(string ad, string baslik, int agirlik, bool ortala = false)
    {
        var sutun = new DataGridViewTextBoxColumn
        {
            Name = ad,
            HeaderText = baslik,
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

    /// <summary>Ödünç sınırına ulaşmış üyenin "Ödünçte" hücresini turuncu gösterir.</summary>
    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Odunc") return;
        if (grid.Rows[e.RowIndex].Tag is Kisi uye && e.Value is int sayi && sayi >= uye.MaksOduncSayisi)
        {
            e.CellStyle!.ForeColor = Color.FromArgb(234, 88, 12);
            e.CellStyle.Font = new Font("Segoe UI Semibold", 10F);
        }
    }

    private void Listele()
    {
        try
        {
            var metin = txtArama.Text.Trim();
            IEnumerable<Kisi> uyeler = metin.Length == 0 ? repo.TumunuGetir() : repo.Ara(metin);

            uyeler = (cmbTip.SelectedItem as string) switch
            {
                TipOgrenci => uyeler.OfType<Ogrenci>(),
                TipPersonel => uyeler.OfType<Personel>(),
                _ => uyeler
            };

            var oduncler = repo.AktifOduncSayilari();
            var liste = uyeler.ToList();

            grid.Rows.Clear();
            foreach (var uye in liste)
            {
                var (no, birim) = uye switch
                {
                    Ogrenci o => (o.OgrenciNo, o.Bolum),
                    Personel p => (p.SicilNo, p.Birim),
                    _ => ("", "")
                };
                var satir = grid.Rows.Add(uye.AdSoyad, uye.UyeTipi, no, birim, uye.Telefon, uye.Eposta,
                    oduncler.GetValueOrDefault(uye.Id));
                grid.Rows[satir].Tag = uye;
            }

            var ogrenci = liste.Count(u => u is Ogrenci);
            lblDurum.Text = $"{liste.Count} üye  •  {ogrenci} öğrenci  •  {liste.Count - ogrenci} personel";
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private Kisi? SeciliUye() => grid.CurrentRow?.Tag as Kisi;

    private void Ekle()
    {
        using var form = new UyeDuzenleForm();
        if (form.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            repo.Ekle(form.Uye);
            Listele();
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private void Duzenle()
    {
        var secili = SeciliUye();
        if (secili == null)
        {
            MessageBox.Show("Lütfen düzenlenecek üyeyi seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new UyeDuzenleForm(secili);
        if (form.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            repo.Guncelle(form.Uye);
            Listele();
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private void Sil()
    {
        var secili = SeciliUye();
        if (secili == null)
        {
            MessageBox.Show("Lütfen silinecek üyeyi seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var onay = MessageBox.Show($"\"{secili.AdSoyad}\" silinsin mi?", "Silme onayı",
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
