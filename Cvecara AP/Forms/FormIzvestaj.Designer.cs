
namespace Cvecara_AP.Forms
{
    partial class FormIzvestaj
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblOpis;
        private System.Windows.Forms.Label lblOd;
        private System.Windows.Forms.Label lblDo;

        private System.Windows.Forms.DateTimePicker dtpOd;
        private System.Windows.Forms.DateTimePicker dtpDo;

        private System.Windows.Forms.Button btnPrikazi;
        private System.Windows.Forms.Button btnOcistiDatume;
        private System.Windows.Forms.Button btnStampaj;
        private System.Windows.Forms.Button btnZatvori;

        private System.Windows.Forms.Panel pnlPorudzbine;
        private System.Windows.Forms.Panel pnlIsporucene;
        private System.Windows.Forms.Panel pnlStornirane;
        private System.Windows.Forms.Panel pnlPromet;

        private System.Windows.Forms.Label lblBrojPorudzbina;
        private System.Windows.Forms.Label lblBrojIsporucenih;
        private System.Windows.Forms.Label lblBrojStorniranih;
        private System.Windows.Forms.Label lblUkupanPromet;

        private System.Windows.Forms.Label lblNaslovPorudzbina;
        private System.Windows.Forms.Label lblNaslovIsporucene;
        private System.Windows.Forms.Label lblNaslovStornirane;
        private System.Windows.Forms.Label lblNaslovPromet;

        private System.Windows.Forms.Label lblNaslovTabela;
        private System.Windows.Forms.DataGridView dgvIzvestaj;
        private System.Windows.Forms.Label lblFooter;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblNaslov = new System.Windows.Forms.Label();
            this.lblOpis = new System.Windows.Forms.Label();

            this.lblOd = new System.Windows.Forms.Label();
            this.lblDo = new System.Windows.Forms.Label();

            this.dtpOd = new System.Windows.Forms.DateTimePicker();
            this.dtpDo = new System.Windows.Forms.DateTimePicker();

            this.btnPrikazi = new System.Windows.Forms.Button();
            this.btnOcistiDatume = new System.Windows.Forms.Button();
            this.btnStampaj = new System.Windows.Forms.Button();
            this.btnZatvori = new System.Windows.Forms.Button();

            this.pnlPorudzbine = new System.Windows.Forms.Panel();
            this.pnlIsporucene = new System.Windows.Forms.Panel();
            this.pnlStornirane = new System.Windows.Forms.Panel();
            this.pnlPromet = new System.Windows.Forms.Panel();

            this.lblBrojPorudzbina = new System.Windows.Forms.Label();
            this.lblBrojIsporucenih = new System.Windows.Forms.Label();
            this.lblBrojStorniranih = new System.Windows.Forms.Label();
            this.lblUkupanPromet = new System.Windows.Forms.Label();

            this.lblNaslovPorudzbina = new System.Windows.Forms.Label();
            this.lblNaslovIsporucene = new System.Windows.Forms.Label();
            this.lblNaslovStornirane = new System.Windows.Forms.Label();
            this.lblNaslovPromet = new System.Windows.Forms.Label();

            this.lblNaslovTabela = new System.Windows.Forms.Label();
            this.dgvIzvestaj = new System.Windows.Forms.DataGridView();
            this.lblFooter = new System.Windows.Forms.Label();

            this.pnlPorudzbine.SuspendLayout();
            this.pnlIsporucene.SuspendLayout();
            this.pnlStornirane.SuspendLayout();
            this.pnlPromet.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dgvIzvestaj)).BeginInit();

            this.SuspendLayout();

            // FORMA

            this.BackColor = System.Drawing.Color.FromArgb(253, 240, 245);
            this.ClientSize = new System.Drawing.Size(1050, 700);
            this.MinimumSize = new System.Drawing.Size(1050, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cvećara - Izveštaj";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);

            // NASLOV

            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Font = new System.Drawing.Font(
                "Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(100, 35, 65);
            this.lblNaslov.Location = new System.Drawing.Point(35, 25);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Text = "Poslovni izveštaj";

            this.lblOpis.AutoSize = true;
            this.lblOpis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOpis.ForeColor = System.Drawing.Color.FromArgb(120, 90, 105);
            this.lblOpis.Location = new System.Drawing.Point(38, 75);
            this.lblOpis.Name = "lblOpis";
            this.lblOpis.Text = "Pregled poslovanja za izabrani vremenski period.";

            // DATUM OD

            this.lblOd.AutoSize = true;
            this.lblOd.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOd.Location = new System.Drawing.Point(40, 125);
            this.lblOd.Text = "Od datuma:";

            this.dtpOd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOd.Location = new System.Drawing.Point(125, 122);
            this.dtpOd.Size = new System.Drawing.Size(130, 25);
            this.dtpOd.Name = "dtpOd";

            // DATUM DO

            this.lblDo.AutoSize = true;
            this.lblDo.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDo.Location = new System.Drawing.Point(285, 125);
            this.lblDo.Text = "Do datuma:";

            this.dtpDo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDo.Location = new System.Drawing.Point(370, 122);
            this.dtpDo.Size = new System.Drawing.Size(130, 25);
            this.dtpDo.Name = "dtpDo";

            // DUGME PRIKAZI

            this.btnPrikazi.BackColor =
                System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnPrikazi.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnPrikazi.FlatAppearance.BorderSize = 0;
            this.btnPrikazi.ForeColor = System.Drawing.Color.White;
            this.btnPrikazi.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrikazi.Location = new System.Drawing.Point(520, 115);
            this.btnPrikazi.Size = new System.Drawing.Size(130, 38);
            this.btnPrikazi.Name = "btnPrikazi";
            this.btnPrikazi.Text = "Prikaži izveštaj";
            this.btnPrikazi.Cursor = System.Windows.Forms.Cursors.Hand;

            // DUGME OČISTI DATUME

            this.btnOcistiDatume.BackColor =
                System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnOcistiDatume.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnOcistiDatume.FlatAppearance.BorderSize = 0;
            this.btnOcistiDatume.ForeColor = System.Drawing.Color.White;
            this.btnOcistiDatume.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOcistiDatume.Location = new System.Drawing.Point(660, 115);
            this.btnOcistiDatume.Size = new System.Drawing.Size(130, 38);
            this.btnOcistiDatume.Name = "btnOcistiDatume";
            this.btnOcistiDatume.Text = "Očisti datume";
            this.btnOcistiDatume.Cursor = System.Windows.Forms.Cursors.Hand;

            // DUGME ŠTAMPAJ

            this.btnStampaj.BackColor =
                System.Drawing.Color.FromArgb(110, 75, 95);
            this.btnStampaj.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnStampaj.FlatAppearance.BorderSize = 0;
            this.btnStampaj.ForeColor = System.Drawing.Color.White;
            this.btnStampaj.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStampaj.Location = new System.Drawing.Point(800, 115);
            this.btnStampaj.Size = new System.Drawing.Size(90, 38);
            this.btnStampaj.Name = "btnStampaj";
            this.btnStampaj.Text = "Štampaj";
            this.btnStampaj.Cursor = System.Windows.Forms.Cursors.Hand;

            // DUGME ZATVORI

            this.btnZatvori.BackColor =
                System.Drawing.Color.FromArgb(180, 150, 160);
            this.btnZatvori.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnZatvori.FlatAppearance.BorderSize = 0;
            this.btnZatvori.ForeColor = System.Drawing.Color.White;
            this.btnZatvori.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnZatvori.Location = new System.Drawing.Point(900, 115);
            this.btnZatvori.Size = new System.Drawing.Size(90, 38);
            this.btnZatvori.Name = "btnZatvori";
            this.btnZatvori.Text = "Zatvori";
            this.btnZatvori.Cursor = System.Windows.Forms.Cursors.Hand;

            // KARTICA PORUDŽBINE

            this.pnlPorudzbine.BackColor = System.Drawing.Color.White;
            this.pnlPorudzbine.Location = new System.Drawing.Point(40, 185);
            this.pnlPorudzbine.Size = new System.Drawing.Size(225, 110);
            this.pnlPorudzbine.Controls.Add(this.lblBrojPorudzbina);
            this.pnlPorudzbine.Controls.Add(this.lblNaslovPorudzbina);

            this.lblBrojPorudzbina.Font = new System.Drawing.Font(
                "Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblBrojPorudzbina.ForeColor =
                System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblBrojPorudzbina.Location = new System.Drawing.Point(10, 10);
            this.lblBrojPorudzbina.Size = new System.Drawing.Size(205, 50);
            this.lblBrojPorudzbina.Text = "0";
            this.lblBrojPorudzbina.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            this.lblNaslovPorudzbina.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNaslovPorudzbina.ForeColor =
                System.Drawing.Color.FromArgb(100, 65, 80);
            this.lblNaslovPorudzbina.Location = new System.Drawing.Point(10, 65);
            this.lblNaslovPorudzbina.Size = new System.Drawing.Size(205, 25);
            this.lblNaslovPorudzbina.Text = "Ukupno porudžbina";
            this.lblNaslovPorudzbina.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            // KARTICA ISPORUČENE

            this.pnlIsporucene.BackColor = System.Drawing.Color.White;
            this.pnlIsporucene.Location = new System.Drawing.Point(290, 185);
            this.pnlIsporucene.Size = new System.Drawing.Size(225, 110);
            this.pnlIsporucene.Controls.Add(this.lblBrojIsporucenih);
            this.pnlIsporucene.Controls.Add(this.lblNaslovIsporucene);

            this.lblBrojIsporucenih.Font = new System.Drawing.Font(
                "Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblBrojIsporucenih.ForeColor =
                System.Drawing.Color.FromArgb(50, 145, 100);
            this.lblBrojIsporucenih.Location = new System.Drawing.Point(10, 10);
            this.lblBrojIsporucenih.Size = new System.Drawing.Size(205, 50);
            this.lblBrojIsporucenih.Text = "0";
            this.lblBrojIsporucenih.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            this.lblNaslovIsporucene.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNaslovIsporucene.ForeColor =
                System.Drawing.Color.FromArgb(100, 65, 80);
            this.lblNaslovIsporucene.Location = new System.Drawing.Point(10, 65);
            this.lblNaslovIsporucene.Size = new System.Drawing.Size(205, 25);
            this.lblNaslovIsporucene.Text = "Isporučene porudžbine";
            this.lblNaslovIsporucene.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            // KARTICA STORNIRANE

            this.pnlStornirane.BackColor = System.Drawing.Color.White;
            this.pnlStornirane.Location = new System.Drawing.Point(540, 185);
            this.pnlStornirane.Size = new System.Drawing.Size(225, 110);
            this.pnlStornirane.Controls.Add(this.lblBrojStorniranih);
            this.pnlStornirane.Controls.Add(this.lblNaslovStornirane);

            this.lblBrojStorniranih.Font = new System.Drawing.Font(
                "Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblBrojStorniranih.ForeColor =
                System.Drawing.Color.FromArgb(190, 75, 75);
            this.lblBrojStorniranih.Location = new System.Drawing.Point(10, 10);
            this.lblBrojStorniranih.Size = new System.Drawing.Size(205, 50);
            this.lblBrojStorniranih.Text = "0";
            this.lblBrojStorniranih.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            this.lblNaslovStornirane.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNaslovStornirane.ForeColor =
                System.Drawing.Color.FromArgb(100, 65, 80);
            this.lblNaslovStornirane.Location = new System.Drawing.Point(10, 65);
            this.lblNaslovStornirane.Size = new System.Drawing.Size(205, 25);
            this.lblNaslovStornirane.Text = "Stornirane porudžbine";
            this.lblNaslovStornirane.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            // KARTICA PROMET

            this.pnlPromet.BackColor = System.Drawing.Color.White;
            this.pnlPromet.Location = new System.Drawing.Point(790, 185);
            this.pnlPromet.Size = new System.Drawing.Size(200, 110);
            this.pnlPromet.Controls.Add(this.lblUkupanPromet);
            this.pnlPromet.Controls.Add(this.lblNaslovPromet);

            this.lblUkupanPromet.Font = new System.Drawing.Font(
                "Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblUkupanPromet.ForeColor =
                System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblUkupanPromet.Location = new System.Drawing.Point(5, 10);
            this.lblUkupanPromet.Size = new System.Drawing.Size(190, 50);
            this.lblUkupanPromet.Text = "0,00";
            this.lblUkupanPromet.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            this.lblNaslovPromet.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNaslovPromet.ForeColor =
                System.Drawing.Color.FromArgb(100, 65, 80);
            this.lblNaslovPromet.Location = new System.Drawing.Point(5, 65);
            this.lblNaslovPromet.Size = new System.Drawing.Size(190, 25);
            this.lblNaslovPromet.Text = "Ukupan promet";
            this.lblNaslovPromet.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            // TABELA

            this.lblNaslovTabela.AutoSize = true;
            this.lblNaslovTabela.Font = new System.Drawing.Font(
                "Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblNaslovTabela.ForeColor =
                System.Drawing.Color.FromArgb(100, 35, 65);
            this.lblNaslovTabela.Location = new System.Drawing.Point(40, 325);
            this.lblNaslovTabela.Text = "Detaljan pregled porudžbina";

            this.dgvIzvestaj.Location = new System.Drawing.Point(40, 365);
            this.dgvIzvestaj.Size = new System.Drawing.Size(950, 260);
            this.dgvIzvestaj.Name = "dgvIzvestaj";
            this.dgvIzvestaj.BackgroundColor = System.Drawing.Color.White;
            this.dgvIzvestaj.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvIzvestaj.AllowUserToAddRows = false;
            this.dgvIzvestaj.AllowUserToDeleteRows = false;
            this.dgvIzvestaj.ReadOnly = true;
            this.dgvIzvestaj.MultiSelect = false;
            this.dgvIzvestaj.RowHeadersVisible = false;
            this.dgvIzvestaj.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIzvestaj.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // FOOTER

            this.lblFooter.AutoSize = true;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblFooter.ForeColor =
                System.Drawing.Color.FromArgb(150, 110, 125);
            this.lblFooter.Location = new System.Drawing.Point(40, 650);
            this.lblFooter.Text = "Cvećara | Poslovni izveštaj";

            // DODAVANJE KONTROLA

            this.Controls.Add(this.lblNaslov);
            this.Controls.Add(this.lblOpis);

            this.Controls.Add(this.lblOd);
            this.Controls.Add(this.dtpOd);

            this.Controls.Add(this.lblDo);
            this.Controls.Add(this.dtpDo);

            this.Controls.Add(this.btnPrikazi);
            this.Controls.Add(this.btnOcistiDatume);
            this.Controls.Add(this.btnStampaj);
            this.Controls.Add(this.btnZatvori);

            this.Controls.Add(this.pnlPorudzbine);
            this.Controls.Add(this.pnlIsporucene);
            this.Controls.Add(this.pnlStornirane);
            this.Controls.Add(this.pnlPromet);

            this.Controls.Add(this.lblNaslovTabela);
            this.Controls.Add(this.dgvIzvestaj);
            this.Controls.Add(this.lblFooter);

            this.pnlPorudzbine.ResumeLayout(false);
            this.pnlIsporucene.ResumeLayout(false);
            this.pnlStornirane.ResumeLayout(false);
            this.pnlPromet.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.dgvIzvestaj)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
