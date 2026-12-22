using Cvecara_AP.Models;
using Cvecara_AP.Repositories;
using System;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormRegistracija : Form
    {
        private KorisnikAplikacijeRepository repo = new KorisnikAplikacijeRepository();

        // korisničko ime novog naloga (da ga login forma može popuniti)
        public string NovoKorisnickoIme { get; private set; }

        public FormRegistracija()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            btnRegistruj.Click += btnRegistruj_Click;
            btnOtkazi.Click += (s, e) => this.Close();
            this.AcceptButton = btnRegistruj;
        }

        private bool Greska(string poruka, Control polje)
        {
            MessageBox.Show(poruka, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            polje.Focus();
            return false;
        }

        private bool ValidacijaUnosa()
        {
            if (string.IsNullOrWhiteSpace(txtIme.Text))
                return Greska("Unesite ime.", txtIme);
            if (string.IsNullOrWhiteSpace(txtPrezime.Text))
                return Greska("Unesite prezime.", txtPrezime);
            if (txtEmail.Text.Trim() != "" && !txtEmail.Text.Contains("@"))
                return Greska("Email nije ispravan.", txtEmail);
            if (string.IsNullOrWhiteSpace(txtKorisnickoIme.Text))
                return Greska("Unesite korisničko ime.", txtKorisnickoIme);
            if (txtLozinka.Text.Length < 4)
                return Greska("Lozinka mora imati najmanje 4 znaka.", txtLozinka);
            if (txtLozinka.Text != txtPotvrda.Text)
                return Greska("Lozinka i potvrda lozinke se ne poklapaju.", txtPotvrda);
            return true;
        }

        private void btnRegistruj_Click(object sender, EventArgs e)
        {
            if (!ValidacijaUnosa()) return;

            string korisnickoIme = txtKorisnickoIme.Text.Trim();

            try
            {
                if (repo.KorisnickoImePostoji(korisnickoIme))
                {
                    Greska("Korisničko ime je već zauzeto. Izaberite drugo.", txtKorisnickoIme);
                    return;
                }

                Korisnik kupac = new Korisnik();
                kupac.Ime = txtIme.Text.Trim();
                kupac.Prezime = txtPrezime.Text.Trim();
                kupac.Email = txtEmail.Text.Trim();
                kupac.Telefon = txtTelefon.Text.Trim();
                kupac.Adresa = txtAdresa.Text.Trim();

                repo.Registruj(kupac, korisnickoIme, txtLozinka.Text);

                NovoKorisnickoIme = korisnickoIme;
                MessageBox.Show("Uspešna registracija! Sada se možete prijaviti.", "Uspeh",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registracija nije uspela:\n" + ex.Message, "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}