
using Cvecara_AP.Data;
using Cvecara_AP.Repositories;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormAdmin : Form
    {
        private FormLogin loginForma;
        private StatistikaRepository statistika = new StatistikaRepository();

        private const int SirinaMenija = 250;
        private const int MaksimalnaSirinaSadrzaja = 1100;

        public FormAdmin(FormLogin login)
        {
            InitializeComponent();

            loginForma = login;

            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Meni
            btnKupci.Click += (s, e) => Otvori(new FormKupci());
            lblIkonaKupci.Click += (s, e) => Otvori(new FormKupci());

            btnDobavljaci.Click += (s, e) => Otvori(new FormDobavljaci());
            lblIkonaDobavljaci.Click += (s, e) => Otvori(new FormDobavljaci());

            btnTipovi.Click += (s, e) => Otvori(new FormTipovi());
            lblIkonaTipovi.Click += (s, e) => Otvori(new FormTipovi());

            btnCvece.Click += (s, e) => Otvori(new FormCvece());
            lblIkonaCvece.Click += (s, e) => Otvori(new FormCvece());

            btnPorudzbine.Click += (s, e) => Otvori(new FormPorudzbine());
            lblIkonaPorudzbine.Click += (s, e) => Otvori(new FormPorudzbine());

            btnOdjava.Click += btnOdjava_Click;
            lblIkonaOdjava.Click += btnOdjava_Click;

            // Raspored koji se prilagođava veličini ekrana
            this.Resize += (s, e) => PodesiRaspored();

            this.Load += (s, e) =>
            {
                PodesiRaspored();
                OsveziBrojeve();
                UcitajPoslednjePorudzbine();
            };

            this.FormClosed += FormAdmin_FormClosed;
        }

        // =========================================
        // RASPORED I CENTRIRANJE
        // =========================================

        private void PodesiRaspored()
        {
            if (pnlSadrzaj == null || pnlMeni == null)
                return;

            int sirina = pnlSadrzaj.ClientSize.Width;
            int visina = pnlSadrzaj.ClientSize.Height;

            if (sirina <= 0 || visina <= 0)
                return;

            int sadrzajSirina = Math.Min(
                MaksimalnaSirinaSadrzaja,
                sirina - 60);

            sadrzajSirina = Math.Max(650, sadrzajSirina);

            int levo = (sirina - sadrzajSirina) / 2;

            // Centriranje celog sadržaja po visini
            int ukupnaVisina = 650;
            int gore = Math.Max(30, (visina - ukupnaVisina) / 2);

            // Naslov
            lblDobrodosli.Location = new Point(
                levo + (sadrzajSirina - lblDobrodosli.Width) / 2,
                gore);

            // Opis
            lblOpis.Location = new Point(
                levo + (sadrzajSirina - lblOpis.Width) / 2,
                gore + 65);

            // Razdelna linija
            pnlRazdelnik.Location = new Point(
                levo,
                gore + 110);

            pnlRazdelnik.Size = new Size(
                sadrzajSirina, 2);

            // Tri statističke kartice
            int razmak = 25;
            int karticaSirina = (sadrzajSirina - 2 * razmak) / 3;

            int karticaVisina = 105;
            int karticeY = gore + 135;

            PostaviKarticu(
                pnlStatKupci,
                lblBrojKupci,
                lblNazivKupci,
                levo,
                karticeY,
                karticaSirina,
                karticaVisina);

            PostaviKarticu(
                pnlStatCvece,
                lblBrojCvece,
                lblNazivCvece,
                levo + karticaSirina + razmak,
                karticeY,
                karticaSirina,
                karticaVisina);

            PostaviKarticu(
                pnlStatPorudzbine,
                lblBrojPorudzbine,
                lblNazivPorudzbine,
                levo + 2 * (karticaSirina + razmak),
                karticeY,
                karticaSirina,
                karticaVisina);

            // Naslov tabele
            lblNaslovPorudzbine.Location = new Point(
                levo,
                gore + 275);

            // Tabela poslednjih porudžbina
            dgvPoslednjePorudzbine.Location = new Point(
                levo,
                gore + 315);

            dgvPoslednjePorudzbine.Size = new Size(
                sadrzajSirina,
                230);

            // Footer
            lblFooter.Location = new Point(
                levo + (sadrzajSirina - lblFooter.Width) / 2,
                gore + 570);

            // Meni ostaje fiksno levo i zauzima celu visinu
            pnlMeni.Width = SirinaMenija;
        }

        private void PostaviKarticu(
            Panel panel,
            Label lblBroj,
            Label lblNaziv,
            int x,
            int y,
            int sirina,
            int visina)
        {
            panel.Location = new Point(x, y);
            panel.Size = new Size(sirina, visina);

            // Broj u sredini kartice
            lblBroj.AutoSize = false;
            lblBroj.TextAlign = ContentAlignment.MiddleCenter;
            lblBroj.Location = new Point(5, 5);
            lblBroj.Size = new Size(sirina - 10, 52);

            // Naziv u sredini kartice
            lblNaziv.AutoSize = false;
            lblNaziv.TextAlign = ContentAlignment.MiddleCenter;
            lblNaziv.Location = new Point(5, 60);
            lblNaziv.Size = new Size(sirina - 10, 30);
        }

        // =========================================
        // STATISTIKA
        // =========================================

        private void OsveziBrojeve()
        {
            try
            {
                lblBrojKupci.Text =
                    statistika.BrojKupaca().ToString();

                lblBrojCvece.Text =
                    statistika.BrojCveca().ToString();

                lblBrojPorudzbine.Text =
                    statistika.BrojPorudzbina().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri učitavanju statistike:\n" + ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // POSLEDNJE PORUDŽBINE
        // =========================================

        private void UcitajPoslednjePorudzbine()
        {
            try
            {
                dgvPoslednjePorudzbine.DataSource =
                    statistika.PoslednjePorudzbine();

                if (dgvPoslednjePorudzbine.Columns["Datum"] != null)
                {
                    dgvPoslednjePorudzbine.Columns["Datum"]
                        .DefaultCellStyle.Format = "dd.MM.yyyy.";
                }

                if (dgvPoslednjePorudzbine.Columns["Ukupna cena"] != null)
                {
                    dgvPoslednjePorudzbine.Columns["Ukupna cena"]
                        .DefaultCellStyle.Format = "N2";
                }

                dgvPoslednjePorudzbine.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri učitavanju poslednjih porudžbina:\n"
                    + ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // OTVARANJE FORMI
        // =========================================

        private void Otvori(Form forma)
        {
            forma.ShowDialog();

            OsveziBrojeve();
            UcitajPoslednjePorudzbine();
        }

        // =========================================
        // ODJAVA
        // =========================================

        private void btnOdjava_Click(object sender, EventArgs e)
        {
            Sesija.TrenutniKorisnik = null;

            loginForma.OcistiPolja();
            loginForma.Show();

            this.Hide();
        }

        // =========================================
        // ZATVARANJE APLIKACIJE
        // =========================================

        private void FormAdmin_FormClosed(
            object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
