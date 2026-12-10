namespace Cvecara_AP.Forms
{
    partial class FormLogin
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlLevo = new System.Windows.Forms.Panel();
            this.lblNaslov = new System.Windows.Forms.Label();
            this.lblPodnaslov = new System.Windows.Forms.Label();
            this.lblPrijava = new System.Windows.Forms.Label();
            this.lblUloga = new System.Windows.Forms.Label();
            this.cmbUloga = new System.Windows.Forms.ComboBox();
            this.lblKorisnickoIme = new System.Windows.Forms.Label();
            this.txtKorisnickoIme = new System.Windows.Forms.TextBox();
            this.lblLozinka = new System.Windows.Forms.Label();
            this.txtLozinka = new System.Windows.Forms.TextBox();
            this.btnPrijava = new System.Windows.Forms.Button();
            this.lblRegistracija = new System.Windows.Forms.Label();
            this.pnlLevo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLevo
            // 
            this.pnlLevo.BackColor = System.Drawing.Color.FromArgb(214, 51, 108);
            this.pnlLevo.Controls.Add(this.lblNaslov);
            this.pnlLevo.Controls.Add(this.lblPodnaslov);
            this.pnlLevo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLevo.Location = new System.Drawing.Point(0, 0);
            this.pnlLevo.Name = "pnlLevo";
            this.pnlLevo.Size = new System.Drawing.Size(380, 560);
            this.pnlLevo.TabIndex = 0;
            // 
            // lblNaslov
            // 
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.BackColor = System.Drawing.Color.Transparent;
            this.lblNaslov.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblNaslov.ForeColor = System.Drawing.Color.White;
            this.lblNaslov.Location = new System.Drawing.Point(80, 200);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Text = "Cvećara";
            // 
            // lblPodnaslov
            // 
            this.lblPodnaslov.AutoSize = true;
            this.lblPodnaslov.BackColor = System.Drawing.Color.Transparent;
            this.lblPodnaslov.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPodnaslov.ForeColor = System.Drawing.Color.White;
            this.lblPodnaslov.Location = new System.Drawing.Point(40, 280);
            this.lblPodnaslov.Name = "lblPodnaslov";
            this.lblPodnaslov.TabIndex = 1;
            this.lblPodnaslov.Text = "Najlepše cveće za svaku priliku";
            // 
            // lblPrijava
            // 
            this.lblPrijava.AutoSize = true;
            this.lblPrijava.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblPrijava.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblPrijava.Location = new System.Drawing.Point(470, 60);
            this.lblPrijava.Name = "lblPrijava";
            this.lblPrijava.TabIndex = 1;
            this.lblPrijava.Text = "Prijavite se";
            // 
            // lblUloga
            // 
            this.lblUloga.AutoSize = true;
            this.lblUloga.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUloga.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblUloga.Location = new System.Drawing.Point(470, 135);
            this.lblUloga.Name = "lblUloga";
            this.lblUloga.TabIndex = 2;
            this.lblUloga.Text = "Prijava kao";
            // 
            // cmbUloga
            // 
            this.cmbUloga.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUloga.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbUloga.FormattingEnabled = true;
            this.cmbUloga.Items.AddRange(new object[] { "Administrator", "Kupac" });
            this.cmbUloga.Location = new System.Drawing.Point(470, 160);
            this.cmbUloga.Name = "cmbUloga";
            this.cmbUloga.Size = new System.Drawing.Size(340, 29);
            this.cmbUloga.TabIndex = 3;
            // 
            // lblKorisnickoIme
            // 
            this.lblKorisnickoIme.AutoSize = true;
            this.lblKorisnickoIme.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKorisnickoIme.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblKorisnickoIme.Location = new System.Drawing.Point(470, 210);
            this.lblKorisnickoIme.Name = "lblKorisnickoIme";
            this.lblKorisnickoIme.TabIndex = 4;
            this.lblKorisnickoIme.Text = "Korisničko ime";
            // 
            // txtKorisnickoIme
            // 
            this.txtKorisnickoIme.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtKorisnickoIme.Location = new System.Drawing.Point(470, 235);
            this.txtKorisnickoIme.Name = "txtKorisnickoIme";
            this.txtKorisnickoIme.Size = new System.Drawing.Size(340, 29);
            this.txtKorisnickoIme.TabIndex = 5;
            // 
            // lblLozinka
            // 
            this.lblLozinka.AutoSize = true;
            this.lblLozinka.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLozinka.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblLozinka.Location = new System.Drawing.Point(470, 285);
            this.lblLozinka.Name = "lblLozinka";
            this.lblLozinka.TabIndex = 6;
            this.lblLozinka.Text = "Lozinka";
            // 
            // txtLozinka
            // 
            this.txtLozinka.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtLozinka.Location = new System.Drawing.Point(470, 310);
            this.txtLozinka.Name = "txtLozinka";
            this.txtLozinka.Size = new System.Drawing.Size(340, 29);
            this.txtLozinka.TabIndex = 7;
            this.txtLozinka.UseSystemPasswordChar = true;
            // 
            // btnPrijava
            // 
            this.btnPrijava.BackColor = System.Drawing.Color.FromArgb(214, 51, 108);
            this.btnPrijava.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrijava.FlatAppearance.BorderSize = 0;
            this.btnPrijava.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrijava.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPrijava.ForeColor = System.Drawing.Color.White;
            this.btnPrijava.Location = new System.Drawing.Point(470, 380);
            this.btnPrijava.Name = "btnPrijava";
            this.btnPrijava.Size = new System.Drawing.Size(340, 45);
            this.btnPrijava.TabIndex = 8;
            this.btnPrijava.Text = "PRIJAVA";
            this.btnPrijava.UseVisualStyleBackColor = false;
            // 
            // lblRegistracija
            // 
            this.lblRegistracija.AutoSize = true;
            this.lblRegistracija.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblRegistracija.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRegistracija.ForeColor = System.Drawing.Color.FromArgb(214, 51, 108);
            this.lblRegistracija.Location = new System.Drawing.Point(530, 445);
            this.lblRegistracija.Name = "lblRegistracija";
            this.lblRegistracija.TabIndex = 9;
            this.lblRegistracija.Text = "Nemate nalog? Registrujte se";
            // 
            // FormLogin
            // 
            this.AcceptButton = this.btnPrijava;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 250, 252);
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.lblRegistracija);
            this.Controls.Add(this.btnPrijava);
            this.Controls.Add(this.txtLozinka);
            this.Controls.Add(this.lblLozinka);
            this.Controls.Add(this.txtKorisnickoIme);
            this.Controls.Add(this.lblKorisnickoIme);
            this.Controls.Add(this.cmbUloga);
            this.Controls.Add(this.lblUloga);
            this.Controls.Add(this.lblPrijava);
            this.Controls.Add(this.pnlLevo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cvećara - Prijava";
            this.pnlLevo.ResumeLayout(false);
            this.pnlLevo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlLevo;
        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblPodnaslov;
        private System.Windows.Forms.Label lblPrijava;
        private System.Windows.Forms.Label lblUloga;
        private System.Windows.Forms.ComboBox cmbUloga;
        private System.Windows.Forms.Label lblKorisnickoIme;
        private System.Windows.Forms.TextBox txtKorisnickoIme;
        private System.Windows.Forms.Label lblLozinka;
        private System.Windows.Forms.TextBox txtLozinka;
        private System.Windows.Forms.Button btnPrijava;
        private System.Windows.Forms.Label lblRegistracija;
    }
}