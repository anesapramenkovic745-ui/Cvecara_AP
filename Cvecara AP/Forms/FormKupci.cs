
using Cvecara_AP.Models;
using Cvecara_AP.Repositories;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormKupci : Form
    {
        private KorisnikRepository repo = new KorisnikRepository();
        private int izabraniId = 0;

        // Čuvamo početne pozicije svih kontrola
        private Dictionary<Control, Point> pocetnePozicije =
            new Dictionary<Control, Point>();

        private const int SirinaSadrzaja = 980;
        private const int VisinaSadrzaja = 545;

        public FormKupci()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Omogućavamo promenu veličine prozora
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1000, 600);

            // Pamtimo originalne pozicije kontrola
            foreach (Control kontrola in this.Controls)
            {
                pocetnePozicije[kontrola] = kontrola.Location;
            }

            this.Resize += FormKupci_Resize;
            this.Load += FormKupci_Load;

            dgvKupci.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKupci.MultiSelect = false;

            btnDodaj.Click += btnDodaj_Click;
            btnIzmeni.Click += btnIzmeni_Click;
            btnObrisi.Click += btnObrisi_Click;
            btnOcisti.Click += (s, e) => OcistiPolja();

            dgvKupci.SelectionChanged += dgvKupci_SelectionChanged;
        }

        private void FormKupci_Load(object sender, EventArgs e)
        {
            PodesiRaspored();
            UcitajKupce();
        }

        // Centriranje kompletnog sadržaja forme
        private void FormKupci_Resize(object sender, EventArgs e)
        {
            PodesiRaspored();
        }

        private void PodesiRaspored()
        {
            if (pocetnePozicije.Count == 0)
                return;

            int pomerajX = Math.Max(
                0, (this.ClientSize.Width - SirinaSadrzaja) / 2);

            int pomerajY = Math.Max(
                0, (this.ClientSize.Height - VisinaSadrzaja) / 2);

            foreach (KeyValuePair<Control, Point> stavka in pocetnePozicije)
            {
                stavka.Key.Location = new Point(
                    stavka.Value.X + pomerajX,
                    stavka.Value.Y + pomerajY
                );
            }
        }

        private void UcitajKupce()
        {
            try
            {
                dgvKupci.DataSource = repo.VratiSve("KUPAC");

                PodesiKolone();
                OcistiPolja();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju:\n" + ex.Message,
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PodesiKolone()
        {
            // Sakrivanje ID-a kupca i tipa korisnika
            if (dgvKupci.Columns["KorisniciId"] != null)
                dgvKupci.Columns["KorisniciId"].Visible = false;

            if (dgvKupci.Columns["Tip"] != null)
                dgvKupci.Columns["Tip"].Visible = false;
        }

        private void dgvKupci_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKupci.CurrentRow == null ||
                !dgvKupci.CurrentRow.Selected)
                return;

            Korisnik k = dgvKupci.CurrentRow.DataBoundItem as Korisnik;

            if (k == null) return;

            izabraniId = k.KorisniciId;

            txtIme.Text = k.Ime;
            txtPrezime.Text = k.Prezime;
            txtEmail.Text = k.Email;
            txtTelefon.Text = k.Telefon;
            txtAdresa.Text = k.Adresa;
        }

        private void OcistiPolja()
        {
            izabraniId = 0;

            txtIme.Clear();
            txtPrezime.Clear();
            txtEmail.Clear();
            txtTelefon.Clear();
            txtAdresa.Clear();

            dgvKupci.ClearSelection();

            txtIme.Focus();
        }

        private bool ValidacijaUnosa()
        {
            if (string.IsNullOrWhiteSpace(txtIme.Text))
            {
                MessageBox.Show("Unesite ime.", "Upozorenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtIme.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrezime.Text))
            {
                MessageBox.Show("Unesite prezime.", "Upozorenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtPrezime.Focus();
                return false;
            }

            return true;
        }

        private Korisnik NapraviIzPolja()
        {
            Korisnik k = new Korisnik();

            k.KorisniciId = izabraniId;
            k.Ime = txtIme.Text.Trim();
            k.Prezime = txtPrezime.Text.Trim();
            k.Email = txtEmail.Text.Trim();
            k.Telefon = txtTelefon.Text.Trim();
            k.Adresa = txtAdresa.Text.Trim();
            k.Tip = "KUPAC";

            return k;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (!ValidacijaUnosa()) return;

            try
            {
                repo.Dodaj(NapraviIzPolja());

                UcitajKupce();

                MessageBox.Show("Kupac je dodat.", "Uspeh",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri dodavanju:\n" + ex.Message,
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (izabraniId == 0)
            {
                MessageBox.Show("Izaberite kupca iz tabele.", "Upozorenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidacijaUnosa()) return;

            try
            {
                repo.Izmeni(NapraviIzPolja());

                UcitajKupce();

                MessageBox.Show("Podaci su izmenjeni.", "Uspeh",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri izmeni:\n" + ex.Message,
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (izabraniId == 0)
            {
                MessageBox.Show("Izaberite kupca iz tabele.", "Upozorenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Da li sigurno želite da obrišete kupca?",
                "Potvrda",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (odgovor != DialogResult.Yes) return;

            try
            {
                repo.Obrisi(izabraniId);

                UcitajKupce();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kupca nije moguće obrisati (verovatno ima porudžbine).\n\n" +
                    ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
