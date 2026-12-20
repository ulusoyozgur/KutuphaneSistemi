using DevExpress.Images;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraTab;
using DevExpress.XtraTabbedMdi;
using KutuphaneSistemi.Data;
using KutuphaneSistemi.Forms;

namespace KutuphaneSistemi;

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
        Load += (_, _) =>
        {
            SekmeAc<DashboardForm>();
            DurumuGuncelle();
        };
    }

    private void ArayuzuKur()
    {
        Text = "Kütüphane Yönetim Sistemi";
        WindowState = FormWindowState.Maximized;
        IsMdiContainer = true;

        ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        ribbon.ShowToolbarCustomizeItem = false;
        ribbon.RibbonStyle = RibbonControlStyle.Office2019;

        var sayfa = new RibbonPage("Ana Sayfa");

        var grpGenel = new RibbonPageGroup("Genel") { AllowTextClipping = false };
        grpGenel.ItemLinks.Add(BuyukDugme("Özet", "svgimages/business%20objects/bo_dashboard.svg",
            "Grafikler, gecikmiş ödünçler ve genel durum", () => SekmeAc<DashboardForm>()));

        var grpKayitlar = new RibbonPageGroup("Kayıtlar") { AllowTextClipping = false };
        grpKayitlar.ItemLinks.Add(BuyukDugme("Kitaplar", "svgimages/icon%20builder/actions_book.svg",
            "Kitapları listele, ekle, düzenle", () => SekmeAc<KitapListeForm>()));
        grpKayitlar.ItemLinks.Add(BuyukDugme("Üyeler", "svgimages/business%20objects/bo_employee.svg",
            "Öğrenci ve personel kayıtları", () => SekmeAc<UyeListeForm>()));

        var grpIslemler = new RibbonPageGroup("İşlemler") { AllowTextClipping = false };
        grpIslemler.ItemLinks.Add(BuyukDugme("Ödünç / İade", "svgimages/business%20objects/bo_transition.svg",
            "Kitap ödünç ver, iade al, gecikmeleri izle", () => SekmeAc<OduncForm>()));

        var grpAi = new RibbonPageGroup("Yapay Zekâ") { AllowTextClipping = false };
        grpAi.ItemLinks.Add(BuyukDugme("Akıllı Asistan", "svgimages/icon%20builder/business_idea.svg",
            "Doğal dille kitap ara, üyelere kişisel kitap önerisi al", () => SekmeAc<AiAsistanForm>()));

        var grpGorunum = new RibbonPageGroup("Görünüm") { AllowTextClipping = false };
        grpGorunum.ItemLinks.Add(BuyukDugme("Yenile", "svgimages/icon%20builder/actions_refresh.svg",
            "Durum çubuğundaki sayıları yenile", DurumuGuncelle));
        var tema = new SkinDropDownButtonItem { Caption = "Tema", RibbonStyle = RibbonItemStyles.Large };
        ribbon.Items.Add(tema);
        grpGorunum.ItemLinks.Add(tema);

        sayfa.Groups.AddRange(new[] { grpGenel, grpKayitlar, grpIslemler, grpAi, grpGorunum });
        ribbon.Pages.Add(sayfa);

        durumCubugu.Ribbon = ribbon;
        foreach (var etiket in new[] { lblKitap, lblOdunc, lblGeciken })
        {
            ribbon.Items.Add(etiket);
            durumCubugu.ItemLinks.Add(etiket);
        }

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

    private static SvgImage? Ikon(string yol)
    {
        try { return ImageResourceCache.Default.GetSvgImage(yol); }
        catch { return null; }
    }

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
        }
    }
}
