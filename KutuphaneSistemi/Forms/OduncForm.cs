using System.Globalization;
using KutuphaneSistemi.Data;
using KutuphaneSistemi.Models;
using KutuphaneSistemi.Services;

namespace KutuphaneSistemi.Forms;

/// <summary>
/// Ödünç verme ve iade ekranı. Üstte yeni ödünç verme alanı, altta süzülebilir ödünç listesi bulunur.
/// </summary>
public class OduncForm : Form
{
    private static readonly CultureInfo Tr = new("tr-TR");

    private readonly OduncService servis = new();
    private readonly OduncRepository oduncRepo = new();
    private readonly KitapRepository kitapRepo = new();
    private readonly UyeRepository uyeRepo = new();

    // Ödünç verme alanı
    private readonly ComboBox cmbUye = new();
    private readonly ComboBox cmbKitap = new();
    private readonly Button btnOduncVer = new();
    private readonly Label lblUyeBilgi = new();

    // Liste alanı
    private readonly RadioButton rdoOdunctekiler = new();
    private readonly RadioButton rdoGecikenler = new();
    private readonly RadioButton rdoTumu = new();
    private readonly TextBox txtArama = new();
    private readonly Button btnIade = new();
    private readonly DataGridView grid = new();
    private readonly Label lblDurum = new();

    public OduncForm()
    {
        ArayuzuKur();
        Load += (_, _) =>
        {
            SecimleriYukle();
            Listele();
        };
    }

    // ---------------------------------------------------------------- Arayüz

    private void ArayuzuKur()
    {
        Text = "Ödünç Verme ve İade";
        ClientSize = new Size(1100, 680);
        MinimumSize = new Size(960, 520);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(248, 250, 252);

        // --- Üst kart: yeni ödünç ---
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

        // Ödünç Ver: çivit mavisi dolu düğme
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

        // --- Süzgeç çubuğu: sekmeler solda, arama ve iade sağda ---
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

        // İade Al: kehribar renkli dolu düğme
        btnIade.Text = "↩  İade Al";
        btnIade.Size = new Size(130, 36);
        btnIade.FlatStyle = FlatStyle.Flat;
        btnIade.FlatAppearance.BorderSize = 0;
        btnIade.BackColor = Color.FromArgb(217, 119, 6);
        btnIade.ForeColor = Color.White;
        btnIade.Font = new Font("Segoe UI Semibold", 10F);
        btnIade.Cursor = Cursors.Hand;
        btnIade.Click += (_, _) => IadeAl();

        var sag = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        sag.Controls.Add(txtArama);
        sag.Controls.Add(btnIade);

        cubuk.Controls.Add(sekmeler);
        cubuk.Controls.Add(sag);

        // --- Tablo ---
        TabloyuHazirla();
        var gridKap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 16, 0) };
        gridKap.Controls.Add(grid);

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

    /// <summary>Yazdıkça süzülen açılır liste.</summary>
    private static void AramaliListe(ComboBox c)
    {
        c.DropDownStyle = ComboBoxStyle.DropDown;
        c.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        c.AutoCompleteSource = AutoCompleteSource.ListItems;
        c.MaxDropDownItems = 12;
    }

    /// <summary>Alt çizgili sekme görünümlü seçim düğmesi.</summary>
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
            // Form ekranda oluşmadan (tablo sütunları eklenmeden) listeleme yapılmaz; ilk liste Load içinde gelir
            if (r.Checked && IsHandleCreated) Listele();
        };
    }

    private void TabloyuHazirla()
    {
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
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) IadeAl(); };

        Sutun("Kitap", "Kitap", 24);
        Sutun("Uye", "Üye", 16);
        Sutun("Tip", "Tip", 8);
        Sutun("Alis", "Alış", 9, ortala: true);
        Sutun("SonTeslim", "Son teslim", 9, ortala: true);
        Sutun("Iade", "İade", 9, ortala: true);
        Sutun("Durum", "Durum", 13);
        Sutun("Ceza", "Ceza", 8, ortala: true);
    }

    private void Sutun(string ad, string baslik, int agirlik, bool ortala = false)
    {
        var s = new DataGridViewTextBoxColumn
        {
            Name = ad,
            HeaderText = baslik,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            FillWeight = agirlik
        };
        if (ortala)
        {
            s.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            s.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        grid.Columns.Add(s);
    }

    // ---------------------------------------------------------------- Veriler

    /// <summary>Üye ve kitap listelerini yeniler; önceki seçimi korumaya çalışır.</summary>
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

            grid.Rows.Clear();
            foreach (var o in kayitlar)
            {
                var i = grid.Rows.Add(
                    o.KitapBaslik,
                    o.UyeAdSoyad,
                    o.UyeTipi,
                    o.AlisTarihi.ToString("dd.MM.yyyy", Tr),
                    o.SonTeslimTarihi.ToString("dd.MM.yyyy", Tr),
                    o.IadeTarihi?.ToString("dd.MM.yyyy", Tr) ?? "—",
                    o.DurumMetni,
                    o.Ceza > 0 ? o.Ceza.ToString("C", Tr) : "—");

                var satir = grid.Rows[i];
                satir.Tag = o;
                SatiriBoya(satir, o);
            }

            // Durum çubuğu her zaman tüm aktif kayıtlara göre hesaplanır (süzgeçten bağımsız)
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

    private static void SatiriBoya(DataGridViewRow satir, OduncDetay o)
    {
        var durum = satir.Cells["Durum"].Style;
        if (o.IadeEdildi)
        {
            satir.DefaultCellStyle.ForeColor = Color.FromArgb(148, 163, 184);
            if (o.Gecikti) durum.ForeColor = Color.FromArgb(234, 88, 12);
        }
        else if (o.Gecikti)
        {
            satir.DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
            durum.ForeColor = Color.FromArgb(220, 38, 38);
            durum.Font = new Font("Segoe UI Semibold", 10F);
            satir.Cells["Ceza"].Style.ForeColor = Color.FromArgb(220, 38, 38);
        }
        else
        {
            durum.ForeColor = Color.FromArgb(22, 163, 74);
        }
    }

    // ---------------------------------------------------------------- İşlemler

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
            MessageBox.Show(this,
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
        if (grid.CurrentRow?.Tag is not OduncDetay secili)
        {
            Bilgi("Lütfen listeden iade edilecek kaydı seçin.");
            return;
        }
        if (secili.IadeEdildi)
        {
            Bilgi("Bu kitap zaten iade edilmiş.");
            return;
        }

        // Ceza, bugün iade edilirse oluşacak tutara göre önceden gösterilir
        var mesaj = $"\"{secili.KitapBaslik}\" kitabı {secili.UyeAdSoyad} kişisinden iade alınsın mı?";
        if (secili.Gecikti)
            mesaj += $"\n\n⚠ {secili.GecikmeGunu} gün gecikme var. Ceza: {secili.Ceza.ToString("C", Tr)} " +
                     $"(günlük {Odunc.GunlukCeza.ToString("C", Tr)})";

        var onay = MessageBox.Show(this, mesaj, "İade onayı", MessageBoxButtons.YesNo,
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
        MessageBox.Show(this, mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void Hata(Exception ex) =>
        MessageBox.Show(this, ex.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
