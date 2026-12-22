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

        // Čuvanje početnih dimenzija i fontova
        private Dictionary<Control, Rectangle> pocetneDimenzije =
            new Dictionary<Control, Rectangle>();

        private Dictionary<Control, Font> pocetniFontovi =
            new Dictionary<Control, Font>();

        private Size pocetnaVelicinaForme;
        private bool rasporedSacuvan = false;

        private readonly Color roze =
            Color.FromArgb(176, 42, 96);

        private readonly Color svetloRoze =
            Color.FromArgb(253, 240, 245);

        private readonly Color tamno =
            Color.FromArgb(60, 40, 50);

        public FormKupci()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1000, 600);
            this.BackColor = svetloRoze;

            PodesiIzgled();

            // Čuvamo početni raspored nakon podešavanja izgleda
            SacuvajRaspored(this);

            this.Resize += FormKupci_Resize;

            this.Load += FormKupci_Load;

            dgvKupci.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvKupci.MultiSelect = false;

            btnDodaj.Click += btnDodaj_Click;
            btnIzmeni.Click += btnIzmeni_Click;
            btnObrisi.Click += btnObrisi_Click;
            btnOcisti.Click += (s, e) => OcistiPolja();

            dgvKupci.SelectionChanged += dgvKupci_SelectionChanged;
        }

        // =========================================
        // PODEŠAVANJE IZGLEDA
        // =========================================

        private void PodesiIzgled()
        {
            lblNaslov.ForeColor = roze;
            lblNaslov.Font =
                new Font("Georgia", 20F, FontStyle.Bold);

            PodesiLabelu(lblIme);
            PodesiLabelu(lblPrezime);
            PodesiLabelu(lblEmail);
            PodesiLabelu(lblTelefon);
            PodesiLabelu(lblAdresa);

            PodesiTextBox(txtIme);
            PodesiTextBox(txtPrezime);
            PodesiTextBox(txtEmail);
            PodesiTextBox(txtTelefon);
            PodesiTextBox(txtAdresa);

            PodesiDugme(btnDodaj, roze);

            PodesiDugme(
                btnIzmeni,
                Color.FromArgb(200, 80, 128));

            PodesiDugme(
                btnObrisi,
                Color.FromArgb(120, 80, 95));

            PodesiDugme(
                btnOcisti,
                Color.FromArgb(145, 115, 128));

            // Tabela
            dgvKupci.BackgroundColor = Color.White;
            dgvKupci.BorderStyle = BorderStyle.None;

            dgvKupci.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvKupci.GridColor =
                Color.FromArgb(245, 220, 230);

            dgvKupci.EnableHeadersVisualStyles = false;

            dgvKupci.ColumnHeadersDefaultCellStyle.BackColor = roze;
            dgvKupci.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvKupci.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvKupci.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvKupci.ColumnHeadersHeight = 42;

            dgvKupci.DefaultCellStyle.BackColor = Color.White;
            dgvKupci.DefaultCellStyle.ForeColor = tamno;

            dgvKupci.DefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);

            dgvKupci.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(250, 218, 230);

            dgvKupci.DefaultCellStyle.SelectionForeColor = tamno;

            dgvKupci.DefaultCellStyle.Padding =
                new Padding(5, 3, 5, 3);

            dgvKupci.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(255, 246, 249);

            dgvKupci.RowTemplate.Height = 36;

            dgvKupci.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvKupci.AllowUserToAddRows = false;
            dgvKupci.AllowUserToDeleteRows = false;
            dgvKupci.ReadOnly = true;
            dgvKupci.RowHeadersVisible = false;
        }

        private void PodesiLabelu(Label label)
        {
            label.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            label.ForeColor =
                Color.FromArgb(100, 65, 80);
        }

        private void PodesiTextBox(TextBox textBox)
        {
            textBox.Font = new Font("Segoe UI", 10F);
            textBox.ForeColor = tamno;
            textBox.BackColor = Color.White;
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }

        private void PodesiDugme(Button dugme, Color boja)
        {
            dugme.BackColor = boja;
            dugme.ForeColor = Color.White;

            dugme.FlatStyle = FlatStyle.Flat;
            dugme.FlatAppearance.BorderSize = 0;

            dugme.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dugme.Cursor = Cursors.Hand;
            dugme.UseVisualStyleBackColor = false;
        }

        // =========================================
        // ČUVANJE POČETNOG RASPOREDA
        // =========================================

        private void SacuvajRaspored(Control roditelj)
        {
            foreach (Control kontrola in roditelj.Controls)
            {
                pocetneDimenzije[kontrola] = kontrola.Bounds;
                pocetniFontovi[kontrola] = kontrola.Font;

                if (kontrola.HasChildren)
                {
                    SacuvajRaspored(kontrola);
                }
            }

            if (roditelj == this)
            {
                pocetnaVelicinaForme = this.ClientSize;
                rasporedSacuvan = true;
            }
        }

        // =========================================
        // UVEĆAVANJE I SMANJIVANJE KONTROLA
        // =========================================

        private void FormKupci_Resize(object sender, EventArgs e)
        {
            if (rasporedSacuvan &&
                this.WindowState != FormWindowState.Minimized)
            {
                PodesiRaspored();
            }
        }

        private void PodesiRaspored()
        {
            if (!rasporedSacuvan ||
                pocetnaVelicinaForme.Width <= 0 ||
                pocetnaVelicinaForme.Height <= 0)
            {
                return;
            }

            float faktorX =
                (float)this.ClientSize.Width /
                pocetnaVelicinaForme.Width;

            float faktorY =
                (float)this.ClientSize.Height /
                pocetnaVelicinaForme.Height;

            float faktorFonta = Math.Min(faktorX, faktorY);

            foreach (Control kontrola in pocetneDimenzije.Keys)
            {
                Rectangle pocetni =
                    pocetneDimenzije[kontrola];

                int x = (int)(pocetni.X * faktorX);
                int y = (int)(pocetni.Y * faktorY);

                int sirina =
                    (int)(pocetni.Width * faktorX);

                int visina =
                    (int)(pocetni.Height * faktorY);

                kontrola.Bounds = new Rectangle(
                    x,
                    y,
                    Math.Max(1, sirina),
                    Math.Max(1, visina));

                Font stariFont = pocetniFontovi[kontrola];

                float novaVelicina =
                    stariFont.Size * faktorFonta;

                kontrola.Font = new Font(
                    stariFont.FontFamily,
                    Math.Max(7F, novaVelicina),
                    stariFont.Style);
            }

            // Prilagođavanje redova i zaglavlja tabele
            dgvKupci.RowTemplate.Height =
                Math.Max(25, (int)(36 * faktorY));

            dgvKupci.ColumnHeadersHeight =
                Math.Max(30, (int)(42 * faktorY));

            // Prilagođavanje već učitanih redova
            foreach (DataGridViewRow red in dgvKupci.Rows)
            {
                red.Height =
                    Math.Max(25, (int)(36 * faktorY));
            }
        }

        // =========================================
        // UČITAVANJE FORME
        // =========================================

        private void FormKupci_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            PodesiRaspored();

            UcitajKupce();
        }

        // =========================================
        // UČITAVANJE KUPACA
        // =========================================

        private void UcitajKupce()
        {
            try
            {
                dgvKupci.DataSource =
                    repo.VratiSve("KUPAC");

                PodesiKolone();

                OcistiPolja();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri učitavanju:\n" + ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // PODEŠAVANJE KOLONA
        // =========================================

        private void PodesiKolone()
        {
            if (dgvKupci.Columns["KorisniciId"] != null)
            {
                dgvKupci.Columns["KorisniciId"].Visible = false;
            }

            if (dgvKupci.Columns["Tip"] != null)
            {
                dgvKupci.Columns["Tip"].Visible = false;
            }
        }

        // =========================================
        // IZBOR KUPCA IZ TABELE
        // =========================================

        private void dgvKupci_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (dgvKupci.CurrentRow == null ||
                !dgvKupci.CurrentRow.Selected)
            {
                return;
            }

            Korisnik k =
                dgvKupci.CurrentRow.DataBoundItem as Korisnik;

            if (k == null)
                return;

            izabraniId = k.KorisniciId;

            txtIme.Text = k.Ime;
            txtPrezime.Text = k.Prezime;
            txtEmail.Text = k.Email;
            txtTelefon.Text = k.Telefon;
            txtAdresa.Text = k.Adresa;
        }

        // =========================================
        // ČIŠĆENJE POLJA
        // =========================================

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

        // =========================================
        // VALIDACIJA UNOSA
        // =========================================

        private bool ValidacijaUnosa()
        {
            if (string.IsNullOrWhiteSpace(txtIme.Text))
            {
                MessageBox.Show(
                    "Unesite ime.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtIme.Focus();

                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrezime.Text))
            {
                MessageBox.Show(
                    "Unesite prezime.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPrezime.Focus();

                return false;
            }

            return true;
        }

        // =========================================
        // PRAVLJENJE OBJEKTA KUPCA
        // =========================================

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

        // =========================================
        // DODAVANJE KUPCA
        // =========================================

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (!ValidacijaUnosa())
                return;

            try
            {
                repo.Dodaj(NapraviIzPolja());

                UcitajKupce();

                MessageBox.Show(
                    "Kupac je dodat.",
                    "Uspeh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri dodavanju:\n" + ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // IZMENA KUPCA
        // =========================================

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (izabraniId == 0)
            {
                MessageBox.Show(
                    "Izaberite kupca iz tabele.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidacijaUnosa())
                return;

            try
            {
                repo.Izmeni(NapraviIzPolja());

                UcitajKupce();

                MessageBox.Show(
                    "Podaci su izmenjeni.",
                    "Uspeh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri izmeni:\n" + ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // BRISANJE KUPCA
        // =========================================

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (izabraniId == 0)
            {
                MessageBox.Show(
                    "Izaberite kupca iz tabele.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Da li sigurno želite da obrišete kupca?",
                "Potvrda",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (odgovor != DialogResult.Yes)
                return;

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