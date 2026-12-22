
namespace Cvecara_AP.Forms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlLevo;
        private System.Windows.Forms.Panel pnlDesno;

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblPodnaslov;
        private System.Windows.Forms.Label lblPrijava;
        private System.Windows.Forms.Label lblKorisnickoIme;
        private System.Windows.Forms.TextBox txtKorisnickoIme;
        private System.Windows.Forms.Label lblLozinka;
        private System.Windows.Forms.TextBox txtLozinka;
        private System.Windows.Forms.Button btnPrijava;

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
            this.pnlLevo = new System.Windows.Forms.Panel();
            this.pnlDesno = new System.Windows.Forms.Panel();

            this.lblNaslov = new System.Windows.Forms.Label();
            this.lblPodnaslov = new System.Windows.Forms.Label();

            this.lblPrijava = new System.Windows.Forms.Label();
            this.lblKorisnickoIme = new System.Windows.Forms.Label();
            this.txtKorisnickoIme = new System.Windows.Forms.TextBox();

            this.lblLozinka = new System.Windows.Forms.Label();
            this.txtLozinka = new System.Windows.Forms.TextBox();

            this.btnPrijava = new System.Windows.Forms.Button();

            this.pnlLevo.SuspendLayout();
            this.pnlDesno.SuspendLayout();
            this.SuspendLayout();

            // =========================================
            // LEVI ROZE PANEL
            // =========================================

            this.pnlLevo.BackColor =
                System.Drawing.Color.FromArgb(214, 51, 108);

            this.pnlLevo.Dock =
                System.Windows.Forms.DockStyle.Left;

            this.pnlLevo.Name = "pnlLevo";
            this.pnlLevo.Size =
                new System.Drawing.Size(330, 700);

            this.pnlLevo.TabIndex = 0;

            this.pnlLevo.Controls.Add(this.lblNaslov);
            this.pnlLevo.Controls.Add(this.lblPodnaslov);

            // =========================================
            // NASLOV CVEĆARA
            // =========================================

            this.lblNaslov.AutoSize = true;

            this.lblNaslov.BackColor =
                System.Drawing.Color.Transparent;

            this.lblNaslov.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    28F,
                    System.Drawing.FontStyle.Bold);

            this.lblNaslov.ForeColor =
                System.Drawing.Color.White;

            this.lblNaslov.Location =
                new System.Drawing.Point(70, 250);

            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Text = "Cvećara";

            // =========================================
            // PODNASLOV
            // =========================================

            this.lblPodnaslov.AutoSize = true;

            this.lblPodnaslov.BackColor =
                System.Drawing.Color.Transparent;

            this.lblPodnaslov.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F);

            this.lblPodnaslov.ForeColor =
                System.Drawing.Color.White;

            this.lblPodnaslov.Location =
                new System.Drawing.Point(35, 320);

            this.lblPodnaslov.Name = "lblPodnaslov";

            this.lblPodnaslov.Text =
                "Najlepše cveće za svaku priliku";

            // =========================================
            // DESNI BELI PANEL
            // =========================================

            this.pnlDesno.BackColor =
                System.Drawing.Color.FromArgb(255, 250, 252);

            this.pnlDesno.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlDesno.Name = "pnlDesno";
            this.pnlDesno.TabIndex = 1;

            this.pnlDesno.Controls.Add(this.lblPrijava);
            this.pnlDesno.Controls.Add(this.lblKorisnickoIme);
            this.pnlDesno.Controls.Add(this.txtKorisnickoIme);
            this.pnlDesno.Controls.Add(this.lblLozinka);
            this.pnlDesno.Controls.Add(this.txtLozinka);
            this.pnlDesno.Controls.Add(this.btnPrijava);

            // =========================================
            // NASLOV PRIJAVE
            // =========================================

            this.lblPrijava.AutoSize = false;

            this.lblPrijava.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    22F,
                    System.Drawing.FontStyle.Bold);

            this.lblPrijava.ForeColor =
                System.Drawing.Color.FromArgb(64, 64, 64);

            this.lblPrijava.Location =
                new System.Drawing.Point(100, 100);

            this.lblPrijava.Name = "lblPrijava";

            this.lblPrijava.Size =
                new System.Drawing.Size(340, 45);

            this.lblPrijava.Text = "Prijavite se";

            this.lblPrijava.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            // =========================================
            // KORISNIČKO IME - LABEL
            // =========================================

            this.lblKorisnickoIme.AutoSize = true;

            this.lblKorisnickoIme.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.lblKorisnickoIme.ForeColor =
                System.Drawing.Color.FromArgb(90, 90, 90);

            this.lblKorisnickoIme.Location =
                new System.Drawing.Point(100, 165);

            this.lblKorisnickoIme.Name =
                "lblKorisnickoIme";

            this.lblKorisnickoIme.Text =
                "Korisničko ime";

            // =========================================
            // KORISNIČKO IME - TEXTBOX
            // =========================================

            this.txtKorisnickoIme.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F);

            this.txtKorisnickoIme.Location =
                new System.Drawing.Point(100, 190);

            this.txtKorisnickoIme.Name =
                "txtKorisnickoIme";

            this.txtKorisnickoIme.Size =
                new System.Drawing.Size(340, 27);

            this.txtKorisnickoIme.TabIndex = 0;

            // =========================================
            // LOZINKA - LABEL
            // =========================================

            this.lblLozinka.AutoSize = true;

            this.lblLozinka.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.lblLozinka.ForeColor =
                System.Drawing.Color.FromArgb(90, 90, 90);

            this.lblLozinka.Location =
                new System.Drawing.Point(100, 245);

            this.lblLozinka.Name = "lblLozinka";
            this.lblLozinka.Text = "Lozinka";

            // =========================================
            // LOZINKA - TEXTBOX
            // =========================================

            this.txtLozinka.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F);

            this.txtLozinka.Location =
                new System.Drawing.Point(100, 270);

            this.txtLozinka.Name = "txtLozinka";

            this.txtLozinka.Size =
                new System.Drawing.Size(340, 27);

            this.txtLozinka.TabIndex = 1;

            this.txtLozinka.UseSystemPasswordChar = true;

            // =========================================
            // DUGME PRIJAVA
            // =========================================

            this.btnPrijava.BackColor =
                System.Drawing.Color.FromArgb(214, 51, 108);

            this.btnPrijava.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnPrijava.FlatAppearance.BorderSize = 0;

            this.btnPrijava.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnPrijava.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Bold);

            this.btnPrijava.ForeColor =
                System.Drawing.Color.White;

            this.btnPrijava.Location =
                new System.Drawing.Point(100, 325);

            this.btnPrijava.Name = "btnPrijava";

            this.btnPrijava.Size =
                new System.Drawing.Size(340, 42);

            this.btnPrijava.TabIndex = 2;

            this.btnPrijava.Text = "PRIJAVA";

            this.btnPrijava.UseVisualStyleBackColor = false;

            // =========================================
            // FORMA
            // =========================================

            this.AcceptButton = this.btnPrijava;

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(8F, 16F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.BackColor =
                System.Drawing.Color.FromArgb(255, 250, 252);

            this.ClientSize =
                new System.Drawing.Size(1200, 700);

            this.Controls.Add(this.pnlDesno);
            this.Controls.Add(this.pnlLevo);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;

            this.MaximizeBox = true;
            this.MinimizeBox = true;

            this.Name = "FormLogin";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text = "Cvećara - Prijava";

            this.pnlLevo.ResumeLayout(false);
            this.pnlLevo.PerformLayout();

            this.pnlDesno.ResumeLayout(false);
            this.pnlDesno.PerformLayout();

            this.ResumeLayout(false);
        }

        #endregion
    }
}
