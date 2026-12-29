using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KutuphaneSistemi.Data;
using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Forms;

public class KitapListeForm : Form
{
    private readonly KitapRepository repo = new();

    private readonly TextBox txtArama = new();
    private readonly GridControl gc;
    private readonly GridView gv;
    private readonly Button btnEkle = new();
    private readonly Button btnDuzenle = new();
    private readonly Button btnSil = new();
    private readonly Button btnExcel = new();
    private readonly Button btnPdf = new();
    private readonly Label lblDurum = new();

    public KitapListeForm()
    {
        (gc, gv) = GridStil.Olustur();
        ArayuzuKur();
        Load += (_, _) => Listele();
    }

    private void ArayuzuKur()
    {
        Text = "Kitaplar";
        ClientSize = new Size(1000, 600);
        MinimumSize = new Size(800, 450);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(248, 250, 252);

        var ustPanel = new Panel { Dock = DockStyle.Top, Height = 64, Padding = new Padding(16, 14, 16, 10) };

        txtArama.PlaceholderText = "🔍  Başlık, yazar veya türe göre ara...";
        txtArama.Width = 360;
        txtArama.Font = new Font("Segoe UI", 11F);
        txtArama.BorderStyle = BorderStyle.FixedSingle;
        txtArama.Location = new Point(16, 16);
        txtArama.TextChanged += (_, _) => Listele();

        DuzenleDugme(btnEkle, "+ Yeni Kitap", Color.FromArgb(22, 163, 74), Color.White, dolu: true);
        btnEkle.Click += (_, _) => Ekle();

        DuzenleDugme(btnDuzenle, "Düzenle", Color.FromArgb(37, 99, 235), Color.FromArgb(37, 99, 235), dolu: false);
        btnDuzenle.Click += (_, _) => Duzenle();

        DuzenleDugme(btnSil, "Sil", Color.Transparent, Color.FromArgb(220, 38, 38), dolu: false);
        btnSil.BackColor = Color.FromArgb(254, 242, 242);
        btnSil.FlatAppearance.BorderSize = 0;
        btnSil.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
        btnSil.Click += (_, _) => Sil();

        GridStil.ExcelDugmesi(btnExcel);
        btnExcel.Click += (_, _) => GridStil.ExceleAktar(this, gc, "kitaplar");

        GridStil.PdfDugmesi(btnPdf);
        btnPdf.Click += (_, _) => GridStil.PdfeAktar(this, gc, "kitaplar", "Kitap Listesi", lblDurum.Text);

        var dugmeler = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            WrapContents = false
        };
        dugmeler.Controls.AddRange(new Control[] { btnEkle, btnDuzenle, btnSil, btnExcel, btnPdf });

        ustPanel.Controls.Add(txtArama);
        ustPanel.Controls.Add(dugmeler);

        GridStil.Sutun(gv, nameof(Kitap.Baslik), "Başlık", 280);
        GridStil.Sutun(gv, nameof(Kitap.Yazar), "Yazar", 180);
        GridStil.Sutun(gv, nameof(Kitap.Tur), "Tür", 110);
        GridStil.Sutun(gv, nameof(Kitap.Yayinevi), "Yayınevi", 140);
        GridStil.Sutun(gv, nameof(Kitap.BasimYili), "Yıl", 60, ortala: true);
        GridStil.Sutun(gv, nameof(Kitap.Adet), "Adet", 60, ortala: true);
        GridStil.Sutun(gv, nameof(Kitap.Mevcut), "Rafta", 60, ortala: true);

        gv.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName == nameof(Kitap.Mevcut) && e.CellValue is int mevcut && mevcut == 0)
            {
                e.Appearance.ForeColor = Color.FromArgb(220, 38, 38);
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

    private void Listele()
    {
        try
        {
            var metin = txtArama.Text.Trim();
            gc.DataSource = metin.Length == 0 ? repo.TumunuGetir() : repo.Ara(metin);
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
            .Select(i => gv.GetRow(i)).OfType<Kitap>().ToList();
        var toplam = gorunen.Sum(k => k.Adet);
        var rafta = gorunen.Sum(k => k.Mevcut);
        lblDurum.Text = $"{gorunen.Count} kitap  •  {toplam} kopya  •  {rafta} rafta  •  {toplam - rafta} ödünçte";
    }

    private Kitap? SeciliKitap() => gv.GetFocusedRow() as Kitap;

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
            XtraMessageBox.Show(this, "Lütfen düzenlenecek kitabı seçin.", "Bilgi",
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
            XtraMessageBox.Show(this, "Lütfen silinecek kitabı seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var onay = XtraMessageBox.Show(this, $"\"{secili.Baslik}\" silinsin mi?", "Silme onayı",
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
