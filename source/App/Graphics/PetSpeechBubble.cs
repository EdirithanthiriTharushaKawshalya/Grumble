using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

internal sealed class PetSpeechBubble : Form
{
    private readonly Font lettering = new Font("Segoe UI", 10, FontStyle.Bold);
    private string message = "";

    internal PetSpeechBubble()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        BackColor = Color.Magenta;
        TransparencyKey = BackColor;
        DoubleBuffered = true;
    }

    protected override bool ShowWithoutActivation { get { return true; } }

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= 0x20 | 0x80 | 0x80000 | 0x08000000;
            return parameters;
        }
    }

    internal void Speak(string text, Rectangle petBounds)
    {
        message = text;
        Size = new Size(TextRenderer.MeasureText(text, lettering).Width + 23, 40);
        Follow(petBounds);
        Invalidate();
        if (!Visible) Show();
    }

    internal void Follow(Rectangle petBounds)
    {
        var center = petBounds.Left + petBounds.Width / 2;
        var area = Screen.FromPoint(new Point(center, petBounds.Bottom - 1)).WorkingArea;
        var x = Math.Max(area.Left, Math.Min(center - Width / 2, area.Right - Width));
        var y = Math.Max(area.Top, petBounds.Top - Height + 20 * petBounds.Height / 158);
        var position = new Point(x, y);
        if (position != Location) Location = position;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var box = new Rectangle(1, 1, Width - 3, Height - 8);
        using (var outline = new Pen(Color.FromArgb(93, 68, 53)))
        using (var paper = new SolidBrush(Color.FromArgb(255, 247, 230)))
        using (var shape = new GraphicsPath())
        {
            var center = box.Left + box.Width / 2;
            const int corner = 12;
            shape.AddArc(box.Left, box.Top, corner, corner, 180, 90);
            shape.AddArc(box.Right - corner, box.Top, corner, corner, 270, 90);
            shape.AddArc(box.Right - corner, box.Bottom - corner, corner, corner, 0, 90);
            shape.AddLine(center + 5, box.Bottom, center, box.Bottom + 5);
            shape.AddLine(center, box.Bottom + 5, center - 5, box.Bottom);
            shape.AddArc(box.Left, box.Bottom - corner, corner, corner, 90, 90);
            shape.CloseFigure();
            e.Graphics.FillPath(paper, shape);
            e.Graphics.DrawPath(outline, shape);
        }
        TextRenderer.DrawText(e.Graphics, message, lettering, box, Color.FromArgb(64, 43, 32),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) lettering.Dispose();
        base.Dispose(disposing);
    }
}
