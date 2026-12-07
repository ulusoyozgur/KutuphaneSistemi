using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Forms;

/// <summary>
/// Kitap ekleme ve düzenleme için ortak diyalog penceresi.
/// Yeni kitap için boş, düzenleme için mevcut kitapla açılır.
/// </summary>
public class KitapDuzenleForm : Form
{
    private readonly TextBox txtBaslik = new();
    private readonly TextBox txtYazar = new();
    private readonly ComboBox cmbTur = new();
    private readonly TextBox txtIsbn = new();
    private readonly TextBox txtYayinevi = new();
    private readonly NumericUpDown numBasimYili = new();
    private readonly NumericUpDown numAdet = new();
    private readonly TextBox txtOzet = new();
    private readonly Button btnKaydet = new();
    private readonly Button btnIptal = new();

    private static readonly string[] Turler =
    {
        "Roman", "Hikâye", "Şiir", "Deneme", "Tarih", "Bilim", "Felsefe",
        "Psikoloji", "Biyografi", "Bilim Kurgu", "Fantastik", "Polisiye",
        "Çocuk", "Ders Kitabı", "Diğer"
    };

    /// <summary>Formdaki bilgilerle doldurulmuş kitap. Kaydet'e basılınca geçerlidir.</summary>
    public Kitap Kitap { get; }

    public KitapDuzenleForm(Kitap? kitap = null)
    {
        Kitap = kitap ?? new Kitap { Adet = 1, BasimYili = DateTime.Today.Year };
        ArayuzuKur(kitap == null ? "Yeni Kitap" : "Kitabı Düzenle");
        AlanlariDoldur();
    }

    private void ArayuzuKur(string baslik)
    {
        Text = baslik;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(480, 520);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.White;

        var tablo = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            Padding = new Padding(20, 20, 20, 0),
            AutoSize = true
        };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        cmbTur.DropDownStyle = ComboBoxStyle.DropDown;
        cmbTur.Items.AddRange(Turler);

        numBasimYili.Minimum = 1450;
        numBasimYili.Maximum = DateTime.Today.Year;
        numAdet.Minimum = 0;
        numAdet.Maximum = 1000;

        txtOzet.Multiline = true;
        txtOzet.Height = 110;
        txtOzet.ScrollBars = ScrollBars.Vertical;
        txtOzet.PlaceholderText = "Kısa özet (yapay zekâ araması bu alanı kullanacak)";

        SatirEkle(tablo, "Başlık *", txtBaslik);
        SatirEkle(tablo, "Yazar *", txtYazar);
        SatirEkle(tablo, "Tür", cmbTur);
        SatirEkle(tablo, "ISBN", txtIsbn);
        SatirEkle(tablo, "Yayınevi", txtYayinevi);
        SatirEkle(tablo, "Basım yılı", numBasimYili);
        SatirEkle(tablo, "Adet", numAdet);
        SatirEkle(tablo, "Özet", txtOzet);

        // Kaydet: dolu, vurgulu birincil düğme
        btnKaydet.Text = "Kaydet";
        btnKaydet.Size = new Size(120, 38);
        btnKaydet.FlatStyle = FlatStyle.Flat;
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.BackColor = Color.FromArgb(37, 99, 235);
        btnKaydet.ForeColor = Color.White;
        btnKaydet.Font = new Font("Segoe UI Semibold", 10F);
        btnKaydet.Cursor = Cursors.Hand;
        btnKaydet.Click += BtnKaydet_Click;

        // İptal: çerçeveli, sade ikincil düğme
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

        Controls.Add(tablo);
        Controls.Add(altPanel);

        AcceptButton = btnKaydet;
        CancelButton = btnIptal;
    }

    private static void SatirEkle(TableLayoutPanel tablo, string etiket, Control kontrol)
    {
        var lbl = new Label
        {
            Text = etiket,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            ForeColor = Color.FromArgb(51, 65, 85),
            Margin = new Padding(0, 8, 0, 8)
        };
        kontrol.Dock = DockStyle.Fill;
        kontrol.Margin = new Padding(0, 4, 0, 4);
        tablo.Controls.Add(lbl);
        tablo.Controls.Add(kontrol);
    }

    private void AlanlariDoldur()
    {
        txtBaslik.Text = Kitap.Baslik;
        txtYazar.Text = Kitap.Yazar;
        cmbTur.Text = Kitap.Tur;
        txtIsbn.Text = Kitap.Isbn;
        txtYayinevi.Text = Kitap.Yayinevi;
        numBasimYili.Value = Math.Clamp(Kitap.BasimYili, (int)numBasimYili.Minimum, (int)numBasimYili.Maximum);
        numAdet.Value = Kitap.Adet;
        txtOzet.Text = Kitap.Ozet;
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBaslik.Text))
        {
            Uyar("Başlık boş olamaz.", txtBaslik);
            return;
        }
        if (string.IsNullOrWhiteSpace(txtYazar.Text))
        {
            Uyar("Yazar boş olamaz.", txtYazar);
            return;
        }

        Kitap.Baslik = txtBaslik.Text.Trim();
        Kitap.Yazar = txtYazar.Text.Trim();
        Kitap.Tur = cmbTur.Text.Trim();
        Kitap.Isbn = txtIsbn.Text.Trim();
        Kitap.Yayinevi = txtYayinevi.Text.Trim();
        Kitap.BasimYili = (int)numBasimYili.Value;
        Kitap.Adet = (int)numAdet.Value;
        Kitap.Ozet = txtOzet.Text.Trim();

        DialogResult = DialogResult.OK;
    }

    private static void Uyar(string mesaj, Control odak)
    {
        MessageBox.Show(mesaj, "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        odak.Focus();
    }
}
