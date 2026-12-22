
using Cvecara_AP.Data;
using Cvecara_AP.Models;
using Cvecara_AP.Repositories;
using System;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormLogin : Form
    {
        private KorisnikAplikacijeRepository repo =
            new KorisnikAplikacijeRepository();

        public FormLogin()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Resize += FormLogin_Resize;

            btnPrijava.Click += btnPrijava_Click;

            RasporediKontrole();
        }

        // =========================================
        // CENTRIRANJE ELEMENATA
        // =========================================

        private void FormLogin_Resize(object sender, EventArgs e)
        {
            RasporediKontrole();
        }

        private void RasporediKontrole()
        {
            if (pnlLevo == null || pnlDesno == null)
                return;

            // Leva roze strana zauzima približno četvrtinu ekrana

            int sirinaLevogPanela =
                (int)(this.ClientSize.Width * 0.25);

            if (sirinaLevogPanela < 260)
                sirinaLevogPanela = 260;

            if (sirinaLevogPanela > 380)
                sirinaLevogPanela = 380;

            pnlLevo.Width = sirinaLevogPanela;

            // Centriranje teksta na roze panelu

            lblNaslov.Left =
                (pnlLevo.ClientSize.Width - lblNaslov.Width) / 2;

            lblPodnaslov.Left =
                (pnlLevo.ClientSize.Width - lblPodnaslov.Width) / 2;

            int sredinaLevog = pnlLevo.ClientSize.Height / 2;

            lblNaslov.Top = sredinaLevog - 75;
            lblPodnaslov.Top = sredinaLevog + 5;

            // Dimenzije bloka za prijavu

            int sirina = 340;
            int visina = 280;

            int pocetniX =
                (pnlDesno.ClientSize.Width - sirina) / 2;

            int pocetniY =
                (pnlDesno.ClientSize.Height - visina) / 2;

            if (pocetniX < 20)
                pocetniX = 20;

            if (pocetniY < 20)
                pocetniY = 20;

            // NASLOV

            lblPrijava.Left = pocetniX;
            lblPrijava.Top = pocetniY;
            lblPrijava.Width = sirina;
            lblPrijava.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            // KORISNIČKO IME

            lblKorisnickoIme.Left = pocetniX;
            lblKorisnickoIme.Top = pocetniY + 65;

            txtKorisnickoIme.Left = pocetniX;
            txtKorisnickoIme.Top = pocetniY + 90;
            txtKorisnickoIme.Width = sirina;

            // LOZINKA

            lblLozinka.Left = pocetniX;
            lblLozinka.Top = pocetniY + 145;

            txtLozinka.Left = pocetniX;
            txtLozinka.Top = pocetniY + 170;
            txtLozinka.Width = sirina;

            // DUGME

            btnPrijava.Left = pocetniX;
            btnPrijava.Top = pocetniY + 225;
            btnPrijava.Width = sirina;
            btnPrijava.Height = 42;
        }

        // =========================================
        // ČIŠĆENJE POLJA
        // =========================================

        public void OcistiPolja()
        {
            txtKorisnickoIme.Clear();
            txtLozinka.Clear();
            txtKorisnickoIme.Focus();
        }

        // =========================================
        // VALIDACIJA
        // =========================================

        private bool ValidacijaUnosa(
            string korisnickoIme,
            string lozinka)
        {
            if (string.IsNullOrWhiteSpace(korisnickoIme))
            {
                MessageBox.Show(
                    "Unesite korisničko ime.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtKorisnickoIme.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(lozinka))
            {
                MessageBox.Show(
                    "Unesite lozinku.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtLozinka.Focus();
                return false;
            }

            return true;
        }

        // =========================================
        // PRIJAVA
        // =========================================

        private void btnPrijava_Click(
            object sender,
            EventArgs e)
        {
            string korisnickoIme =
                txtKorisnickoIme.Text.Trim();

            string lozinka =
                txtLozinka.Text;

            if (!ValidacijaUnosa(korisnickoIme, lozinka))
                return;

            try
            {
                KorisnikAplikacije korisnik =
                    repo.Prijavi(korisnickoIme, lozinka);

                if (korisnik == null)
                {
                    MessageBox.Show(
                        "Pogrešno korisničko ime ili lozinka.",
                        "Greška",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    txtLozinka.Clear();
                    txtLozinka.Focus();

                    return;
                }

                Sesija.TrenutniKorisnik = korisnik;

                // Otvaranje odgovarajuće forme prema ulozi

                if (korisnik.JeAdmin())
                {
                    FormAdmin adminForma =
                        new FormAdmin(this);

                    adminForma.Show();
                    this.Hide();
                }
                else
                {
                    FormRadnik radnikForma =
                        new FormRadnik(this);

                    radnikForma.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška prilikom povezivanja sa bazom:\n" +
                    ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
