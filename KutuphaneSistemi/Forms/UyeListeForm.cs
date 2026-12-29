using DevExpress.XtraEditors;
using ComboBox = System.Windows.Forms.ComboBox;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KutuphaneSistemi.Data;
using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Forms;

public class UyeListeForm : Form
{
    public class UyeSatiri
    {
        public Kisi Uye { get; init; } = null!;
        public string AdSoyad => Uye.AdSoyad;
        public string Tip => Uye.UyeTipi;
        public string No => Uye switch { Ogrenci o => o.OgrenciNo, Personel p => p.SicilNo, _ => "" };
        public string Birim => Uye switch { Ogrenci o => o.Bolum, Personel p => p.Birim, _ => "" };
        public string Telefon => Uye.Telefon;
        public string Eposta => Uye.Eposta;
        public DateTime KayitTarihi => Uye.KayitTarihi;
        public int Odunc { get; init; }
        public bool SinirDoldu => Odunc >= Uye.MaksOduncSayisi;
    }

    private readonly UyeRepository repo = new();

    private readonly TextBox txtArama = new();
    private readonly ComboBox cmbTip = new();
    private readonly GridControl gc;
    private readonly GridView gv;
    private readonly Button btnEkle = new();
    private readonly Button btnDuzenle = new();
    private readonly Button btnSil = new();
    private readonly Button btnExcel = new();
    private readonly Button btnPdf = new();
    private readonly Label lblDurum = new();

    private const string TipTumu = "Tüm üyeler";
    private const string TipOgrenci = "Öğrenciler";
    private const string TipPersonel = "Personel";

    public UyeListeForm()
    {
        (gc, gv) = GridStil.Olustur();
        ArayuzuKur();
        Load += (_, _) => Listele();
    }

    private void ArayuzuKur()
    {
        Text = "Üyeler";
        ClientSize = new Size(1000, 600);
        MinimumSize = new Size(820, 450);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(248, 250, 252);

        var ustPanel = new Panel { Dock = DockStyle.Top, Height = 64, Padding = new Padding(16, 14, 16, 10) };

        txtArama.PlaceholderText = "🔍  Ad, soyad, numara veya e-posta...";
        txtArama.Width = 320;
        txtArama.Font = new Font("Segoe UI", 11F);
        txtArama.BorderStyle = BorderStyle.FixedSingle;
        txtArama.Location = new Point(16, 16);
        txtArama.TextChanged += (_, _) => Listele();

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
        btnSil.BackColor = Color.FromArgb(254, 242, 242);
        btnSil.ForeColor = Color.FromArgb(220, 38, 38);
        btnSil.FlatAppearance.BorderSize = 0;
        btnSil.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
        btnSil.Click += (_, _) => Sil();

        GridStil.ExcelDugmesi(btnExcel);
        btnExcel.Click += (_, _) => GridStil.ExceleAktar(this, gc, "uyeler");

        GridStil.PdfDugmesi(btnPdf);
        btnPdf.Click += (_, _) => GridStil.PdfeAktar(this, gc, "uyeler", "Üye Listesi", lblDurum.Text);

        var dugmeler = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true
        };
        dugmeler.Controls.AddRange(new Control[] { btnEkle, btnDuzenle, btnSil, btnExcel, btnPdf });

        ustPanel.Controls.Add(txtArama);
        ustPanel.Controls.Add(cmbTip);
        ustPanel.Controls.Add(dugmeler);

        GridStil.Sutun(gv, nameof(UyeSatiri.AdSoyad), "Ad Soyad", 180);
        GridStil.Sutun(gv, nameof(UyeSatiri.Tip), "Tip", 80);
        GridStil.Sutun(gv, nameof(UyeSatiri.No), "Numara", 100);
        GridStil.Sutun(gv, nameof(UyeSatiri.Birim), "Bölüm / Birim", 160);
        GridStil.Sutun(gv, nameof(UyeSatiri.Telefon), "Telefon", 130);
        GridStil.Sutun(gv, nameof(UyeSatiri.Eposta), "E-posta", 190);
        GridStil.TarihSutunu(GridStil.Sutun(gv, nameof(UyeSatiri.KayitTarihi), "Kayıt", 90));
        GridStil.Sutun(gv, nameof(UyeSatiri.Odunc), "Ödünçte", 80, ortala: true);

        gv.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName != nameof(UyeSatiri.Odunc)) return;
            if (gv.GetRow(e.RowHandle) is UyeSatiri s && s.SinirDoldu)
            {
                e.Appearance.ForeColor = Color.FromArgb(234, 88, 12);
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
        };
        gv.DoubleClick += (_, _) => { if (GridStil.SatiraCiftTiklandi(gc, gv)) Duzenle(); };
        gv.ColumnFilterChanged += (_, _) => DurumuYaz();

        var gridKap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 16, 0) };
        gridKap.Controls.Add(gc);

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
            gc.DataSource = uyeler
                .Select(u => new UyeSatiri { Uye = u, Odunc = oduncler.GetValueOrDefault(u.Id) })
                .ToList();
            DurumuYaz();
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private void DurumuYaz()
    {
        var gorunen = Enumerable.Range(0, gv.DataRowCount)
            .Select(i => gv.GetRow(i)).OfType<UyeSatiri>().ToList();
        var ogrenci = gorunen.Count(s => s.Uye is Ogrenci);
        lblDurum.Text = $"{gorunen.Count} üye  •  {ogrenci} öğrenci  •  {gorunen.Count - ogrenci} personel";
    }

    private Kisi? SeciliUye() => (gv.GetFocusedRow() as UyeSatiri)?.Uye;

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
            XtraMessageBox.Show(this, "Lütfen düzenlenecek üyeyi seçin.", "Bilgi",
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
            XtraMessageBox.Show(this, "Lütfen silinecek üyeyi seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var onay = XtraMessageBox.Show(this, $"\"{secili.AdSoyad}\" silinsin mi?", "Silme onayı",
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
        XtraMessageBox.Show(this, ex.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
