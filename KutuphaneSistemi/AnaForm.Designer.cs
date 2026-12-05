namespace KutuphaneSistemi;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 700);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kütüphane Yönetim Sistemi";
        ResumeLayout(false);
    }
}
