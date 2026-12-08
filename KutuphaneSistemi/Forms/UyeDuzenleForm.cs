using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Forms;

/// <summary>
/// Üye ekleme ve düzenleme penceresi. Üye tipi (öğrenci/personel) yalnızca yeni kayıtta seçilir;
/// seçilen tipe göre "Öğrenci No / Bölüm" ya da "Sicil No / Birim" alanları gösterilir.
/// </summary>
public class UyeDuzenleForm : Form
{
    private readonly RadioButton rdoOgrenci = new();
    private readonly RadioButton rdoPersonel = new();
    private readonly TextBox txtAd = new();
    private readonly TextBox txtSoyad = new();
    private readonly TextBox txtNo = new();
    private readonly TextBox txtBirim = new();
    private readonly MaskedTextBox txtTelefon = new();
    private readonly TextBox txtEposta = new();
    private readonly Label lblNo = new();
    private readonly Label lblBirim = new();
    private readonly Label lblKural = new();
    private readonly Button btnKaydet = new();
    private readonly Button btnIptal = new();

    private readonly Kisi? mevcut;

    /// <summary>Kaydet'e basıldıktan sonra formdaki bilgilerle dolu üye.</summary>
    public Kisi Uye { get; private set; } = null!;

    public UyeDuzenleForm(Kisi? uye = null)
    {
        mevcut = uye;
        ArayuzuKur(uye == null ? "Yeni Üye" : "Üyeyi Düzenle");
        AlanlariDoldur();
    }

    private void ArayuzuKur(string baslik)
    {
        Text = baslik;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(560, 480);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.White;

        // Üye tipi seçimi: düğme görünümlü, birbirini dışlayan iki sekme
        var tipPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 64,
            Padding = new Padding(20, 18, 20, 0)
        };
        SekmeDugmesi(rdoOgrenci, "🎓  Öğrenci");
        SekmeDugmesi(rdoPersonel, "💼  Personel");
        rdoOgrenci.CheckedChanged += (_, _) => TipeGoreGuncelle();
        tipPanel.Controls.Add(rdoOgrenci);
        tipPanel.Controls.Add(rdoPersonel);

        var tablo = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            Padding = new Padding(20, 12, 20, 0),
            AutoSize = true
        };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        txtTelefon.Mask = "(000) 000 00 00";
        txtTelefon.PromptChar = '_';

        SatirEkle(tablo, new Label { Text = "Ad *" }, txtAd);
        SatirEkle(tablo, new Label { Text = "Soyad *" }, txtSoyad);
        SatirEkle(tablo, lblNo, txtNo);
        SatirEkle(tablo, lblBirim, txtBirim);
        SatirEkle(tablo, new Label { Text = "Telefon" }, txtTelefon);
        SatirEkle(tablo, new Label { Text = "E-posta" }, txtEposta);

        // Ödünç kuralı bilgi kutusu: sarı zeminli, sadece bilgi verir
        lblKural.Dock = DockStyle.Top;
        lblKural.Height = 44;
        lblKural.Margin = new Padding(20);
        lblKural.Padding = new Padding(12, 0, 12, 0);
        lblKural.TextAlign = ContentAlignment.MiddleLeft;
        lblKural.BackColor = Color.FromArgb(254, 249, 195);
        lblKural.ForeColor = Color.FromArgb(113, 63, 18);
        var kuralKap = new Panel { Dock = DockStyle.Top, Height = 64, Padding = new Padding(20, 10, 20, 10) };
        kuralKap.Controls.Add(lblKural);

        btnKaydet.Text = "Kaydet";
        btnKaydet.Size = new Size(120, 38);
        btnKaydet.FlatStyle = FlatStyle.Flat;
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.BackColor = Color.FromArgb(37, 99, 235);
        btnKaydet.ForeColor = Color.White;
        btnKaydet.Font = new Font("Segoe UI Semibold", 10F);
        btnKaydet.Cursor = Cursors.Hand;
        btnKaydet.Click += BtnKaydet_Click;

        btnIptal.Text = "İptal";
        btnIptal.Size = new Size(100, 38);
        btnIptal.FlatStyle = FlatStyle.Flat;
        btnIptal.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnIptal.BackColor = Color.White;
        btnIptal.ForeColor = Color.FromArgb(71, 85, 105);
        btnIptal.Cursor = Cursors.Hand;
        btnIptal.DialogResult = DialogResult.Cancel;

        var altPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 64,
            Padding = new Padding(20, 12, 20, 12)
        };
        altPanel.Controls.Add(btnKaydet);
        altPanel.Controls.Add(btnIptal);

        // Dock=Top olanlar ters sırayla eklenir: son eklenen en üstte durur
        Controls.Add(kuralKap);
        Controls.Add(tablo);
        Controls.Add(tipPanel);
        Controls.Add(altPanel);

        AcceptButton = btnKaydet;
        CancelButton = btnIptal;
    }

    private static void SekmeDugmesi(RadioButton r, string metin)
    {
        r.Text = metin;
        r.Appearance = Appearance.Button;
        r.TextAlign = ContentAlignment.MiddleCenter;
        r.Size = new Size(140, 36);
        r.Margin = new Padding(0, 0, 8, 0);
        r.FlatStyle = FlatStyle.Flat;
        r.Cursor = Cursors.Hand;
        r.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        r.FlatAppearance.CheckedBackColor = Color.FromArgb(15, 23, 42);
        r.CheckedChanged += (_, _) => r.ForeColor = r.Checked ? Color.White : Color.FromArgb(51, 65, 85);
    }

    private static void SatirEkle(TableLayoutPanel tablo, Label lbl, Control kontrol)
    {
        lbl.AutoSize = true;
        lbl.Anchor = AnchorStyles.Left;
        lbl.ForeColor = Color.FromArgb(51, 65, 85);
        lbl.Margin = new Padding(0, 8, 0, 8);
        kontrol.Dock = DockStyle.Fill;
        kontrol.Margin = new Padding(0, 4, 0, 4);
        tablo.Controls.Add(lbl);
        tablo.Controls.Add(kontrol);
    }

    private void AlanlariDoldur()
    {
        if (mevcut == null)
        {
            rdoOgrenci.Checked = true;
            TipeGoreGuncelle();
            return;
        }

        // Düzenlemede tip değiştirilemez (geçmiş ödünç kuralları bozulmasın)
        rdoOgrenci.Checked = mevcut is Ogrenci;
        rdoPersonel.Checked = mevcut is Personel;
        rdoOgrenci.Enabled = rdoPersonel.Enabled = false;

        txtAd.Text = mevcut.Ad;
        txtSoyad.Text = mevcut.Soyad;
        txtTelefon.Text = mevcut.Telefon;
        txtEposta.Text = mevcut.Eposta;
        switch (mevcut)
        {
            case Ogrenci o:
                txtNo.Text = o.OgrenciNo;
                txtBirim.Text = o.Bolum;
                break;
            case Personel p:
                txtNo.Text = p.SicilNo;
                txtBirim.Text = p.Birim;
                break;
        }
        TipeGoreGuncelle();
    }

    /// <summary>Seçilen tipe göre etiketleri ve ödünç kuralı bilgisini günceller.</summary>
    private void TipeGoreGuncelle()
    {
        var ogrenciMi = rdoOgrenci.Checked;
        lblNo.Text = ogrenciMi ? "Öğrenci No *" : "Sicil No *";
        lblBirim.Text = ogrenciMi ? "Bölüm" : "Birim";

        // Kuralları sınıfların kendisinden okur (polimorfizm): metin elle yazılmaz
        Kisi ornek = ogrenciMi ? new Ogrenci() : new Personel();
        lblKural.Text = $"ℹ  {ornek.UyeTipi}: aynı anda en fazla {ornek.MaksOduncSayisi} kitap, " +
                        $"her kitap için {ornek.OduncGunSuresi} gün süre.";
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtAd.Text)) { Uyar("Ad boş olamaz.", txtAd); return; }
        if (string.IsNullOrWhiteSpace(txtSoyad.Text)) { Uyar("Soyad boş olamaz.", txtSoyad); return; }
        if (string.IsNullOrWhiteSpace(txtNo.Text)) { Uyar($"{lblNo.Text.TrimEnd(' ', '*')} boş olamaz.", txtNo); return; }

        var eposta = txtEposta.Text.Trim();
        if (eposta.Length > 0 && (!eposta.Contains('@') || !eposta.Contains('.')))
        {
            Uyar("E-posta adresi geçersiz görünüyor.", txtEposta);
            return;
        }

        txtTelefon.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
        var telefonRakam = txtTelefon.Text;
        if (telefonRakam.Length is > 0 and < 10)
        {
            Uyar("Telefon numarası 10 haneli olmalı.", txtTelefon);
            return;
        }
        txtTelefon.TextMaskFormat = MaskFormat.IncludeLiterals;
        var telefon = telefonRakam.Length == 0 ? "" : txtTelefon.Text;

        Kisi uye = rdoOgrenci.Checked
            ? new Ogrenci { OgrenciNo = txtNo.Text.Trim(), Bolum = txtBirim.Text.Trim() }
            : new Personel { SicilNo = txtNo.Text.Trim(), Birim = txtBirim.Text.Trim() };

        uye.Id = mevcut?.Id ?? 0;
        uye.KayitTarihi = mevcut?.KayitTarihi ?? DateTime.Today;
        uye.Ad = txtAd.Text.Trim();
        uye.Soyad = txtSoyad.Text.Trim();
        uye.Telefon = telefon;
        uye.Eposta = eposta;

        Uye = uye;
        DialogResult = DialogResult.OK;
    }

    private static void Uyar(string mesaj, Control odak)
    {
        MessageBox.Show(mesaj, "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        odak.Focus();
    }
}
