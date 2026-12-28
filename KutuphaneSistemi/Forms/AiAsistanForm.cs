using DevExpress.XtraEditors;
using KutuphaneSistemi.Data;
using KutuphaneSistemi.Models;
using KutuphaneSistemi.Services.Ai;
using ComboBox = System.Windows.Forms.ComboBox;

namespace KutuphaneSistemi.Forms;

public class AiAsistanForm : Form
{
    private readonly IAiService servis = AiServisFabrikasi.Olustur();
    private readonly KitapRepository kitapRepo = new();
    private readonly UyeRepository uyeRepo = new();
    private readonly OduncRepository oduncRepo = new();

    private readonly Label lblMotor = new();
    private double? sonSure;
    private readonly ToolTip ipucu = new() { AutoPopDelay = 20000 };
    private readonly TextBox txtSorgu = new();
    private readonly Button btnAra = new();
    private readonly FlowLayoutPanel aramaSonuclari = new();
    private readonly ComboBox cmbUye = new();
    private readonly Label lblGecmis = new();
    private readonly Button btnOner = new();
    private readonly FlowLayoutPanel oneriSonuclari = new();

    private static readonly string[] OrnekSorgular =
    {
        "savaş ve aşk temalı klasik roman", "uzay ve gelecek", "Türk tarihi", "felsefi bir yolculuk"
    };

    public AiAsistanForm()
    {
        ArayuzuKur();
        Load += (_, _) =>
        {
            UyeleriYukle();
            MotoruGoster();
        };
        Activated += (_, _) => UyeleriYukle();
    }

    private void ArayuzuKur()
    {
        Text = "Akıllı Asistan";
        ClientSize = new Size(1200, 760);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(241, 245, 249);

        var baslik = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(20, 14, 20, 0) };
        baslik.Controls.Add(new Label
        {
            Text = "✨ Akıllı Asistan",
            Font = new Font("Segoe UI Semibold", 16F),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = true,
            Dock = DockStyle.Left
        });
        lblMotor.AutoSize = true;
        lblMotor.Dock = DockStyle.Right;
        lblMotor.Padding = new Padding(12, 6, 12, 6);
        lblMotor.Margin = new Padding(0, 6, 0, 0);
        lblMotor.Font = new Font("Segoe UI Semibold", 9.5F);
        lblMotor.Cursor = Cursors.Hand;
        lblMotor.Click += (_, _) => MotorDetayiGoster();
        baslik.Controls.Add(lblMotor);

        var izgara = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(14, 0, 14, 14)
        };
        izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        izgara.Controls.Add(AramaKarti(), 0, 0);
        izgara.Controls.Add(OneriKarti(), 1, 0);

        Controls.Add(izgara);
        Controls.Add(baslik);
    }

    private Panel AramaKarti()
    {
        var kart = Kart("🔎  Doğal dille kitap ara", "Aklındaki kitabı cümleyle anlat, katalogdan en uygunlarını bulsun.");

        txtSorgu.Multiline = true;
        txtSorgu.Height = 64;
        txtSorgu.Dock = DockStyle.Top;
        txtSorgu.Font = new Font("Segoe UI", 11F);
        txtSorgu.PlaceholderText = "Örn: savaş ve aşk temalı klasik bir roman";
        txtSorgu.BorderStyle = BorderStyle.FixedSingle;
        txtSorgu.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                _ = AraAsync();
            }
        };

        var ornekler = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38, Padding = new Padding(0, 6, 0, 0) };
        foreach (var o in OrnekSorgular)
        {
            var etiket = new Button
            {
                Text = o,
                AutoSize = true,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(245, 243, 255),
                ForeColor = Color.FromArgb(109, 40, 217),
                Font = new Font("Segoe UI", 9F),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 6, 0)
            };
            etiket.FlatAppearance.BorderColor = Color.FromArgb(221, 214, 254);
            etiket.Click += (_, _) =>
            {
                txtSorgu.Text = o;
                _ = AraAsync();
            };
            ornekler.Controls.Add(etiket);
        }

        btnAra.Text = "✨  Ara";
        btnAra.Dock = DockStyle.Top;
        btnAra.Height = 40;
        btnAra.FlatStyle = FlatStyle.Flat;
        btnAra.FlatAppearance.BorderSize = 0;
        btnAra.BackColor = Color.FromArgb(124, 58, 237);
        btnAra.ForeColor = Color.White;
        btnAra.Font = new Font("Segoe UI Semibold", 10.5F);
        btnAra.Cursor = Cursors.Hand;
        btnAra.Click += (_, _) => _ = AraAsync();

        SonucAlani(aramaSonuclari);

        var icerik = (Panel)kart.Tag!;
        icerik.Controls.Add(aramaSonuclari);
        icerik.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
        icerik.Controls.Add(btnAra);
        icerik.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
        icerik.Controls.Add(ornekler);
        icerik.Controls.Add(txtSorgu);
        return kart;
    }

    private Panel OneriKarti()
    {
        var kart = Kart("🎯  Üyeye kişisel öneri", "Üyenin okuma geçmişine bakarak sevebileceği kitapları önerir.");

        cmbUye.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbUye.Dock = DockStyle.Top;
        cmbUye.Font = new Font("Segoe UI", 11F);
        cmbUye.SelectedIndexChanged += (_, _) => GecmisiGoster();

        lblGecmis.Dock = DockStyle.Top;
        lblGecmis.Height = 44;
        lblGecmis.Padding = new Padding(0, 6, 0, 0);
        lblGecmis.ForeColor = Color.FromArgb(100, 116, 139);
        lblGecmis.Font = new Font("Segoe UI", 9.5F);

        btnOner.Text = "🎯  Öner";
        btnOner.Dock = DockStyle.Top;
        btnOner.Height = 40;
        btnOner.FlatStyle = FlatStyle.Flat;
        btnOner.FlatAppearance.BorderSize = 0;
        btnOner.BackColor = Color.FromArgb(13, 148, 136);
        btnOner.ForeColor = Color.White;
        btnOner.Font = new Font("Segoe UI Semibold", 10.5F);
        btnOner.Cursor = Cursors.Hand;
        btnOner.Click += (_, _) => _ = OnerAsync();

        SonucAlani(oneriSonuclari);

        var icerik = (Panel)kart.Tag!;
        icerik.Controls.Add(oneriSonuclari);
        icerik.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
        icerik.Controls.Add(btnOner);
        icerik.Controls.Add(lblGecmis);
        icerik.Controls.Add(cmbUye);
        return kart;
    }

    private static Panel Kart(string baslik, string aciklama)
    {
        var kart = new Panel { Dock = DockStyle.Fill, Margin = new Padding(6), Padding = new Padding(18, 14, 18, 14), BackColor = Color.White };
        var icerik = new Panel { Dock = DockStyle.Fill };
        kart.Controls.Add(icerik);
        kart.Controls.Add(new Label
        {
            Text = aciklama,
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = Color.FromArgb(100, 116, 139)
        });
        kart.Controls.Add(new Label
        {
            Text = baslik,
            Dock = DockStyle.Top,
            Height = 30,
            Font = new Font("Segoe UI Semibold", 12.5F),
            ForeColor = Color.FromArgb(15, 23, 42)
        });
        kart.Tag = icerik;
        return kart;
    }

    private static int KartGenisligi(FlowLayoutPanel alan) =>
        Math.Max(100, alan.Width - SystemInformation.VerticalScrollBarWidth - 10);

    private static void SonucAlani(FlowLayoutPanel alan)
    {
        alan.Dock = DockStyle.Fill;
        alan.FlowDirection = FlowDirection.TopDown;
        alan.WrapContents = false;
        alan.AutoScroll = true;
        alan.Resize += (_, _) =>
        {
            foreach (Control c in alan.Controls) c.Width = KartGenisligi(alan);
        };
    }

    private void UyeleriYukle()
    {
        try
        {
            var secili = (cmbUye.SelectedItem as Kisi)?.Id;
            cmbUye.BeginUpdate();
            cmbUye.Items.Clear();
            foreach (var u in uyeRepo.TumunuGetir()) cmbUye.Items.Add(u);
            cmbUye.EndUpdate();
            var hedef = cmbUye.Items.Cast<Kisi>().FirstOrDefault(u => u.Id == secili);
            if (hedef != null) cmbUye.SelectedItem = hedef;
            else if (cmbUye.Items.Count > 0) cmbUye.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            lblGecmis.Text = ex.Message;
        }
    }

    private List<Kitap> OkuduguKitaplar(Kisi uye)
    {
        var idler = oduncRepo.UyeninKitaplari(uye.Id).ToHashSet();
        return kitapRepo.TumunuGetir().Where(k => idler.Contains(k.Id)).ToList();
    }

    private void GecmisiGoster()
    {
        if (cmbUye.SelectedItem is not Kisi uye)
        {
            lblGecmis.Text = "";
            return;
        }
        var okudugu = OkuduguKitaplar(uye);
        lblGecmis.Text = okudugu.Count == 0
            ? "Bu üyenin henüz ödünç geçmişi yok; popüler kitaplar önerilecek."
            : $"Okudukları ({okudugu.Count}): {string.Join(", ", okudugu.Take(4).Select(k => k.Baslik))}{(okudugu.Count > 4 ? "…" : "")}";
    }

    private void MotorDetayiGoster()
    {
        var hata = (servis as HibritAiService)?.SonHata;
        var metin = hata == null
            ? $"Kullanılan model: {servis.Ad}"
            : $"Gemini'ye ulaşılamadı, sonuçlar yerel modelle üretildi.\n\nAyrıntı: {hata}";
        XtraMessageBox.Show(this, metin, "Yapay zekâ motoru", MessageBoxButtons.OK,
            hata == null ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private void MotoruGoster()
    {
        var cevrimici = servis.Ad.StartsWith("Gemini");
        var sure = sonSure is double s ? $" • {s:0.0} sn" : "";
        lblMotor.Text = cevrimici ? $"⚡ {servis.Ad}{sure}" : $"🧠 {servis.Ad}{sure}";
        lblMotor.BackColor = cevrimici ? Color.FromArgb(220, 252, 231) : Color.FromArgb(224, 231, 255);
        lblMotor.ForeColor = cevrimici ? Color.FromArgb(21, 128, 61) : Color.FromArgb(67, 56, 202);

        ipucu.SetToolTip(lblMotor, cevrimici ? "Sonuçlar Google Gemini modeliyle üretiliyor." : "Sonuçlar bilgisayardaki yerel modelle üretiliyor.");

        if (servis is HibritAiService h && h.SonHata != null)
        {
            ipucu.SetToolTip(lblMotor, h.SonHata);
            lblMotor.Text = $"🧠 {servis.Ad} • Gemini'ye ulaşılamadı";
            lblMotor.BackColor = Color.FromArgb(254, 243, 199);
            lblMotor.ForeColor = Color.FromArgb(146, 64, 14);
        }
    }

    private async Task AraAsync()
    {
        var sorgu = txtSorgu.Text.Trim();
        if (sorgu.Length < 3)
        {
            XtraMessageBox.Show(this, "Lütfen aradığın kitabı biraz daha anlat.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtSorgu.Focus();
            return;
        }

        await Calistir(btnAra, aramaSonuclari, async () =>
            await servis.AraAsync(sorgu, kitapRepo.TumunuGetir()));
    }

    private async Task OnerAsync()
    {
        if (cmbUye.SelectedItem is not Kisi uye)
        {
            XtraMessageBox.Show(this, "Lütfen bir üye seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        await Calistir(btnOner, oneriSonuclari, async () =>
            await servis.OnerAsync(uye, OkuduguKitaplar(uye), kitapRepo.TumunuGetir()));
    }

    private async Task Calistir(Button dugme, FlowLayoutPanel alan, Func<Task<List<AiSonuc>>> islem)
    {
        var eskiMetin = dugme.Text;
        dugme.Enabled = false;
        dugme.Text = "Düşünüyor...";
        UseWaitCursor = true;
        var sayac = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var sonuclar = await islem();
            sonSure = sayac.Elapsed.TotalSeconds;
            SonuclariGoster(alan, sonuclar);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(this, ex.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            dugme.Text = eskiMetin;
            dugme.Enabled = true;
            UseWaitCursor = false;
            MotoruGoster();
        }
    }

    private static void SonuclariGoster(FlowLayoutPanel alan, List<AiSonuc> sonuclar)
    {
        alan.SuspendLayout();
        alan.Controls.Clear();

        if (sonuclar.Count == 0)
        {
            alan.Controls.Add(new Label
            {
                Text = "Uygun kitap bulunamadı. Farklı kelimelerle tekrar dene.",
                AutoSize = false,
                Width = KartGenisligi(alan),
                Height = 40,
                ForeColor = Color.FromArgb(100, 116, 139)
            });
        }
        else
        {
            var enYuksek = sonuclar.Max(s => s.Puan);
            var sira = 1;
            foreach (var s in sonuclar)
            {
                var oran = enYuksek <= 0 ? 0 : s.Puan / enYuksek;
                alan.Controls.Add(new SonucKarti(sira++, s, oran) { Width = KartGenisligi(alan) });
            }
        }
        alan.ResumeLayout();
    }

    private class SonucKarti : Panel
    {
        public SonucKarti(int sira, AiSonuc s, double oran)
        {
            Height = 104;
            Margin = new Padding(0, 0, 0, 8);
            BackColor = Color.FromArgb(248, 250, 252);
            Padding = new Padding(14, 10, 14, 10);

            var rafta = s.Kitap.OduncVerilebilir;
            var rozet = new Label
            {
                Text = rafta ? $"Rafta {s.Kitap.Mevcut}" : "Rafta yok",
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(8, 3, 8, 3),
                Font = new Font("Segoe UI Semibold", 9F),
                BackColor = rafta ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 226, 226),
                ForeColor = rafta ? Color.FromArgb(21, 128, 61) : Color.FromArgb(185, 28, 28)
            };

            var baslik = new Label
            {
                Text = $"{sira}. {s.Kitap.Baslik}",
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI Semibold", 11F),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoEllipsis = true
            };
            var ust = new Panel { Dock = DockStyle.Top, Height = 24 };
            ust.Controls.Add(baslik);
            ust.Controls.Add(rozet);
            baslik.Dock = DockStyle.Fill;

            var bilgi = new Label
            {
                Text = $"{s.Kitap.Yazar}  •  {(s.Kitap.Tur.Length > 0 ? s.Kitap.Tur : "Tür belirtilmemiş")}",
                Dock = DockStyle.Top,
                Height = 22,
                ForeColor = Color.FromArgb(71, 85, 105)
            };
            var gerekce = new Label
            {
                Text = s.Gerekce,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoEllipsis = true
            };

            var cubukZemin = new Panel { Dock = DockStyle.Bottom, Height = 6, BackColor = Color.FromArgb(226, 232, 240) };
            var cubuk = new Panel { Dock = DockStyle.Left, BackColor = Color.FromArgb(124, 58, 237) };
            cubukZemin.Controls.Add(cubuk);
            cubukZemin.Resize += (_, _) => cubuk.Width = (int)(cubukZemin.Width * oran);

            Controls.Add(gerekce);
            Controls.Add(bilgi);
            Controls.Add(ust);
            Controls.Add(cubukZemin);
        }
    }
}
