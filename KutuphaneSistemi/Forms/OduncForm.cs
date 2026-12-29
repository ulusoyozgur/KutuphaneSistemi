using System.Globalization;
using DevExpress.XtraEditors;
using ComboBox = System.Windows.Forms.ComboBox;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KutuphaneSistemi.Data;
using KutuphaneSistemi.Models;
using KutuphaneSistemi.Services;

namespace KutuphaneSistemi.Forms;

public class OduncForm : Form
{
    private static readonly CultureInfo Tr = new("tr-TR");

    private readonly OduncService servis = new();
    private readonly OduncRepository oduncRepo = new();
    private readonly KitapRepository kitapRepo = new();
    private readonly UyeRepository uyeRepo = new();

    private readonly ComboBox cmbUye = new();
    private readonly ComboBox cmbKitap = new();
    private readonly Button btnOduncVer = new();
    private readonly Label lblUyeBilgi = new();

    private readonly RadioButton rdoOdunctekiler = new();
    private readonly RadioButton rdoGecikenler = new();
    private readonly RadioButton rdoTumu = new();
    private readonly TextBox txtArama = new();
    private readonly Button btnIade = new();
    private readonly Button btnExcel = new();
    private readonly Button btnPdf = new();
    private readonly GridControl gc;
    private readonly GridView gv;
    private readonly Label lblDurum = new();

    public OduncForm()
    {
        (gc, gv) = GridStil.Olustur();
        ArayuzuKur();
        Load += (_, _) =>
        {
            SecimleriYukle();
            Listele();
        };
    }

    private void ArayuzuKur()
    {
        Text = "Ödünç Verme ve İade";
        ClientSize = new Size(1100, 680);
        MinimumSize = new Size(960, 520);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(248, 250, 252);

        var kart = new Panel { Dock = DockStyle.Top, Height = 118, BackColor = Color.White };

        var lblBaslik = new Label
        {
            Text = "Yeni ödünç",
            Font = new Font("Segoe UI Semibold", 11F),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = true,
            Location = new Point(16, 10)
        };

        var lblUye = KucukEtiket("Üye", new Point(16, 40));
        cmbUye.Location = new Point(16, 60);
        cmbUye.Width = 330;
        AramaliListe(cmbUye);
        cmbUye.SelectedIndexChanged += (_, _) => UyeBilgisiniGoster();
        cmbUye.TextChanged += (_, _) => { if (cmbUye.SelectedItem == null) UyeBilgisiniGoster(); };

        var lblKitap = KucukEtiket("Kitap (yalnızca rafta olanlar)", new Point(362, 40));
        cmbKitap.Location = new Point(362, 60);
        cmbKitap.Width = 400;
        AramaliListe(cmbKitap);
        cmbKitap.FormattingEnabled = true;
        cmbKitap.Format += (_, e) =>
        {
            if (e.ListItem is Kitap k) e.Value = $"{k.Baslik} — {k.Yazar}  (rafta {k.Mevcut})";
        };

        btnOduncVer.Text = "Ödünç Ver  →";
        btnOduncVer.Location = new Point(778, 57);
        btnOduncVer.Size = new Size(150, 36);
        btnOduncVer.FlatStyle = FlatStyle.Flat;
        btnOduncVer.FlatAppearance.BorderSize = 0;
        btnOduncVer.BackColor = Color.FromArgb(79, 70, 229);
        btnOduncVer.ForeColor = Color.White;
        btnOduncVer.Font = new Font("Segoe UI Semibold", 10F);
        btnOduncVer.Cursor = Cursors.Hand;
        btnOduncVer.Click += (_, _) => OduncVer();

        lblUyeBilgi.AutoSize = true;
        lblUyeBilgi.Location = new Point(16, 94);
        lblUyeBilgi.ForeColor = Color.FromArgb(100, 116, 139);
        lblUyeBilgi.Text = "Üye seçince ödünç durumu burada görünür.";

        kart.Controls.AddRange(new Control[] { lblBaslik, lblUye, cmbUye, lblKitap, cmbKitap, btnOduncVer, lblUyeBilgi });

        var cubuk = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(16, 12, 16, 8) };

        var sekmeler = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        Sekme(rdoOdunctekiler, "Ödünçtekiler");
        Sekme(rdoGecikenler, "Gecikenler");
        Sekme(rdoTumu, "Tüm geçmiş");
        sekmeler.Controls.AddRange(new Control[] { rdoOdunctekiler, rdoGecikenler, rdoTumu });
        rdoOdunctekiler.Checked = true;

        txtArama.PlaceholderText = "🔍  Kitap veya üye ara...";
        txtArama.Width = 240;
        txtArama.BorderStyle = BorderStyle.FixedSingle;
        txtArama.Margin = new Padding(0, 5, 8, 0);
        txtArama.TextChanged += (_, _) => Listele();

        btnIade.Text = "↩  İade Al";
        btnIade.Size = new Size(130, 36);
        btnIade.Margin = new Padding(8, 0, 0, 0);
        btnIade.FlatStyle = FlatStyle.Flat;
        btnIade.FlatAppearance.BorderSize = 0;
        btnIade.BackColor = Color.FromArgb(217, 119, 6);
        btnIade.ForeColor = Color.White;
        btnIade.Font = new Font("Segoe UI Semibold", 10F);
        btnIade.Cursor = Cursors.Hand;
        btnIade.Click += (_, _) => IadeAl();

        GridStil.ExcelDugmesi(btnExcel);
        btnExcel.Click += (_, _) => GridStil.ExceleAktar(this, gc, "odunc_kayitlari");

        GridStil.PdfDugmesi(btnPdf);
        btnPdf.Click += (_, _) => GridStil.PdfeAktar(this, gc, "odunc_raporu", RaporBasligi(), lblDurum.Text);

        var sag = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        sag.Controls.Add(txtArama);
        sag.Controls.Add(btnPdf);
        sag.Controls.Add(btnExcel);
        sag.Controls.Add(btnIade);

        cubuk.Controls.Add(sekmeler);
        cubuk.Controls.Add(sag);

        TabloyuHazirla();
        var gridKap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 16, 0) };
        gridKap.Controls.Add(gc);

        lblDurum.Dock = DockStyle.Bottom;
        lblDurum.Height = 32;
        lblDurum.Padding = new Padding(16, 0, 0, 0);
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.ForeColor = Color.FromArgb(100, 116, 139);

        Controls.Add(gridKap);
        Controls.Add(lblDurum);
        Controls.Add(cubuk);
        Controls.Add(kart);
    }

    private static Label KucukEtiket(string metin, Point konum) => new()
    {
        Text = metin,
        AutoSize = true,
        Location = konum,
        ForeColor = Color.FromArgb(71, 85, 105),
        Font = new Font("Segoe UI", 9F)
    };

    private static void AramaliListe(ComboBox c)
    {
        c.DropDownStyle = ComboBoxStyle.DropDown;
        c.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        c.AutoCompleteSource = AutoCompleteSource.ListItems;
        c.MaxDropDownItems = 12;
    }

    private void Sekme(RadioButton r, string metin)
    {
        r.Text = metin;
        r.Appearance = Appearance.Button;
        r.AutoSize = false;
        r.Size = new Size(140, 36);
        r.Margin = new Padding(0, 0, 4, 0);
        r.TextAlign = ContentAlignment.MiddleCenter;
        r.FlatStyle = FlatStyle.Flat;
        r.FlatAppearance.BorderSize = 0;
        r.FlatAppearance.CheckedBackColor = Color.FromArgb(224, 231, 255);
        r.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        r.BackColor = BackColor;
        r.ForeColor = Color.FromArgb(71, 85, 105);
        r.Cursor = Cursors.Hand;
        r.CheckedChanged += (_, _) =>
        {
            r.ForeColor = r.Checked ? Color.FromArgb(67, 56, 202) : Color.FromArgb(71, 85, 105);
            r.Font = new Font("Segoe UI", 10F, r.Checked ? FontStyle.Bold : FontStyle.Regular);
            if (r.Checked && IsHandleCreated) Listele();
        };
    }

    private string RaporBasligi() =>
        rdoGecikenler.Checked ? "Gecikmiş Ödünçler Raporu"
        : rdoTumu.Checked ? "Ödünç Geçmişi Raporu"
        : "Ödünçteki Kitaplar Raporu";

    private void TabloyuHazirla()
    {
        GridStil.Sutun(gv, nameof(OduncDetay.KitapBaslik), "Kitap", 220);
        GridStil.Sutun(gv, nameof(OduncDetay.UyeAdSoyad), "Üye", 150);
        GridStil.Sutun(gv, nameof(OduncDetay.UyeTipi), "Tip", 80);
        GridStil.TarihSutunu(GridStil.Sutun(gv, nameof(OduncDetay.AlisTarihi), "Alış", 90));
        GridStil.TarihSutunu(GridStil.Sutun(gv, nameof(OduncDetay.SonTeslimTarihi), "Son teslim", 90));
        GridStil.TarihSutunu(GridStil.Sutun(gv, nameof(OduncDetay.IadeTarihi), "İade", 90));
        GridStil.Sutun(gv, nameof(OduncDetay.DurumMetni), "Durum", 130);
        var ceza = GridStil.Sutun(gv, nameof(OduncDetay.Ceza), "Ceza", 80, ortala: true);

        gv.CustomColumnDisplayText += (_, e) =>
        {
            if (e.ListSourceRowIndex < 0) return;
            if (e.Column == ceza && e.Value is decimal tutar)
                e.DisplayText = tutar > 0 ? tutar.ToString("C", Tr) : "—";
            if (e.Column.FieldName == nameof(OduncDetay.IadeTarihi) && e.Value == null)
                e.DisplayText = "—";
        };

        gv.RowStyle += (_, e) =>
        {
            if (gv.GetRow(e.RowHandle) is not OduncDetay o) return;
            if (o.IadeEdildi)
            {
                e.Appearance.ForeColor = Color.FromArgb(148, 163, 184);
                e.HighPriority = true;
            }
            else if (o.Gecikti)
            {
                e.Appearance.BackColor = Color.FromArgb(254, 242, 242);
                e.HighPriority = true;
            }
        };

        gv.RowCellStyle += (_, e) =>
        {
            if (gv.GetRow(e.RowHandle) is not OduncDetay o) return;
            if (e.Column.FieldName == nameof(OduncDetay.DurumMetni))
            {
                e.Appearance.ForeColor = o.IadeEdildi
                    ? (o.Gecikti ? Color.FromArgb(234, 88, 12) : Color.FromArgb(148, 163, 184))
                    : (o.Gecikti ? Color.FromArgb(220, 38, 38) : Color.FromArgb(22, 163, 74));
                if (o.Gecikti && !o.IadeEdildi) e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
            if (e.Column == ceza && o.Gecikti && !o.IadeEdildi)
                e.Appearance.ForeColor = Color.FromArgb(220, 38, 38);
        };

        gv.DoubleClick += (_, _) => { if (GridStil.SatiraCiftTiklandi(gc, gv)) IadeAl(); };
    }

    private void SecimleriYukle()
    {
        try
        {
            var seciliUyeId = (cmbUye.SelectedItem as Kisi)?.Id;
            cmbUye.BeginUpdate();
            cmbUye.Items.Clear();
            foreach (var u in uyeRepo.TumunuGetir()) cmbUye.Items.Add(u);
            cmbUye.EndUpdate();
            if (seciliUyeId != null)
                cmbUye.SelectedItem = cmbUye.Items.Cast<Kisi>().FirstOrDefault(u => u.Id == seciliUyeId);

            cmbKitap.BeginUpdate();
            cmbKitap.Items.Clear();
            foreach (var k in kitapRepo.TumunuGetir().Where(k => k.OduncVerilebilir)) cmbKitap.Items.Add(k);
            cmbKitap.EndUpdate();
            cmbKitap.SelectedIndex = -1;
            cmbKitap.Text = "";

            UyeBilgisiniGoster();
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private void UyeBilgisiniGoster()
    {
        if (cmbUye.SelectedItem is not Kisi uye)
        {
            lblUyeBilgi.ForeColor = Color.FromArgb(100, 116, 139);
            lblUyeBilgi.Text = "Üye seçince ödünç durumu burada görünür.";
            return;
        }

        var d = servis.DurumGetir(uye);
        var metin = $"{uye.UyeTipi}  •  elinde {d.ElindekiKitap}/{uye.MaksOduncSayisi} kitap  •  iade süresi {uye.OduncGunSuresi} gün";

        if (d.GecikenKitap > 0)
        {
            lblUyeBilgi.ForeColor = Color.FromArgb(220, 38, 38);
            metin += $"  •  ⚠ {d.GecikenKitap} gecikmiş kitabı var, önce iade etmeli";
        }
        else if (d.SinirDoldu)
        {
            lblUyeBilgi.ForeColor = Color.FromArgb(234, 88, 12);
            metin += "  •  ⚠ ödünç sınırı dolu";
        }
        else
        {
            lblUyeBilgi.ForeColor = Color.FromArgb(22, 163, 74);
            metin += "  •  ✓ ödünç alabilir";
        }
        lblUyeBilgi.Text = metin;
    }

    private OduncRepository.Filtre SeciliFiltre() =>
        rdoGecikenler.Checked ? OduncRepository.Filtre.Gecikenler
        : rdoTumu.Checked ? OduncRepository.Filtre.Tumu
        : OduncRepository.Filtre.Odunctekiler;

    private void Listele()
    {
        try
        {
            var kayitlar = oduncRepo.Listele(SeciliFiltre(), txtArama.Text);
            gc.DataSource = kayitlar;

            var aktifler = oduncRepo.Listele(OduncRepository.Filtre.Odunctekiler);
            var gecikenler = aktifler.Where(o => o.Gecikti).ToList();
            lblDurum.Text = $"Listede {kayitlar.Count} kayıt  •  ödünçte {aktifler.Count} kitap  •  " +
                            $"{gecikenler.Count} gecikmiş  •  biriken ceza {gecikenler.Sum(o => o.Ceza).ToString("C", Tr)}";
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private void OduncVer()
    {
        if (cmbUye.SelectedItem is not Kisi uye)
        {
            Bilgi("Lütfen listeden bir üye seçin.");
            cmbUye.Focus();
            return;
        }
        if (cmbKitap.SelectedItem is not Kitap kitap)
        {
            Bilgi("Lütfen listeden rafta olan bir kitap seçin.");
            cmbKitap.Focus();
            return;
        }

        try
        {
            var odunc = servis.OduncVer(kitap.Id, uye.Id);
            XtraMessageBox.Show(this,
                $"\"{kitap.Baslik}\" → {uye.AdSoyad}\n\nSon teslim tarihi: {odunc.SonTeslimTarihi.ToString("dd MMMM yyyy, dddd", Tr)}",
                "Ödünç verildi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            SecimleriYukle();
            rdoOdunctekiler.Checked = true;
            Listele();
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private void IadeAl()
    {
        if (gv.GetFocusedRow() is not OduncDetay secili)
        {
            Bilgi("Lütfen listeden iade edilecek kaydı seçin.");
            return;
        }
        if (secili.IadeEdildi)
        {
            Bilgi("Bu kitap zaten iade edilmiş.");
            return;
        }

        var mesaj = $"\"{secili.KitapBaslik}\" kitabı {secili.UyeAdSoyad} kişisinden iade alınsın mı?";
        if (secili.Gecikti)
            mesaj += $"\n\n⚠ {secili.GecikmeGunu} gün gecikme var. Ceza: {secili.Ceza.ToString("C", Tr)} " +
                     $"(günlük {Odunc.GunlukCeza.ToString("C", Tr)})";

        var onay = XtraMessageBox.Show(this, mesaj, "İade onayı", MessageBoxButtons.YesNo,
            secili.Gecikti ? MessageBoxIcon.Warning : MessageBoxIcon.Question);
        if (onay != DialogResult.Yes) return;

        try
        {
            servis.IadeAl(secili.Id);
            SecimleriYukle();
            Listele();
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private void Bilgi(string mesaj) =>
        XtraMessageBox.Show(this, mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void Hata(Exception ex) =>
        XtraMessageBox.Show(this, ex.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
