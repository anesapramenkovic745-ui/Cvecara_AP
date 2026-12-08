namespace Cvecara_AP.Forms
{
    partial class FormKupac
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
            this.pnlMeni = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlLinijaMeni = new System.Windows.Forms.Panel();
            this.lblIkonaPonuda = new System.Windows.Forms.Label();
            this.lblIkonaPorudzbine = new System.Windows.Forms.Label();
            this.lblIkonaOdjava = new System.Windows.Forms.Label();
            this.btnPonuda = new System.Windows.Forms.Button();
            this.btnMojePorudzbine = new System.Windows.Forms.Button();
            this.btnOdjava = new System.Windows.Forms.Button();
            this.pnlSadrzaj = new System.Windows.Forms.Panel();
            this.lblDobrodosli = new System.Windows.Forms.Label();
            this.lblOpis = new System.Windows.Forms.Label();
            this.pnlRazdelnik = new System.Windows.Forms.Panel();
            this.pnlKarticaPonuda = new System.Windows.Forms.Panel();
            this.lblKarticaPonudaNaslov = new System.Windows.Forms.Label();
            this.lblKarticaPonudaOpis = new System.Windows.Forms.Label();
            this.btnKarticaPonuda = new System.Windows.Forms.Button();
            this.pnlKarticaPorudzbine = new System.Windows.Forms.Panel();
            this.lblKarticaPorudzbineNaslov = new System.Windows.Forms.Label();
            this.lblKarticaPorudzbineOpis = new System.Windows.Forms.Label();
            this.btnKarticaPorudzbine = new System.Windows.Forms.Button();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlMeni.SuspendLayout();
            this.pnlSadrzaj.SuspendLayout();
            this.pnlKarticaPonuda.SuspendLayout();
            this.pnlKarticaPorudzbine.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMeni
            // 
            this.pnlMeni.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.pnlMeni.Controls.Add(this.lblIkonaOdjava);
            this.pnlMeni.Controls.Add(this.lblIkonaPorudzbine);
            this.pnlMeni.Controls.Add(this.lblIkonaPonuda);
            this.pnlMeni.Controls.Add(this.btnOdjava);
            this.pnlMeni.Controls.Add(this.btnMojePorudzbine);
            this.pnlMeni.Controls.Add(this.btnPonuda);
            this.pnlMeni.Controls.Add(this.pnlLinijaMeni);
            this.pnlMeni.Controls.Add(this.lblLogo);
            this.pnlMeni.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMeni.Location = new System.Drawing.Point(0, 0);
            this.pnlMeni.Name = "pnlMeni";
            this.pnlMeni.Size = new System.Drawing.Size(250, 650);
            this.pnlMeni.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.Font = new System.Drawing.Font("Georgia", 22F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(40, 40);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "Cvećara";
            // 
            // pnlLinijaMeni
            // 
            this.pnlLinijaMeni.BackColor = System.Drawing.Color.FromArgb(214, 120, 156);
            this.pnlLinijaMeni.Location = new System.Drawing.Point(25, 100);
            this.pnlLinijaMeni.Name = "pnlLinijaMeni";
            this.pnlLinijaMeni.Size = new System.Drawing.Size(200, 1);
            this.pnlLinijaMeni.TabIndex = 1;
            // 
            // btnPonuda  (aktivna stavka, svetlija)
            // 
            this.btnPonuda.BackColor = System.Drawing.Color.FromArgb(200, 80, 128);
            this.btnPonuda.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPonuda.FlatAppearance.BorderSize = 0;
            this.btnPonuda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPonuda.Font = new System.Drawing.Font("Georgia", 11F);
            this.btnPonuda.ForeColor = System.Drawing.Color.White;
            this.btnPonuda.Location = new System.Drawing.Point(15, 125);
            this.btnPonuda.Name = "btnPonuda";
            this.btnPonuda.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnPonuda.Size = new System.Drawing.Size(220, 50);
            this.btnPonuda.TabIndex = 2;
            this.btnPonuda.Text = "Ponuda cveća";
            this.btnPonuda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPonuda.UseVisualStyleBackColor = false;
            // 
            // btnMojePorudzbine
            // 
            this.btnMojePorudzbine.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnMojePorudzbine.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMojePorudzbine.FlatAppearance.BorderSize = 0;
            this.btnMojePorudzbine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMojePorudzbine.Font = new System.Drawing.Font("Georgia", 11F);
            this.btnMojePorudzbine.ForeColor = System.Drawing.Color.White;
            this.btnMojePorudzbine.Location = new System.Drawing.Point(15, 185);
            this.btnMojePorudzbine.Name = "btnMojePorudzbine";
            this.btnMojePorudzbine.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnMojePorudzbine.Size = new System.Drawing.Size(220, 50);
            this.btnMojePorudzbine.TabIndex = 3;
            this.btnMojePorudzbine.Text = "Moje porudžbine";
            this.btnMojePorudzbine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMojePorudzbine.UseVisualStyleBackColor = false;
            // 
            // btnOdjava
            // 
            this.btnOdjava.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnOdjava.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdjava.FlatAppearance.BorderSize = 0;
            this.btnOdjava.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdjava.Font = new System.Drawing.Font("Georgia", 11F);
            this.btnOdjava.ForeColor = System.Drawing.Color.White;
            this.btnOdjava.Location = new System.Drawing.Point(15, 575);
            this.btnOdjava.Name = "btnOdjava";
            this.btnOdjava.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnOdjava.Size = new System.Drawing.Size(220, 50);
            this.btnOdjava.TabIndex = 4;
            this.btnOdjava.Text = "Odjava";
            this.btnOdjava.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOdjava.UseVisualStyleBackColor = false;
            // 
            // lblIkonaPonuda
            // 
            this.lblIkonaPonuda.BackColor = System.Drawing.Color.FromArgb(200, 80, 128);
            this.lblIkonaPonuda.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblIkonaPonuda.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14F);
            this.lblIkonaPonuda.ForeColor = System.Drawing.Color.White;
            this.lblIkonaPonuda.Location = new System.Drawing.Point(25, 135);
            this.lblIkonaPonuda.Name = "lblIkonaPonuda";
            this.lblIkonaPonuda.Size = new System.Drawing.Size(30, 30);
            this.lblIkonaPonuda.TabIndex = 5;
            this.lblIkonaPonuda.Text = "\uE80F";
            this.lblIkonaPonuda.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIkonaPonuda.BringToFront();
            // 
            // lblIkonaPorudzbine
            // 
            this.lblIkonaPorudzbine.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblIkonaPorudzbine.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblIkonaPorudzbine.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14F);
            this.lblIkonaPorudzbine.ForeColor = System.Drawing.Color.White;
            this.lblIkonaPorudzbine.Location = new System.Drawing.Point(25, 195);
            this.lblIkonaPorudzbine.Name = "lblIkonaPorudzbine";
            this.lblIkonaPorudzbine.Size = new System.Drawing.Size(30, 30);
            this.lblIkonaPorudzbine.TabIndex = 6;
            this.lblIkonaPorudzbine.Text = "\uE7BF";
            this.lblIkonaPorudzbine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIkonaOdjava
            // 
            this.lblIkonaOdjava.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblIkonaOdjava.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblIkonaOdjava.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14F);
            this.lblIkonaOdjava.ForeColor = System.Drawing.Color.White;
            this.lblIkonaOdjava.Location = new System.Drawing.Point(25, 585);
            this.lblIkonaOdjava.Name = "lblIkonaOdjava";
            this.lblIkonaOdjava.Size = new System.Drawing.Size(30, 30);
            this.lblIkonaOdjava.TabIndex = 7;
            this.lblIkonaOdjava.Text = "\uE7E8";
            this.lblIkonaOdjava.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlSadrzaj
            // 
            this.pnlSadrzaj.BackColor = System.Drawing.Color.FromArgb(253, 240, 245);
            this.pnlSadrzaj.Controls.Add(this.lblFooter);
            this.pnlSadrzaj.Controls.Add(this.pnlKarticaPorudzbine);
            this.pnlSadrzaj.Controls.Add(this.pnlKarticaPonuda);
            this.pnlSadrzaj.Controls.Add(this.pnlRazdelnik);
            this.pnlSadrzaj.Controls.Add(this.lblOpis);
            this.pnlSadrzaj.Controls.Add(this.lblDobrodosli);
            this.pnlSadrzaj.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSadrzaj.Location = new System.Drawing.Point(250, 0);
            this.pnlSadrzaj.Name = "pnlSadrzaj";
            this.pnlSadrzaj.Size = new System.Drawing.Size(950, 650);
            this.pnlSadrzaj.TabIndex = 1;
            // 
            // lblDobrodosli
            // 
            this.lblDobrodosli.AutoSize = true;
            this.lblDobrodosli.Font = new System.Drawing.Font("Georgia", 26F, System.Drawing.FontStyle.Bold);
            this.lblDobrodosli.ForeColor = System.Drawing.Color.FromArgb(60, 40, 50);
            this.lblDobrodosli.Location = new System.Drawing.Point(44, 40);
            this.lblDobrodosli.Name = "lblDobrodosli";
            this.lblDobrodosli.TabIndex = 0;
            this.lblDobrodosli.Text = "Dobrodošli!";
            // 
            // lblOpis
            // 
            this.lblOpis.AutoSize = true;
            this.lblOpis.Font = new System.Drawing.Font("Georgia", 12F);
            this.lblOpis.ForeColor = System.Drawing.Color.FromArgb(100, 80, 90);
            this.lblOpis.Location = new System.Drawing.Point(48, 105);
            this.lblOpis.Name = "lblOpis";
            this.lblOpis.TabIndex = 1;
            this.lblOpis.Text = "Izaberite cveće za svaku priliku ili pogledajte svoje porudžbine.";
            // 
            // pnlRazdelnik
            // 
            this.pnlRazdelnik.BackColor = System.Drawing.Color.FromArgb(225, 160, 185);
            this.pnlRazdelnik.Location = new System.Drawing.Point(48, 150);
            this.pnlRazdelnik.Name = "pnlRazdelnik";
            this.pnlRazdelnik.Size = new System.Drawing.Size(850, 1);
            this.pnlRazdelnik.TabIndex = 2;
            // 
            // pnlKarticaPonuda
            // 
            this.pnlKarticaPonuda.BackColor = System.Drawing.Color.White;
            this.pnlKarticaPonuda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKarticaPonuda.Controls.Add(this.btnKarticaPonuda);
            this.pnlKarticaPonuda.Controls.Add(this.lblKarticaPonudaOpis);
            this.pnlKarticaPonuda.Controls.Add(this.lblKarticaPonudaNaslov);
            this.pnlKarticaPonuda.Location = new System.Drawing.Point(48, 190);
            this.pnlKarticaPonuda.Name = "pnlKarticaPonuda";
            this.pnlKarticaPonuda.Size = new System.Drawing.Size(410, 300);
            this.pnlKarticaPonuda.TabIndex = 3;
            // 
            // lblKarticaPonudaNaslov
            // 
            this.lblKarticaPonudaNaslov.AutoSize = true;
            this.lblKarticaPonudaNaslov.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.lblKarticaPonudaNaslov.ForeColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblKarticaPonudaNaslov.Location = new System.Drawing.Point(26, 28);
            this.lblKarticaPonudaNaslov.Name = "lblKarticaPonudaNaslov";
            this.lblKarticaPonudaNaslov.TabIndex = 0;
            this.lblKarticaPonudaNaslov.Text = "Ponuda cveća";
            // 
            // lblKarticaPonudaOpis
            // 
            this.lblKarticaPonudaOpis.Font = new System.Drawing.Font("Georgia", 11F);
            this.lblKarticaPonudaOpis.ForeColor = System.Drawing.Color.FromArgb(80, 60, 70);
            this.lblKarticaPonudaOpis.Location = new System.Drawing.Point(28, 85);
            this.lblKarticaPonudaOpis.Name = "lblKarticaPonudaOpis";
            this.lblKarticaPonudaOpis.Size = new System.Drawing.Size(350, 90);
            this.lblKarticaPonudaOpis.TabIndex = 1;
            this.lblKarticaPonudaOpis.Text = "Pretražite cveće po nazivu, boji, ceni i tipu, dodajte ga u korpu i kupite.";
            // 
            // btnKarticaPonuda
            // 
            this.btnKarticaPonuda.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnKarticaPonuda.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKarticaPonuda.FlatAppearance.BorderSize = 0;
            this.btnKarticaPonuda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKarticaPonuda.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold);
            this.btnKarticaPonuda.ForeColor = System.Drawing.Color.White;
            this.btnKarticaPonuda.Location = new System.Drawing.Point(28, 215);
            this.btnKarticaPonuda.Name = "btnKarticaPonuda";
            this.btnKarticaPonuda.Size = new System.Drawing.Size(350, 50);
            this.btnKarticaPonuda.TabIndex = 2;
            this.btnKarticaPonuda.Text = "Pogledaj ponudu";
            this.btnKarticaPonuda.UseVisualStyleBackColor = false;
            // 
            // pnlKarticaPorudzbine
            // 
            this.pnlKarticaPorudzbine.BackColor = System.Drawing.Color.White;
            this.pnlKarticaPorudzbine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKarticaPorudzbine.Controls.Add(this.btnKarticaPorudzbine);
            this.pnlKarticaPorudzbine.Controls.Add(this.lblKarticaPorudzbineOpis);
            this.pnlKarticaPorudzbine.Controls.Add(this.lblKarticaPorudzbineNaslov);
            this.pnlKarticaPorudzbine.Location = new System.Drawing.Point(488, 190);
            this.pnlKarticaPorudzbine.Name = "pnlKarticaPorudzbine";
            this.pnlKarticaPorudzbine.Size = new System.Drawing.Size(410, 300);
            this.pnlKarticaPorudzbine.TabIndex = 4;
            // 
            // lblKarticaPorudzbineNaslov
            // 
            this.lblKarticaPorudzbineNaslov.AutoSize = true;
            this.lblKarticaPorudzbineNaslov.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.lblKarticaPorudzbineNaslov.ForeColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblKarticaPorudzbineNaslov.Location = new System.Drawing.Point(26, 28);
            this.lblKarticaPorudzbineNaslov.Name = "lblKarticaPorudzbineNaslov";
            this.lblKarticaPorudzbineNaslov.TabIndex = 0;
            this.lblKarticaPorudzbineNaslov.Text = "Moje porudžbine";
            // 
            // lblKarticaPorudzbineOpis
            // 
            this.lblKarticaPorudzbineOpis.Font = new System.Drawing.Font("Georgia", 11F);
            this.lblKarticaPorudzbineOpis.ForeColor = System.Drawing.Color.FromArgb(80, 60, 70);
            this.lblKarticaPorudzbineOpis.Location = new System.Drawing.Point(28, 85);
            this.lblKarticaPorudzbineOpis.Name = "lblKarticaPorudzbineOpis";
            this.lblKarticaPorudzbineOpis.Size = new System.Drawing.Size(350, 90);
            this.lblKarticaPorudzbineOpis.TabIndex = 1;
            this.lblKarticaPorudzbineOpis.Text = "Pogledajte sve svoje porudžbine i detalje kupljenog cveća.";
            // 
            // btnKarticaPorudzbine
            // 
            this.btnKarticaPorudzbine.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnKarticaPorudzbine.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKarticaPorudzbine.FlatAppearance.BorderSize = 0;
            this.btnKarticaPorudzbine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKarticaPorudzbine.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold);
            this.btnKarticaPorudzbine.ForeColor = System.Drawing.Color.White;
            this.btnKarticaPorudzbine.Location = new System.Drawing.Point(28, 215);
            this.btnKarticaPorudzbine.Name = "btnKarticaPorudzbine";
            this.btnKarticaPorudzbine.Size = new System.Drawing.Size(350, 50);
            this.btnKarticaPorudzbine.TabIndex = 2;
            this.btnKarticaPorudzbine.Text = "Pogledaj porudžbine";
            this.btnKarticaPorudzbine.UseVisualStyleBackColor = false;
            // 
            // lblFooter
            // 
            this.lblFooter.AutoSize = true;
            this.lblFooter.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Italic);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblFooter.Location = new System.Drawing.Point(48, 560);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.TabIndex = 5;
            this.lblFooter.Text = "Najlepše cveće za svaku priliku";
            // 
            // FormKupac
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 650);
            this.Controls.Add(this.pnlSadrzaj);
            this.Controls.Add(this.pnlMeni);
            this.Name = "FormKupac";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cvećara - Kupac";
            this.pnlMeni.ResumeLayout(false);
            this.pnlMeni.PerformLayout();
            this.pnlSadrzaj.ResumeLayout(false);
            this.pnlSadrzaj.PerformLayout();
            this.pnlKarticaPonuda.ResumeLayout(false);
            this.pnlKarticaPonuda.PerformLayout();
            this.pnlKarticaPorudzbine.ResumeLayout(false);
            this.pnlKarticaPorudzbine.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMeni;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel pnlLinijaMeni;
        private System.Windows.Forms.Label lblIkonaPonuda;
        private System.Windows.Forms.Label lblIkonaPorudzbine;
        private System.Windows.Forms.Label lblIkonaOdjava;
        private System.Windows.Forms.Button btnPonuda;
        private System.Windows.Forms.Button btnMojePorudzbine;
        private System.Windows.Forms.Button btnOdjava;
        private System.Windows.Forms.Panel pnlSadrzaj;
        private System.Windows.Forms.Label lblDobrodosli;
        private System.Windows.Forms.Label lblOpis;
        private System.Windows.Forms.Panel pnlRazdelnik;
        private System.Windows.Forms.Panel pnlKarticaPonuda;
        private System.Windows.Forms.Label lblKarticaPonudaNaslov;
        private System.Windows.Forms.Label lblKarticaPonudaOpis;
        private System.Windows.Forms.Button btnKarticaPonuda;
        private System.Windows.Forms.Panel pnlKarticaPorudzbine;
        private System.Windows.Forms.Label lblKarticaPorudzbineNaslov;
        private System.Windows.Forms.Label lblKarticaPorudzbineOpis;
        private System.Windows.Forms.Button btnKarticaPorudzbine;
        private System.Windows.Forms.Label lblFooter;
    }
}