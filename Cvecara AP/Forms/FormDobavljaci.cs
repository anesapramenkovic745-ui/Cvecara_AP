
using Cvecara_AP.Models;
using Cvecara_AP.Repositories;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormDobavljaci : Form
    {
        private DobavljacRepository repo = new DobavljacRepository();
        private int izabraniId = 0;

        private bool ignorisiSelekciju = false;

        private Dictionary<Control, Rectangle> pocetneDimenzije =
            new Dictionary<Control, Rectangle>();

        private Dictionary<Control, float> pocetneVelicineFonta =
            new Dictionary<Control, float>();

        private Size pocetnaVelicinaForme;
        private bool rasporedSacuvan = false;

        public FormDobavljaci()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(900, 550);

            pocetnaVelicinaForme = this.ClientSize;

            SacuvajRaspored(this);
            rasporedSacuvan = true;

            this.Resize += FormDobavljaci_Resize;

            btnDodaj.Click += btnDodaj_Click;
            btnIzmeni.Click += btnIzmeni_Click;
            btnObrisi.Click += btnObrisi_Click;
            btnOcisti.Click += (s, e) => OcistiPolja();

            dgvDobavljaci.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDobavljaci.MultiSelect = false;

            dgvDobavljaci.SelectionChanged +=
                dgvDobavljaci_SelectionChanged;

            this.Load += FormDobavljaci_Load;
            this.Shown += FormDobavljaci_Shown;
        }

        // Cuvanje pocetnog rasporeda
        private void SacuvajRaspored(Control roditelj)
        {
            foreach (Control kontrola in roditelj.Controls)
            {
                pocetneDimenzije[kontrola] = kontrola.Bounds;
                pocetneVelicineFonta[kontrola] = kontrola.Font.Size;

                SacuvajRaspored(kontrola);
            }
        }

        // Skaliranje pri promeni velicine forme
        private void FormDobavljaci_Resize(object sender, EventArgs e)
        {
            if (!rasporedSacuvan)
                return;

            PodesiRaspored();
        }

        private void PodesiRaspored()
        {
            if (pocetnaVelicinaForme.Width <= 0 ||
                pocetnaVelicinaForme.Height <= 0)
                return;

            int margina = 20;

            float faktorX =
                (float)(this.ClientSize.Width - margina * 2) /
                pocetnaVelicinaForme.Width;

            float faktorY =
                (float)(this.ClientSize.Height - margina * 2) /
                pocetnaVelicinaForme.Height;

            faktorX = Math.Max(0.5f, faktorX);
            faktorY = Math.Max(0.5f, faktorY);

            this.SuspendLayout();

            SkalirajKontrole(
                this,
                faktorX,
                faktorY,
                margina,
                margina);

            this.ResumeLayout(true);
        }

        private void SkalirajKontrole(
            Control roditelj,
            float faktorX,
            float faktorY,
            int pomerajX,
            int pomerajY)
        {
            foreach (Control kontrola in roditelj.Controls)
            {
                if (!pocetneDimenzije.ContainsKey(kontrola))
                    continue;

                Rectangle original =
                    pocetneDimenzije[kontrola];

                int x = (int)(original.X * faktorX) + pomerajX;
                int y = (int)(original.Y * faktorY) + pomerajY;

                int sirina = Math.Max(
                    1, (int)(original.Width * faktorX));

                int visina = Math.Max(
                    1, (int)(original.Height * faktorY));

                kontrola.Bounds =
                    new Rectangle(x, y, sirina, visina);

                float originalniFont =
                    pocetneVelicineFonta[kontrola];

                float faktorFonta =
                    Math.Min(faktorX, faktorY);

                float novaVelicina =
                    Math.Max(8f, originalniFont * faktorFonta);

                kontrola.Font = new Font(
                    kontrola.Font.FontFamily,
                    novaVelicina,
                    kontrola.Font.Style,
                    GraphicsUnit.Point);

                DataGridView tabela = kontrola as DataGridView;

                if (tabela != null)
                {
                    tabela.RowTemplate.Height =
                        Math.Max(25, (int)(30 * faktorY));

                    tabela.ColumnHeadersHeight =
                        Math.Max(30, (int)(35 * faktorY));

                    tabela.ColumnHeadersHeightSizeMode =
                        DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

                    tabela.RowHeadersWidth =
                        Math.Max(30, (int)(40 * faktorX));

                    tabela.DefaultCellStyle.Font =
                        new Font("Segoe UI", novaVelicina);

                    tabela.ColumnHeadersDefaultCellStyle.Font =
                        new Font(
                            "Segoe UI",
                            novaVelicina,
                            FontStyle.Bold);
                }

                SkalirajKontrole(
                    kontrola,
                    faktorX,
                    faktorY,
                    0,
                    0);
            }
        }

        private void FormDobavljaci_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            PodesiRaspored();

            UcitajDobavljace();
        }

        private void FormDobavljaci_Shown(object sender, EventArgs e)
        {
            OcistiPolja();
        }

        private void UcitajDobavljace()
        {
            try
            {
                ignorisiSelekciju = true;

                dgvDobavljaci.DataSource = null;
                dgvDobavljaci.DataSource = repo.VratiSve();

                PodesiKolone();

                dgvDobavljaci.ClearSelection();
                dgvDobavljaci.CurrentCell = null;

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
            finally
            {
                ignorisiSelekciju = false;
            }
        }

        // Podesavanje kolona i roze izgleda tabele
        private void PodesiKolone()
        {
            if (dgvDobavljaci.Columns["DobavljacId"] != null)
            {
                dgvDobavljaci.Columns["DobavljacId"].Visible = false;
            }

            if (dgvDobavljaci.Columns["KontaktOsoba"] != null)
            {
                dgvDobavljaci.Columns["KontaktOsoba"].HeaderText =
                    "Kontakt osoba";
            }

            PodesiIzgledTabele();
        }

        // Izgled tabele - ista boja zaglavlja kao kod kupaca
        private void PodesiIzgledTabele()
        {
            dgvDobavljaci.EnableHeadersVisualStyles = false;

            // Tamnorozе zaglavlje
            dgvDobavljaci.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(176, 42, 96);

            // Beli nazivi kolona
            dgvDobavljaci.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvDobavljaci.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvDobavljaci.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Izgled podataka
            dgvDobavljaci.DefaultCellStyle.BackColor =
                Color.White;

            dgvDobavljaci.DefaultCellStyle.ForeColor =
                Color.FromArgb(55, 55, 55);

            // Izabrani red
            dgvDobavljaci.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(250, 225, 237);

            dgvDobavljaci.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(110, 45, 75);

            // Naizmenicni redovi
            dgvDobavljaci.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(255, 247, 250);

            dgvDobavljaci.GridColor =
                Color.FromArgb(235, 215, 225);

            dgvDobavljaci.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

            dgvDobavljaci.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
        }

        private void dgvDobavljaci_SelectionChanged(
            object sender, EventArgs e)
        {
            if (ignorisiSelekciju)
                return;

            if (dgvDobavljaci.SelectedRows.Count == 0)
                return;

            if (dgvDobavljaci.CurrentRow == null)
                return;

            Dobavljac d =
                dgvDobavljaci.CurrentRow.DataBoundItem as Dobavljac;

            if (d == null)
                return;

            izabraniId = d.DobavljacId;

            txtNaziv.Text = d.Naziv;
            txtKontakt.Text = d.KontaktOsoba;
            txtTelefon.Text = d.Telefon;
            txtEmail.Text = d.Email;
            txtAdresa.Text = d.Adresa;
        }

        private void OcistiPolja()
        {
            ignorisiSelekciju = true;

            izabraniId = 0;

            txtNaziv.Clear();
            txtKontakt.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            txtAdresa.Clear();

            dgvDobavljaci.ClearSelection();
            dgvDobavljaci.CurrentCell = null;

            ignorisiSelekciju = false;

            txtNaziv.Focus();
        }

        private bool ValidacijaUnosa()
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
            {
                MessageBox.Show(
                    "Unesite naziv dobavljača.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNaziv.Focus();
                return false;
            }

            return true;
        }

        private Dobavljac NapraviIzPolja()
        {
            Dobavljac d = new Dobavljac();

            d.DobavljacId = izabraniId;
            d.Naziv = txtNaziv.Text.Trim();
            d.KontaktOsoba = txtKontakt.Text.Trim();
            d.Telefon = txtTelefon.Text.Trim();
            d.Email = txtEmail.Text.Trim();
            d.Adresa = txtAdresa.Text.Trim();

            return d;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (!ValidacijaUnosa())
                return;

            try
            {
                repo.Dodaj(NapraviIzPolja());

                UcitajDobavljace();

                OcistiPolja();

                MessageBox.Show(
                    "Dobavljač je dodat.",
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

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (izabraniId == 0)
            {
                MessageBox.Show(
                    "Izaberite dobavljača iz tabele.",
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

                UcitajDobavljace();

                OcistiPolja();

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

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (izabraniId == 0)
            {
                MessageBox.Show(
                    "Izaberite dobavljača iz tabele.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Da li sigurno želite da obrišete dobavljača?",
                "Potvrda",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (odgovor != DialogResult.Yes)
                return;

            try
            {
                repo.Obrisi(izabraniId);

                UcitajDobavljace();

                OcistiPolja();

                MessageBox.Show(
                    "Dobavljač je obrisan.",
                    "Uspeh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Dobavljača nije moguće obrisati (verovatno ima cveće).\n\n"
                    + ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
