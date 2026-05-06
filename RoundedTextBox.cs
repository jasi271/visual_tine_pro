using System.Drawing.Drawing2D;

namespace Project_Tine
{
    /// <summary>
    /// A TextBox wrapped in a custom-painted panel to give it
    /// rounded corners and a Cursor IDE-inspired look.
    /// </summary>
    public class RoundedTextBox : Panel
    {
        public TextBox InnerTextBox { get; private set; }

        public int BorderRadius { get; set; } = 12;
        public Color BorderColor { get; set; } = Color.FromArgb(50, 50, 50);
        public Color FocusBorderColor { get; set; } = Color.FromArgb(80, 140, 230);
        public Color InputBackColor { get; set; } = Color.FromArgb(20, 20, 20);

        private bool _isFocused = false;

        public RoundedTextBox()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Padding = new Padding(12, 6, 12, 6);
            Size = new Size(260, 36);

            InnerTextBox = new TextBox();
            InnerTextBox.BorderStyle = BorderStyle.None;
            InnerTextBox.BackColor = InputBackColor;
            InnerTextBox.ForeColor = Color.FromArgb(230, 230, 230);
            InnerTextBox.Font = new Font("Segoe UI", 10F);
            InnerTextBox.Dock = DockStyle.Fill;
            InnerTextBox.Enter += (s, e) => { _isFocused = true; Invalidate(); };
            InnerTextBox.Leave += (s, e) => { _isFocused = false; Invalidate(); };

            Controls.Add(InnerTextBox);
        }

        /// <summary>Gets or sets the text of the inner TextBox.</summary>
        public override string? Text
        {
            get => InnerTextBox.Text;
            set => InnerTextBox.Text = value ?? string.Empty;
        }

        /// <summary>Clears the inner TextBox text.</summary>
        public void Clear() => InnerTextBox.Clear();

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = CreateRoundedRect(rect, BorderRadius))
            {
                // Fill background
                using (SolidBrush brush = new SolidBrush(InputBackColor))
                    g.FillPath(brush, path);

                // Draw border — blue glow when focused
                Color borderClr = _isFocused ? FocusBorderColor : BorderColor;
                using (Pen pen = new Pen(borderClr, _isFocused ? 1.5f : 1f))
                    g.DrawPath(pen, path);
            }

            // Clip the inner textbox to the rounded region
            this.Region = new Region(CreateRoundedRect(
                new Rectangle(0, 0, Width, Height), BorderRadius));
        }

        private GraphicsPath CreateRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
