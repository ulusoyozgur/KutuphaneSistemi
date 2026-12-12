using DevExpress.Images;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraTab;
using DevExpress.XtraTabbedMdi;
using KutuphaneSistemi.Data;
using KutuphaneSistemi.Forms;

namespace KutuphaneSistemi;

/// <summary>
/// Ana pencere: üstte Ribbon menü, ortada sekmeli çalışma alanı, altta durum çubuğu.
/// Kitap, üye ve ödünç ekranları ana pencerenin içinde sekme olarak açılır.
/// </summary>
public partial class AnaForm : RibbonForm
{
    private readonly RibbonControl ribbon = new();
    private readonly RibbonStatusBar durumCubugu = new();
    private readonly XtraTabbedMdiManager sekmeYoneticisi = new();

    private readonly BarStaticItem lblKitap = new();
    private readonly BarStaticItem lblOdunc = new();
    private readonly BarStaticItem lblGeciken = new();

    private readonly KitapRepository kitapRepo = new();
    private readonly OduncRepository oduncRepo = new();

    public AnaForm()
    {
        InitializeComponent();
        ArayuzuKur();
        Load += (_, _) => DurumuGuncelle();
    }

    private void ArayuzuKur()
    {
        Text = "Kütüphane Yönetim Sistemi";
        WindowState = FormWindowState.Maximized;
        IsMdiContainer = true;

        // --- Ribbon ---
        ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        ribbon.ShowToolbarCustomizeItem = false;
        ribbon.RibbonStyle = RibbonControlStyle.Office2019;

        var sayfa = new RibbonPage("Ana Sayfa");

        var grpKayitlar = new RibbonPageGroup("Kayıtlar") { AllowTextClipping = false };
        grpKayitlar.ItemLinks.Add(BuyukDugme("Kitaplar", "svgimages/icon%20builder/actions_book.svg",
            "Kitapları listele, ekle, düzenle", () => SekmeAc<KitapListeForm>()));
        grpKayitlar.ItemLinks.Add(BuyukDugme("Üyeler", "svgimages/business%20objects/bo_employee.svg",
            "Öğrenci ve personel kayıtları", () => SekmeAc<UyeListeForm>()));

        var grpIslemler = new RibbonPageGroup("İşlemler") { AllowTextClipping = false };
        grpIslemler.ItemLinks.Add(BuyukDugme("Ödünç / İade", "svgimages/business%20objects/bo_transition.svg",
            "Kitap ödünç ver, iade al, gecikmeleri izle", () => SekmeAc<OduncForm>()));

        var grpGorunum = new RibbonPageGroup("Görünüm") { AllowTextClipping = false };
        grpGorunum.ItemLinks.Add(BuyukDugme("Yenile", "svgimages/icon%20builder/actions_refresh.svg",
            "Durum çubuğundaki sayıları yenile", DurumuGuncelle));
        var tema = new SkinDropDownButtonItem { Caption = "Tema", RibbonStyle = RibbonItemStyles.Large };
        ribbon.Items.Add(tema);
        grpGorunum.ItemLinks.Add(tema);

        sayfa.Groups.AddRange(new[] { grpKayitlar, grpIslemler, grpGorunum });
        ribbon.Pages.Add(sayfa);

        // --- Durum çubuğu ---
        durumCubugu.Ribbon = ribbon;
        foreach (var etiket in new[] { lblKitap, lblOdunc, lblGeciken })
        {
            ribbon.Items.Add(etiket);
            durumCubugu.ItemLinks.Add(etiket);
        }

        // --- Sekmeli çalışma alanı ---
        sekmeYoneticisi.MdiParent = this;
        sekmeYoneticisi.ClosePageButtonShowMode = ClosePageButtonShowMode.InAllTabPageHeaders;
        sekmeYoneticisi.PageRemoved += (_, _) => DurumuGuncelle();
        MdiChildActivate += (_, _) => DurumuGuncelle();

        Controls.Add(ribbon);
        Controls.Add(durumCubugu);
        Ribbon = ribbon;
        StatusBar = durumCubugu;
    }

    private BarButtonItem BuyukDugme(string baslik, string svgYolu, string ipucu, Action tiklama)
    {
        var dugme = new BarButtonItem(ribbon.Manager, baslik) { RibbonStyle = RibbonItemStyles.Large };
        dugme.ImageOptions.SvgImage = Ikon(svgYolu);
        dugme.Hint = ipucu;
        dugme.ItemClick += (_, _) => tiklama();
        return dugme;
    }

    /// <summary>DevExpress'in hazır SVG ikon kütüphanesinden ikon yükler; bulunamazsa ikonsuz devam eder.</summary>
    private static SvgImage? Ikon(string yol)
    {
        try { return ImageResourceCache.Default.GetSvgImage(yol); }
        catch { return null; }
    }

    /// <summary>Ekranı sekme olarak açar; zaten açıksa o sekmeye geçer.</summary>
    private void SekmeAc<T>() where T : Form, new()
    {
        var acik = MdiChildren.OfType<T>().FirstOrDefault();
        if (acik != null)
        {
            acik.Activate();
            return;
        }

        var form = new T { MdiParent = this };
        form.FormClosed += (_, _) => DurumuGuncelle();
        form.Show();
    }

    /// <summary>Durum çubuğundaki özet sayıları veritabanından günceller.</summary>
    private void DurumuGuncelle()
    {
        try
        {
            var kitaplar = kitapRepo.TumunuGetir();
            var aktifler = oduncRepo.Listele(OduncRepository.Filtre.Odunctekiler);
            var geciken = aktifler.Count(o => o.Gecikti);

            lblKitap.Caption = $"📚 {kitaplar.Count} kitap ({kitaplar.Sum(k => k.Adet)} kopya)";
            lblOdunc.Caption = $"📤 {aktifler.Count} kitap ödünçte";
            lblGeciken.Caption = geciken > 0 ? $"⚠ {geciken} gecikmiş ödünç" : "✓ Gecikmiş ödünç yok";
            lblGeciken.ItemAppearance.Normal.ForeColor = geciken > 0 ? Color.FromArgb(220, 38, 38) : Color.Empty;
        }
        catch
        {
            // Durum çubuğu yalnızca bilgi amaçlı; hata olursa uygulamayı durdurmaz
        }
    }
}
