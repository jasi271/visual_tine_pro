namespace Project_Tine
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 660);
            this.Text = "Product Management System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.Font = new Font("Segoe UI", 10F);

            // ═══════════════════════════════════════════
            //  COLOR PALETTE — Cursor IDE Inspired
            // ═══════════════════════════════════════════
            Color bgBlack      = Color.FromArgb(10, 10, 10);     // pure black bg
            Color surface      = Color.FromArgb(20, 20, 20);     // card / panel
            Color surfaceAlt   = Color.FromArgb(28, 28, 28);     // alt rows
            Color border       = Color.FromArgb(50, 50, 50);     // subtle borders
            Color textPrimary  = Color.FromArgb(228, 228, 231);  // white-silver
            Color textSecondary= Color.FromArgb(161, 161, 170);  // silver
            Color textMuted    = Color.FromArgb(113, 113, 122);  // grey
            Color accentBlue   = Color.FromArgb(59, 130, 246);   // blue accent
            Color accentDkBlue = Color.FromArgb(37, 99, 195);    // darker blue
            Color hoverGrey    = Color.FromArgb(42, 42, 42);     // hover state
            Color greenBtn     = Color.FromArgb(34, 110, 59);    // insert green
            Color redBtn       = Color.FromArgb(160, 40, 40);    // delete red
            Color amberBtn     = Color.FromArgb(160, 120, 20);   // update amber
            Color gridHeader   = Color.FromArgb(24, 24, 30);     // grid header

            this.BackColor = bgBlack;

            // ═══════════════════════════════════════════
            //  TITLE BAR LABEL (faux header)
            // ═══════════════════════════════════════════
            lblTitle = new Label();
            lblTitle.Text = "◆  Product Management";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = textPrimary;
            lblTitle.Location = new Point(28, 16);
            lblTitle.AutoSize = true;

            lblSubtitle = new Label();
            lblSubtitle.Text = "Manage your inventory with ease";
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = textMuted;
            lblSubtitle.Location = new Point(30, 48);
            lblSubtitle.AutoSize = true;

            // Thin accent line under header
            pnlAccentLine = new Panel();
            pnlAccentLine.BackColor = accentBlue;
            pnlAccentLine.Location = new Point(28, 72);
            pnlAccentLine.Size = new Size(120, 2);

            // ═══════════════════════════════════════════
            //  DATAGRIDVIEW — Dark themed
            // ═══════════════════════════════════════════
            dgvProducts = new DataGridView();
            dgvProducts.Location = new Point(28, 88);
            dgvProducts.Size = new Size(924, 260);
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.BackgroundColor = surface;
            dgvProducts.GridColor = Color.FromArgb(40, 40, 40);
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToResizeRows = false;
            dgvProducts.RowTemplate.Height = 36;

            // Header style
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = gridHeader;
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = textSecondary;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvProducts.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvProducts.ColumnHeadersHeight = 40;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Cell style
            dgvProducts.DefaultCellStyle.BackColor = surface;
            dgvProducts.DefaultCellStyle.ForeColor = textPrimary;
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(35, 55, 90);
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvProducts.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvProducts.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);

            // Alternating row
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = surfaceAlt;
            dgvProducts.AlternatingRowsDefaultCellStyle.ForeColor = textPrimary;
            dgvProducts.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(35, 55, 90);

            dgvProducts.CellClick += dgvProducts_CellClick;

            // ═══════════════════════════════════════════
            //  INPUT SECTION — Labels + Rounded TextBoxes
            // ═══════════════════════════════════════════
            int labelX = 28, inputX = 160;
            int row1Y = 372, rowGap = 50;

            // Product Name
            lblProductName = CreateLabel("Product Name", new Point(labelX, row1Y + 8), textSecondary);

            txtProductName = new RoundedTextBox();
            txtProductName.Location = new Point(inputX, row1Y);
            txtProductName.Size = new Size(280, 36);
            txtProductName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // Price
            lblPrice = CreateLabel("Price", new Point(labelX, row1Y + rowGap + 8), textSecondary);

            txtPrice = new RoundedTextBox();
            txtPrice.Location = new Point(inputX, row1Y + rowGap);
            txtPrice.Size = new Size(280, 36);
            txtPrice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // Quantity
            lblQuantity = CreateLabel("Quantity", new Point(labelX, row1Y + rowGap * 2 + 8), textSecondary);

            txtQuantity = new RoundedTextBox();
            txtQuantity.Location = new Point(inputX, row1Y + rowGap * 2);
            txtQuantity.Size = new Size(280, 36);
            txtQuantity.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // Hidden ID holder
            lblProductID = new Label();
            lblProductID.Visible = false;

            // ═══════════════════════════════════════════
            //  RIGHT-SIDE INFO CARD (status area)
            // ═══════════════════════════════════════════
            pnlInfoCard = new Panel();
            pnlInfoCard.Location = new Point(480, 370);
            pnlInfoCard.Size = new Size(472, 145);
            pnlInfoCard.BackColor = surface;
            pnlInfoCard.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            lblInfoTitle = new Label();
            lblInfoTitle.Text = "Quick Actions";
            lblInfoTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblInfoTitle.ForeColor = textPrimary;
            lblInfoTitle.Location = new Point(16, 12);
            lblInfoTitle.AutoSize = true;

            lblInfoDesc = new Label();
            lblInfoDesc.Text = "• Click a row to select it for Update / Delete\n• Use LINQ Query to analyze products > ₹100\n• All queries use parameterized SQL for security";
            lblInfoDesc.Font = new Font("Segoe UI", 9F);
            lblInfoDesc.ForeColor = textMuted;
            lblInfoDesc.Location = new Point(16, 40);
            lblInfoDesc.Size = new Size(440, 90);

            pnlInfoCard.Controls.Add(lblInfoTitle);
            pnlInfoCard.Controls.Add(lblInfoDesc);

            // ═══════════════════════════════════════════
            //  BUTTONS — Rounded, soft, modern
            // ═══════════════════════════════════════════
            int btnY = 536;
            int btnW = 130;
            int btnH = 40;
            int gap = 12;

            btnLoad = new RoundedButton();
            btnLoad.Text = "⟳  Load Data";
            btnLoad.Location = new Point(28, btnY);
            btnLoad.Size = new Size(btnW, btnH);
            btnLoad.BackColor = Color.FromArgb(30, 30, 30);
            btnLoad.BorderColor = border;
            btnLoad.HoverColor = hoverGrey;
            btnLoad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLoad.Click += btnLoad_Click;

            btnInsert = new RoundedButton();
            btnInsert.Text = "+  Insert";
            btnInsert.Location = new Point(28 + (btnW + gap) * 1, btnY);
            btnInsert.Size = new Size(btnW, btnH);
            btnInsert.BackColor = greenBtn;
            btnInsert.HoverColor = Color.FromArgb(40, 130, 70);
            btnInsert.BorderColor = Color.FromArgb(45, 140, 75);
            btnInsert.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnInsert.Click += btnInsert_Click;

            btnUpdate = new RoundedButton();
            btnUpdate.Text = "✎  Update";
            btnUpdate.Location = new Point(28 + (btnW + gap) * 2, btnY);
            btnUpdate.Size = new Size(btnW, btnH);
            btnUpdate.BackColor = amberBtn;
            btnUpdate.HoverColor = Color.FromArgb(180, 140, 30);
            btnUpdate.BorderColor = Color.FromArgb(180, 140, 30);
            btnUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete = new RoundedButton();
            btnDelete.Text = "✕  Delete";
            btnDelete.Location = new Point(28 + (btnW + gap) * 3, btnY);
            btnDelete.Size = new Size(btnW, btnH);
            btnDelete.BackColor = redBtn;
            btnDelete.HoverColor = Color.FromArgb(185, 50, 50);
            btnDelete.BorderColor = Color.FromArgb(185, 50, 50);
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDelete.Click += btnDelete_Click;

            btnClear = new RoundedButton();
            btnClear.Text = "⌀  Clear";
            btnClear.Location = new Point(28 + (btnW + gap) * 4, btnY);
            btnClear.Size = new Size(btnW, btnH);
            btnClear.BackColor = Color.FromArgb(30, 30, 30);
            btnClear.BorderColor = border;
            btnClear.HoverColor = hoverGrey;
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnClear.Click += btnClear_Click;

            btnLinq = new RoundedButton();
            btnLinq.Text = "λ  LINQ Query";
            btnLinq.Location = new Point(28 + (btnW + gap) * 5, btnY);
            btnLinq.Size = new Size(btnW + 10, btnH);
            btnLinq.BackColor = accentDkBlue;
            btnLinq.HoverColor = accentBlue;
            btnLinq.BorderColor = accentBlue;
            btnLinq.ForeColor = Color.White;
            btnLinq.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLinq.Click += btnLinq_Click;

            // ═══════════════════════════════════════════
            //  OUTPUT CONSOLE — LINQ results
            // ═══════════════════════════════════════════
            txtOutput = new TextBox();
            txtOutput.Location = new Point(28, 592);
            txtOutput.Size = new Size(924, 55);
            txtOutput.Multiline = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtOutput.ReadOnly = true;
            txtOutput.BackColor = Color.FromArgb(14, 14, 14);
            txtOutput.ForeColor = Color.FromArgb(100, 200, 140);
            txtOutput.BorderStyle = BorderStyle.FixedSingle;
            txtOutput.Font = new Font("Cascadia Code", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);

            // ═══════════════════════════════════════════
            //  ADD ALL CONTROLS
            // ═══════════════════════════════════════════
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(pnlAccentLine);
            this.Controls.Add(dgvProducts);
            this.Controls.Add(lblProductName);
            this.Controls.Add(txtProductName);
            this.Controls.Add(lblPrice);
            this.Controls.Add(txtPrice);
            this.Controls.Add(lblQuantity);
            this.Controls.Add(txtQuantity);
            this.Controls.Add(lblProductID);
            this.Controls.Add(pnlInfoCard);
            this.Controls.Add(btnLoad);
            this.Controls.Add(btnInsert);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnClear);
            this.Controls.Add(btnLinq);
            this.Controls.Add(txtOutput);
        }

        #endregion

        // ── Helper: Create a themed label ──
        private Label CreateLabel(string text, Point location, Color foreColor)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = location;
            lbl.ForeColor = foreColor;
            lbl.Font = new Font("Segoe UI", 9.5F);
            lbl.AutoSize = true;
            lbl.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            return lbl;
        }

        // ═══════════════════════════════════════════
        //  CONTROL DECLARATIONS
        // ═══════════════════════════════════════════
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlAccentLine;
        private Panel pnlInfoCard;
        private Label lblInfoTitle;
        private Label lblInfoDesc;

        private DataGridView dgvProducts;

        private Label lblProductName;
        private Label lblPrice;
        private Label lblQuantity;
        private Label lblProductID;

        private RoundedTextBox txtProductName;
        private RoundedTextBox txtPrice;
        private RoundedTextBox txtQuantity;
        private TextBox txtOutput;

        private RoundedButton btnLoad;
        private RoundedButton btnInsert;
        private RoundedButton btnUpdate;
        private RoundedButton btnDelete;
        private RoundedButton btnClear;
        private RoundedButton btnLinq;
    }
}
