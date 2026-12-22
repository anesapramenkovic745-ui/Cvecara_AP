
namespace Cvecara_AP.Forms
{
    partial class FormRadnik
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlMeni;
        private System.Windows.Forms.Panel pnlSadrzaj;

        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblIkonaKupci;
        private System.Windows.Forms.Label lblIkonaNovaPorudzbina;
        private System.Windows.Forms.Label lblIkonaPorudzbine;
        private System.Windows.Forms.Label lblIkonaIzvestaj;
        private System.Windows.Forms.Label lblIkonaOdjava;

        private System.Windows.Forms.Button btnKupci;
        private System.Windows.Forms.Button btnNovaPorudzbina;
        private System.Windows.Forms.Button btnPorudzbine;
        private System.Windows.Forms.Button btnIzvestaj;
        private System.Windows.Forms.Button btnOdjava;

        private System.Windows.Forms.Label lblDobrodosli;
        private System.Windows.Forms.Label lblOpis;
        private System.Windows.Forms.Panel pnlRazdelnik;

        private System.Windows.Forms.Panel pnlStatKupci;
        private System.Windows.Forms.Panel pnlStatCvece;
        private System.Windows.Forms.Panel pnlStatPorudzbine;

        private System.Windows.Forms.Label lblBrojKupci;
        private System.Windows.Forms.Label lblNazivKupci;
        private System.Windows.Forms.Label lblBrojCvece;
        private System.Windows.Forms.Label lblNazivCvece;
        private System.Windows.Forms.Label lblBrojPorudzbine;
        private System.Windows.Forms.Label lblNazivPorudzbine;

        private System.Windows.Forms.Label lblNaslovPromet;
        private System.Windows.Forms.Label lblNaslovPorudzbine;
        private System.Windows.Forms.Label lblNaslovKalendar;
        private System.Windows.Forms.Label lblNaslovPoslednje;
        private System.Windows.Forms.Label lblNaslovZalihe;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartPromet;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPorudzbine;

        private System.Windows.Forms.Panel pnlKalendar;
        private System.Windows.Forms.MonthCalendar kalendar;
        private System.Windows.Forms.Label lblBrojIsporukaDatum;

        private System.Windows.Forms.DataGridView dgvPoslednje;
        private System.Windows.Forms.DataGridView dgvZalihe;

        private System.Windows.Forms.Label lblFooter;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMeni = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();

            this.lblIkonaKupci = new System.Windows.Forms.Label();
            this.lblIkonaNovaPorudzbina = new System.Windows.Forms.Label();
            this.lblIkonaPorudzbine = new System.Windows.Forms.Label();
            this.lblIkonaIzvestaj = new System.Windows.Forms.Label();
            this.lblIkonaOdjava = new System.Windows.Forms.Label();

            this.btnKupci = new System.Windows.Forms.Button();
            this.btnNovaPorudzbina = new System.Windows.Forms.Button();
            this.btnPorudzbine = new System.Windows.Forms.Button();
            this.btnIzvestaj = new System.Windows.Forms.Button();
            this.btnOdjava = new System.Windows.Forms.Button();

            this.pnlSadrzaj = new System.Windows.Forms.Panel();

            this.lblDobrodosli = new System.Windows.Forms.Label();
            this.lblOpis = new System.Windows.Forms.Label();
            this.pnlRazdelnik = new System.Windows.Forms.Panel();

            this.pnlStatKupci = new System.Windows.Forms.Panel();
            this.lblBrojKupci = new System.Windows.Forms.Label();
            this.lblNazivKupci = new System.Windows.Forms.Label();

            this.pnlStatCvece = new System.Windows.Forms.Panel();
            this.lblBrojCvece = new System.Windows.Forms.Label();
            this.lblNazivCvece = new System.Windows.Forms.Label();

            this.pnlStatPorudzbine = new System.Windows.Forms.Panel();
            this.lblBrojPorudzbine = new System.Windows.Forms.Label();
            this.lblNazivPorudzbine = new System.Windows.Forms.Label();

            this.lblNaslovPromet = new System.Windows.Forms.Label();
            this.lblNaslovPorudzbine = new System.Windows.Forms.Label();
            this.lblNaslovKalendar = new System.Windows.Forms.Label();
            this.lblNaslovPoslednje = new System.Windows.Forms.Label();
            this.lblNaslovZalihe = new System.Windows.Forms.Label();

            this.chartPromet = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartPorudzbine = new System.Windows.Forms.DataVisualization.Charting.Chart();

            this.pnlKalendar = new System.Windows.Forms.Panel();
            this.kalendar = new System.Windows.Forms.MonthCalendar();
            this.lblBrojIsporukaDatum = new System.Windows.Forms.Label();

            this.dgvPoslednje = new System.Windows.Forms.DataGridView();
            this.dgvZalihe = new System.Windows.Forms.DataGridView();

            this.lblFooter = new System.Windows.Forms.Label();

            this.pnlMeni.SuspendLayout();
            this.pnlSadrzaj.SuspendLayout();

            this.pnlStatKupci.SuspendLayout();
            this.pnlStatCvece.SuspendLayout();
            this.pnlStatPorudzbine.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.chartPromet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPorudzbine)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(this.dgvPoslednje)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZalihe)).BeginInit();

            this.pnlKalendar.SuspendLayout();
            this.SuspendLayout();

            // MENI

            this.pnlMeni.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.pnlMeni.Controls.Add(this.lblLogo);

            this.pnlMeni.Controls.Add(this.lblIkonaKupci);
            this.pnlMeni.Controls.Add(this.btnKupci);

            this.pnlMeni.Controls.Add(this.lblIkonaNovaPorudzbina);
            this.pnlMeni.Controls.Add(this.btnNovaPorudzbina);

            this.pnlMeni.Controls.Add(this.lblIkonaPorudzbine);
            this.pnlMeni.Controls.Add(this.btnPorudzbine);

            this.pnlMeni.Controls.Add(this.lblIkonaIzvestaj);
            this.pnlMeni.Controls.Add(this.btnIzvestaj);

            this.pnlMeni.Controls.Add(this.lblIkonaOdjava);
            this.pnlMeni.Controls.Add(this.btnOdjava);

            this.pnlMeni.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMeni.Location = new System.Drawing.Point(0, 0);
            this.pnlMeni.Name = "pnlMeni";
            this.pnlMeni.Size = new System.Drawing.Size(250, 650);
            this.pnlMeni.TabIndex = 0;

            // LOGO

            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font(
                "Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(40, 40);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(150, 41);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "Cvećara";

            // IKONICE

            this.lblIkonaKupci.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblIkonaKupci.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14F);
            this.lblIkonaKupci.ForeColor = System.Drawing.Color.White;
            this.lblIkonaKupci.Location = new System.Drawing.Point(25, 125);
            this.lblIkonaKupci.Name = "lblIkonaKupci";
            this.lblIkonaKupci.Size = new System.Drawing.Size(30, 30);
            this.lblIkonaKupci.TabIndex = 1;
            this.lblIkonaKupci.Text = "\uE716";
            this.lblIkonaKupci.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIkonaKupci.Cursor = System.Windows.Forms.Cursors.Hand;

            this.lblIkonaNovaPorudzbina.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblIkonaNovaPorudzbina.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14F);
            this.lblIkonaNovaPorudzbina.ForeColor = System.Drawing.Color.White;
            this.lblIkonaNovaPorudzbina.Location = new System.Drawing.Point(25, 185);
            this.lblIkonaNovaPorudzbina.Name = "lblIkonaNovaPorudzbina";
            this.lblIkonaNovaPorudzbina.Size = new System.Drawing.Size(30, 30);
            this.lblIkonaNovaPorudzbina.TabIndex = 3;
            this.lblIkonaNovaPorudzbina.Text = "\uE734";
            this.lblIkonaNovaPorudzbina.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIkonaNovaPorudzbina.Cursor = System.Windows.Forms.Cursors.Hand;

            this.lblIkonaPorudzbine.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblIkonaPorudzbine.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14F);
            this.lblIkonaPorudzbine.ForeColor = System.Drawing.Color.White;
            this.lblIkonaPorudzbine.Location = new System.Drawing.Point(25, 245);
            this.lblIkonaPorudzbine.Name = "lblIkonaPorudzbine";
            this.lblIkonaPorudzbine.Size = new System.Drawing.Size(30, 30);
            this.lblIkonaPorudzbine.TabIndex = 5;
            this.lblIkonaPorudzbine.Text = "\uE7BF";
            this.lblIkonaPorudzbine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIkonaPorudzbine.Cursor = System.Windows.Forms.Cursors.Hand;

            this.lblIkonaIzvestaj.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblIkonaIzvestaj.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14F);
            this.lblIkonaIzvestaj.ForeColor = System.Drawing.Color.White;
            this.lblIkonaIzvestaj.Location = new System.Drawing.Point(25, 305);
            this.lblIkonaIzvestaj.Name = "lblIkonaIzvestaj";
            this.lblIkonaIzvestaj.Size = new System.Drawing.Size(30, 30);
            this.lblIkonaIzvestaj.TabIndex = 7;
            this.lblIkonaIzvestaj.Text = "\uE9D9";
            this.lblIkonaIzvestaj.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIkonaIzvestaj.Cursor = System.Windows.Forms.Cursors.Hand;

            this.lblIkonaOdjava.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblIkonaOdjava.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14F);
            this.lblIkonaOdjava.ForeColor = System.Drawing.Color.White;
            this.lblIkonaOdjava.Location = new System.Drawing.Point(25, 575);
            this.lblIkonaOdjava.Name = "lblIkonaOdjava";
            this.lblIkonaOdjava.Size = new System.Drawing.Size(30, 30);
            this.lblIkonaOdjava.TabIndex = 9;
            this.lblIkonaOdjava.Text = "\uE7E8";
            this.lblIkonaOdjava.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIkonaOdjava.Cursor = System.Windows.Forms.Cursors.Hand;

            // DUGMAD

            this.btnKupci.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnKupci.FlatAppearance.BorderSize = 0;
            this.btnKupci.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(145, 30, 76);
            this.btnKupci.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKupci.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnKupci.ForeColor = System.Drawing.Color.White;
            this.btnKupci.Location = new System.Drawing.Point(65, 120);
            this.btnKupci.Name = "btnKupci";
            this.btnKupci.Size = new System.Drawing.Size(165, 40);
            this.btnKupci.TabIndex = 2;
            this.btnKupci.Text = "Kupci";
            this.btnKupci.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKupci.UseVisualStyleBackColor = false;

            this.btnNovaPorudzbina.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnNovaPorudzbina.FlatAppearance.BorderSize = 0;
            this.btnNovaPorudzbina.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(145, 30, 76);
            this.btnNovaPorudzbina.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovaPorudzbina.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnNovaPorudzbina.ForeColor = System.Drawing.Color.White;
            this.btnNovaPorudzbina.Location = new System.Drawing.Point(65, 180);
            this.btnNovaPorudzbina.Name = "btnNovaPorudzbina";
            this.btnNovaPorudzbina.Size = new System.Drawing.Size(165, 40);
            this.btnNovaPorudzbina.TabIndex = 4;
            this.btnNovaPorudzbina.Text = "Nova porudžbina";
            this.btnNovaPorudzbina.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNovaPorudzbina.UseVisualStyleBackColor = false;

            this.btnPorudzbine.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnPorudzbine.FlatAppearance.BorderSize = 0;
            this.btnPorudzbine.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(145, 30, 76);
            this.btnPorudzbine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPorudzbine.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnPorudzbine.ForeColor = System.Drawing.Color.White;
            this.btnPorudzbine.Location = new System.Drawing.Point(65, 240);
            this.btnPorudzbine.Name = "btnPorudzbine";
            this.btnPorudzbine.Size = new System.Drawing.Size(165, 40);
            this.btnPorudzbine.TabIndex = 6;
            this.btnPorudzbine.Text = "Porudžbine";
            this.btnPorudzbine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPorudzbine.UseVisualStyleBackColor = false;

            this.btnIzvestaj.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnIzvestaj.FlatAppearance.BorderSize = 0;
            this.btnIzvestaj.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(145, 30, 76);
            this.btnIzvestaj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIzvestaj.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnIzvestaj.ForeColor = System.Drawing.Color.White;
            this.btnIzvestaj.Location = new System.Drawing.Point(65, 300);
            this.btnIzvestaj.Name = "btnIzvestaj";
            this.btnIzvestaj.Size = new System.Drawing.Size(165, 40);
            this.btnIzvestaj.TabIndex = 8;
            this.btnIzvestaj.Text = "Izveštaj";
            this.btnIzvestaj.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIzvestaj.UseVisualStyleBackColor = false;

            this.btnOdjava.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnOdjava.FlatAppearance.BorderSize = 0;
            this.btnOdjava.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(145, 30, 76);
            this.btnOdjava.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdjava.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnOdjava.ForeColor = System.Drawing.Color.White;
            this.btnOdjava.Location = new System.Drawing.Point(65, 570);
            this.btnOdjava.Name = "btnOdjava";
            this.btnOdjava.Size = new System.Drawing.Size(165, 40);
            this.btnOdjava.TabIndex = 10;
            this.btnOdjava.Text = "Odjava";
            this.btnOdjava.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOdjava.UseVisualStyleBackColor = false;

            // GLAVNI PANEL

            this.pnlSadrzaj.AutoScroll = true;
            this.pnlSadrzaj.AutoScrollMinSize = new System.Drawing.Size(0, 790);
            this.pnlSadrzaj.BackColor = System.Drawing.Color.FromArgb(253, 240, 245);

            this.pnlSadrzaj.Controls.Add(this.lblDobrodosli);
            this.pnlSadrzaj.Controls.Add(this.lblOpis);
            this.pnlSadrzaj.Controls.Add(this.pnlRazdelnik);

            this.pnlSadrzaj.Controls.Add(this.pnlStatKupci);
            this.pnlSadrzaj.Controls.Add(this.pnlStatCvece);
            this.pnlSadrzaj.Controls.Add(this.pnlStatPorudzbine);

            this.pnlSadrzaj.Controls.Add(this.lblNaslovPromet);
            this.pnlSadrzaj.Controls.Add(this.lblNaslovPorudzbine);
            this.pnlSadrzaj.Controls.Add(this.lblNaslovKalendar);

            this.pnlSadrzaj.Controls.Add(this.chartPromet);
            this.pnlSadrzaj.Controls.Add(this.chartPorudzbine);
            this.pnlSadrzaj.Controls.Add(this.pnlKalendar);

            this.pnlSadrzaj.Controls.Add(this.lblNaslovPoslednje);
            this.pnlSadrzaj.Controls.Add(this.lblNaslovZalihe);

            this.pnlSadrzaj.Controls.Add(this.dgvPoslednje);
            this.pnlSadrzaj.Controls.Add(this.dgvZalihe);

            this.pnlSadrzaj.Controls.Add(this.lblFooter);

            this.pnlSadrzaj.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSadrzaj.Location = new System.Drawing.Point(250, 0);
            this.pnlSadrzaj.Name = "pnlSadrzaj";
            this.pnlSadrzaj.Size = new System.Drawing.Size(950, 650);
            this.pnlSadrzaj.TabIndex = 1;

            // NASLOV

            this.lblDobrodosli.AutoSize = true;
            this.lblDobrodosli.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblDobrodosli.ForeColor = System.Drawing.Color.FromArgb(100, 35, 65);
            this.lblDobrodosli.Location = new System.Drawing.Point(48, 25);
            this.lblDobrodosli.Name = "lblDobrodosli";
            this.lblDobrodosli.Size = new System.Drawing.Size(350, 41);
            this.lblDobrodosli.TabIndex = 0;
            this.lblDobrodosli.Text = "Dobrodošli, radniče!";

            this.lblOpis.AutoSize = true;
            this.lblOpis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOpis.ForeColor = System.Drawing.Color.FromArgb(120, 90, 105);
            this.lblOpis.Location = new System.Drawing.Point(48, 85);
            this.lblOpis.Name = "lblOpis";
            this.lblOpis.Size = new System.Drawing.Size(350, 19);
            this.lblOpis.TabIndex = 1;
            this.lblOpis.Text = "Pregled poslovanja, porudžbina i isporuka.";

            this.pnlRazdelnik.BackColor = System.Drawing.Color.FromArgb(230, 190, 205);
            this.pnlRazdelnik.Location = new System.Drawing.Point(48, 125);
            this.pnlRazdelnik.Name = "pnlRazdelnik";
            this.pnlRazdelnik.Size = new System.Drawing.Size(850, 2);
            this.pnlRazdelnik.TabIndex = 2;

            // KARTICA KUPCI

            this.pnlStatKupci.BackColor = System.Drawing.Color.White;
            this.pnlStatKupci.Controls.Add(this.lblBrojKupci);
            this.pnlStatKupci.Controls.Add(this.lblNazivKupci);
            this.pnlStatKupci.Location = new System.Drawing.Point(48, 155);
            this.pnlStatKupci.Name = "pnlStatKupci";
            this.pnlStatKupci.Size = new System.Drawing.Size(265, 105);
            this.pnlStatKupci.TabIndex = 3;

            this.lblBrojKupci.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblBrojKupci.ForeColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblBrojKupci.Location = new System.Drawing.Point(20, 5);
            this.lblBrojKupci.Name = "lblBrojKupci";
            this.lblBrojKupci.Size = new System.Drawing.Size(225, 55);
            this.lblBrojKupci.TabIndex = 0;
            this.lblBrojKupci.Text = "0";
            this.lblBrojKupci.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblNazivKupci.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNazivKupci.ForeColor = System.Drawing.Color.FromArgb(100, 65, 80);
            this.lblNazivKupci.Location = new System.Drawing.Point(22, 65);
            this.lblNazivKupci.Name = "lblNazivKupci";
            this.lblNazivKupci.Size = new System.Drawing.Size(220, 25);
            this.lblNazivKupci.TabIndex = 1;
            this.lblNazivKupci.Text = "Kupaca";
            this.lblNazivKupci.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // KARTICA CVEĆE

            this.pnlStatCvece.BackColor = System.Drawing.Color.White;
            this.pnlStatCvece.Controls.Add(this.lblBrojCvece);
            this.pnlStatCvece.Controls.Add(this.lblNazivCvece);
            this.pnlStatCvece.Location = new System.Drawing.Point(343, 155);
            this.pnlStatCvece.Name = "pnlStatCvece";
            this.pnlStatCvece.Size = new System.Drawing.Size(265, 105);
            this.pnlStatCvece.TabIndex = 4;

            this.lblBrojCvece.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblBrojCvece.ForeColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblBrojCvece.Location = new System.Drawing.Point(20, 5);
            this.lblBrojCvece.Name = "lblBrojCvece";
            this.lblBrojCvece.Size = new System.Drawing.Size(225, 55);
            this.lblBrojCvece.TabIndex = 0;
            this.lblBrojCvece.Text = "0";
            this.lblBrojCvece.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblNazivCvece.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNazivCvece.ForeColor = System.Drawing.Color.FromArgb(100, 65, 80);
            this.lblNazivCvece.Location = new System.Drawing.Point(22, 65);
            this.lblNazivCvece.Name = "lblNazivCvece";
            this.lblNazivCvece.Size = new System.Drawing.Size(220, 25);
            this.lblNazivCvece.TabIndex = 1;
            this.lblNazivCvece.Text = "Vrsta cveća";
            this.lblNazivCvece.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // KARTICA PORUDŽBINE

            this.pnlStatPorudzbine.BackColor = System.Drawing.Color.White;
            this.pnlStatPorudzbine.Controls.Add(this.lblBrojPorudzbine);
            this.pnlStatPorudzbine.Controls.Add(this.lblNazivPorudzbine);
            this.pnlStatPorudzbine.Location = new System.Drawing.Point(638, 155);
            this.pnlStatPorudzbine.Name = "pnlStatPorudzbine";
            this.pnlStatPorudzbine.Size = new System.Drawing.Size(265, 105);
            this.pnlStatPorudzbine.TabIndex = 5;

            this.lblBrojPorudzbine.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblBrojPorudzbine.ForeColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblBrojPorudzbine.Location = new System.Drawing.Point(20, 5);
            this.lblBrojPorudzbine.Name = "lblBrojPorudzbine";
            this.lblBrojPorudzbine.Size = new System.Drawing.Size(225, 55);
            this.lblBrojPorudzbine.TabIndex = 0;
            this.lblBrojPorudzbine.Text = "0";
            this.lblBrojPorudzbine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblNazivPorudzbine.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNazivPorudzbine.ForeColor = System.Drawing.Color.FromArgb(100, 65, 80);
            this.lblNazivPorudzbine.Location = new System.Drawing.Point(22, 65);
            this.lblNazivPorudzbine.Name = "lblNazivPorudzbine";
            this.lblNazivPorudzbine.Size = new System.Drawing.Size(220, 25);
            this.lblNazivPorudzbine.TabIndex = 1;
            this.lblNazivPorudzbine.Text = "Porudžbine";
            this.lblNazivPorudzbine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // NASLOVI GRAFIKONA I KALENDARA

            this.lblNaslovPromet.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNaslovPromet.ForeColor = System.Drawing.Color.FromArgb(60, 40, 50);
            this.lblNaslovPromet.Location = new System.Drawing.Point(48, 285);
            this.lblNaslovPromet.Name = "lblNaslovPromet";
            this.lblNaslovPromet.Size = new System.Drawing.Size(270, 25);
            this.lblNaslovPromet.TabIndex = 6;
            this.lblNaslovPromet.Text = "Mesečni promet";

            this.lblNaslovPorudzbine.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNaslovPorudzbine.ForeColor = System.Drawing.Color.FromArgb(60, 40, 50);
            this.lblNaslovPorudzbine.Location = new System.Drawing.Point(330, 285);
            this.lblNaslovPorudzbine.Name = "lblNaslovPorudzbine";
            this.lblNaslovPorudzbine.Size = new System.Drawing.Size(270, 25);
            this.lblNaslovPorudzbine.TabIndex = 7;
            this.lblNaslovPorudzbine.Text = "Broj porudžbina";

            this.lblNaslovKalendar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNaslovKalendar.ForeColor = System.Drawing.Color.FromArgb(60, 40, 50);
            this.lblNaslovKalendar.Location = new System.Drawing.Point(612, 285);
            this.lblNaslovKalendar.Name = "lblNaslovKalendar";
            this.lblNaslovKalendar.Size = new System.Drawing.Size(290, 25);
            this.lblNaslovKalendar.TabIndex = 8;
            this.lblNaslovKalendar.Text = "Kalendar isporuka";

            // GRAFIKON PROMETA

            this.chartPromet.BackColor = System.Drawing.Color.White;
            this.chartPromet.Location = new System.Drawing.Point(48, 315);
            this.chartPromet.Name = "chartPromet";
            this.chartPromet.Size = new System.Drawing.Size(270, 205);
            this.chartPromet.TabIndex = 9;
            this.chartPromet.Text = "chartPromet";

            // GRAFIKON PORUDŽBINA

            this.chartPorudzbine.BackColor = System.Drawing.Color.White;
            this.chartPorudzbine.Location = new System.Drawing.Point(330, 315);
            this.chartPorudzbine.Name = "chartPorudzbine";
            this.chartPorudzbine.Size = new System.Drawing.Size(270, 205);
            this.chartPorudzbine.TabIndex = 10;
            this.chartPorudzbine.Text = "chartPorudzbine";

            // KALENDAR

            this.pnlKalendar.BackColor = System.Drawing.Color.White;
            this.pnlKalendar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKalendar.Controls.Add(this.kalendar);
            this.pnlKalendar.Controls.Add(this.lblBrojIsporukaDatum);
            this.pnlKalendar.Location = new System.Drawing.Point(612, 315);
            this.pnlKalendar.Name = "pnlKalendar";
            this.pnlKalendar.Size = new System.Drawing.Size(290, 205);
            this.pnlKalendar.TabIndex = 11;

            this.kalendar.Location = new System.Drawing.Point(18, 10);
            this.kalendar.MaxSelectionCount = 1;
            this.kalendar.Name = "kalendar";
            this.kalendar.ShowToday = true;
            this.kalendar.ShowTodayCircle = true;
            this.kalendar.TabIndex = 0;

            this.lblBrojIsporukaDatum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBrojIsporukaDatum.ForeColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblBrojIsporukaDatum.Location = new System.Drawing.Point(10, 175);
            this.lblBrojIsporukaDatum.Name = "lblBrojIsporukaDatum";
            this.lblBrojIsporukaDatum.Size = new System.Drawing.Size(265, 20);
            this.lblBrojIsporukaDatum.TabIndex = 1;
            this.lblBrojIsporukaDatum.Text = "Isporuke:";
            this.lblBrojIsporukaDatum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // NASLOVI TABELA

            this.lblNaslovPoslednje.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNaslovPoslednje.ForeColor = System.Drawing.Color.FromArgb(60, 40, 50);
            this.lblNaslovPoslednje.Location = new System.Drawing.Point(48, 540);
            this.lblNaslovPoslednje.Name = "lblNaslovPoslednje";
            this.lblNaslovPoslednje.Size = new System.Drawing.Size(530, 25);
            this.lblNaslovPoslednje.TabIndex = 12;
            this.lblNaslovPoslednje.Text = "Poslednje porudžbine";

            this.lblNaslovZalihe.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNaslovZalihe.ForeColor = System.Drawing.Color.FromArgb(60, 40, 50);
            this.lblNaslovZalihe.Location = new System.Drawing.Point(600, 540);
            this.lblNaslovZalihe.Name = "lblNaslovZalihe";
            this.lblNaslovZalihe.Size = new System.Drawing.Size(302, 25);
            this.lblNaslovZalihe.TabIndex = 13;
            this.lblNaslovZalihe.Text = "Upozorenje - male zalihe";

            // TABELA POSLEDNJIH PORUDŽBINA

            this.dgvPoslednje.AllowUserToAddRows = false;
            this.dgvPoslednje.AllowUserToDeleteRows = false;
            this.dgvPoslednje.BackgroundColor = System.Drawing.Color.White;
            this.dgvPoslednje.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvPoslednje.Location = new System.Drawing.Point(48, 570);
            this.dgvPoslednje.MultiSelect = false;
            this.dgvPoslednje.Name = "dgvPoslednje";
            this.dgvPoslednje.ReadOnly = true;
            this.dgvPoslednje.RowHeadersVisible = false;
            this.dgvPoslednje.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPoslednje.Size = new System.Drawing.Size(530, 155);
            this.dgvPoslednje.TabIndex = 14;

            // TABELA MALIH ZALIHA

            this.dgvZalihe.AllowUserToAddRows = false;
            this.dgvZalihe.AllowUserToDeleteRows = false;
            this.dgvZalihe.BackgroundColor = System.Drawing.Color.White;
            this.dgvZalihe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvZalihe.Location = new System.Drawing.Point(600, 570);
            this.dgvZalihe.MultiSelect = false;
            this.dgvZalihe.Name = "dgvZalihe";
            this.dgvZalihe.ReadOnly = true;
            this.dgvZalihe.RowHeadersVisible = false;
            this.dgvZalihe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvZalihe.Size = new System.Drawing.Size(302, 155);
            this.dgvZalihe.TabIndex = 15;

            // FOOTER

            this.lblFooter.AutoSize = true;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(150, 110, 125);
            this.lblFooter.Location = new System.Drawing.Point(48, 750);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(200, 13);
            this.lblFooter.TabIndex = 16;
            this.lblFooter.Text = "Cvećara | Korisnički panel";

            // FORMA

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(253, 240, 245);
            this.ClientSize = new System.Drawing.Size(1200, 650);
            this.Controls.Add(this.pnlSadrzaj);
            this.Controls.Add(this.pnlMeni);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 650);
            this.Name = "FormRadnik";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cvećara - Radnik";

            this.pnlMeni.ResumeLayout(false);
            this.pnlMeni.PerformLayout();

            this.pnlSadrzaj.ResumeLayout(false);
            this.pnlSadrzaj.PerformLayout();

            this.pnlStatKupci.ResumeLayout(false);
            this.pnlStatCvece.ResumeLayout(false);
            this.pnlStatPorudzbine.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.chartPromet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPorudzbine)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(this.dgvPoslednje)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZalihe)).EndInit();

            this.pnlKalendar.ResumeLayout(false);

            this.ResumeLayout(false);
        }
    }
}
