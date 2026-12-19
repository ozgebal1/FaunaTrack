using System.Drawing.Imaging;

namespace FaunaTrack;

[System.ComponentModel.DesignerCategory("Code")]
public class SolukLogoPictureBox : PictureBox
{
    public SolukLogoPictureBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Image is null)
            return;

        float scale = Math.Min((float)ClientSize.Width / Image.Width, (float)ClientSize.Height / Image.Height);
        int width = (int)(Image.Width * scale);
        int height = (int)(Image.Height * scale);
        var target = new Rectangle((ClientSize.Width - width) / 2, (ClientSize.Height - height) / 2, width, height);
        using var attributes = new ImageAttributes();
        attributes.SetColorMatrix(new ColorMatrix { Matrix33 = 0.13f }, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
        e.Graphics.DrawImage(Image, target, 0, 0, Image.Width, Image.Height, GraphicsUnit.Pixel, attributes);
    }
}
