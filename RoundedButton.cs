using System.Drawing.Drawing2D;

namespace Project_Tine
{
    /// <summary>
    /// A custom button with rounded corners, hover effects,
    /// and a modern Cursor IDE-inspired aesthetic.
    /// </summary>
    public class RoundedButton : Button
    {
        // ── Appearance Properties ──
        public int BorderRadius { get; set; } = 22;
        public Color HoverColor { get; set; } = Color.FromArgb(45, 45, 45);
        public Color PressedColor { get; set; } = Color.FromArgb(60, 60, 60);
        public Color BorderColor { get; set; } = Color.FromArgb(50, 50, 50);
        public int BorderThickness { get; set; } = 1;

        private bool _isHovered = false;
        private bool _isPressed = false;

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseOverBackColor = Color.Transparent;
            FlatAppearance.MouseDownBackColor = Color.Transparent;
            BackColor = Color.FromArgb(30, 30, 30);
            ForeColor = Color.FromArgb(220, 220, 220);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            Cursor = Cursors.Hand;
            Size = new Size(130, 40);
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);

            // Determine current background color
            Color bgColor;
            if (_isPressed)
                bgColor = PressedColor;
            else if (_isHovered)
                bgColor = HoverColor;
            else
                bgColor = BackColor;

            // Draw rounded background
            using (GraphicsPath path = CreateRoundedRect(rect, BorderRadius))
            {
                using (SolidBrush brush = new SolidBrush(bgColor))
                    g.FillPath(brush, path);

                // Draw border
                using (Pen pen = new Pen(BorderColor, BorderThickness))
                    g.DrawPath(pen, path);
            }

            // Draw text centered
            TextRenderer.DrawText(g, Text, Font, rect, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovered = false;
            _isPressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            _isPressed = true;
            Invalidate();
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _isPressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        private GraphicsPath CreateRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
