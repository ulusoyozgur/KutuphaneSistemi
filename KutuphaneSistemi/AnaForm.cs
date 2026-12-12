using KutuphaneSistemi.Forms;

namespace KutuphaneSistemi;

public partial class AnaForm : Form
{
    public AnaForm()
    {
        InitializeComponent();
        MenuyuKur();
    }

    /// <summary>
    /// Geçici ana menü. DevExpress aşamasında Ribbon menü ve dashboard ile değiştirilecek.
    /// </summary>
    private void MenuyuKur()
    {
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 10F);

        var baslik = new Label
        {
            Text = "📚  Kütüphane Yönetim Sistemi",
            Font = new Font("Segoe UI Semibold", 20F),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = true,
            Location = new Point(40, 40)
        };

        var btnKitaplar = new Button
        {
            Text = "Kitaplar",
            Size = new Size(220, 90),
            Location = new Point(40, 120),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(15, 23, 42),
            Font = new Font("Segoe UI Semibold", 13F),
            Cursor = Cursors.Hand
        };
        btnKitaplar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnKitaplar.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
        btnKitaplar.Click += (_, _) =>
        {
            using var form = new KitapListeForm();
            form.ShowDialog(this);
        };

        // Üyeler: Kitaplar düğmesinden farklı olarak koyu zeminli kart
        var btnUyeler = new Button
        {
            Text = "Üyeler",
            Size = new Size(220, 90),
            Location = new Point(280, 120),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(30, 41, 59),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 13F),
            Cursor = Cursors.Hand
        };
        btnUyeler.FlatAppearance.BorderSize = 0;
        btnUyeler.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
        btnUyeler.Click += (_, _) =>
        {
            using var form = new UyeListeForm();
            form.ShowDialog(this);
        };

        // Ödünç / İade: çivit mavisi dolu kart, ana işlem olduğu için en geniş düğme
        var btnOdunc = new Button
        {
            Text = "Ödünç / İade",
            Size = new Size(460, 90),
            Location = new Point(40, 230),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(79, 70, 229),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 14F),
            Cursor = Cursors.Hand
        };
        btnOdunc.FlatAppearance.BorderSize = 0;
        btnOdunc.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
        btnOdunc.Click += (_, _) =>
        {
            using var form = new OduncForm();
            form.ShowDialog(this);
        };

        Controls.Add(baslik);
        Controls.Add(btnKitaplar);
        Controls.Add(btnUyeler);
        Controls.Add(btnOdunc);
    }
}
