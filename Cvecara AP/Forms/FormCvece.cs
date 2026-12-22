
using Cvecara_AP.Models;
using Cvecara_AP.Repositories;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormCvece : Form
    {
        private CveceRepository repo = new CveceRepository();
        private DobavljacRepository dobavljacRepo = new DobavljacRepository();
        private TipCvecaRepository tipRepo = new TipCvecaRepository();

        private int izabraniId = 0;
        private bool inicijalizovano = false;

        private Dictionary<Control, Point> pocetnePozicije =
            new Dictionary<Control, Point>();

        private const int SirinaSadrzaja = 1143;
        private const int VisinaSadrzaja = 629;

        public FormCvece()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1160, 680);

            foreach (Control kontrola in this.Controls)
            {
                pocetnePozicije[kontrola] = kontrola.Location;
            }

            this.Resize += FormCvece_Resize;
            this.Load += FormCvece_Load;

            dgvCvece.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCvece.MultiSelect = false;

            cmbSortiranje.Items.Add("Podrazumevano");
            cmbSortiranje.Items.Add("Najskuplje prvo");
            cmbSortiranje.Items.Add("Najjeftinije prvo");
            cmbSortiranje.Items.Add("Najviše na stanju");
            cmbSortiranje.Items.Add("Najmanje na stanju");

            cmbSortiranje.SelectedIndex = 0;

            cmbSortiranje.SelectedIndexChanged +=
                cmbSortiranje_SelectedIndexChanged;

            btnDodaj.Click += btnDodaj_Click;
            btnIzmeni.Click += btnIzmeni_Click;
            btnObrisi.Click += btnObrisi_Click;
            btnOcisti.Click += (s, e) => OcistiPolja();

            dgvCvece.SelectionChanged +=
                dgvCvece_SelectionChanged;
        }

        private void FormCvece_Resize(object sender, EventArgs e)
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

        private void FormCvece_Load(object sender, EventArgs e)
        {
            PodesiRaspored();

            try
            {
                // Učitavanje dobavljača
                cmbDobavljac.DataSource = dobavljacRepo.VratiSve();
                cmbDobavljac.DisplayMember = "Naziv";
                cmbDobavljac.ValueMember = "DobavljacId";

                // Učitavanje tipova cveća
                clbTipovi.Items.Clear();

                foreach (TipCveca t in tipRepo.VratiSve())
                {
                    clbTipovi.Items.Add(t);
                }

                inicijalizovano = true;

                UcitajCvece();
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

        private void cmbSortiranje_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (!inicijalizovano)
                return;

            UcitajCvece();
        }

        private void UcitajCvece()
        {
            try
            {
                List<Cvece> lista = repo.VratiSve();

                switch (cmbSortiranje.SelectedIndex)
                {
                    case 1:
                        lista = lista
                            .OrderByDescending(c => c.Cena)
                            .ToList();
                        break;

                    case 2:
                        lista = lista
                            .OrderBy(c => c.Cena)
                            .ToList();
                        break;

                    case 3:
                        lista = lista
                            .OrderByDescending(c => c.Kolicina)
                            .ToList();
                        break;

                    case 4:
                        lista = lista
                            .OrderBy(c => c.Kolicina)
                            .ToList();
                        break;
                }

                dgvCvece.DataSource = lista;

                // Sakrivanje ID-a
                if (dgvCvece.Columns["CveceId"] != null)
                    dgvCvece.Columns["CveceId"].Visible = false;

                if (dgvCvece.Columns["Kolicina"] != null)
                {
                    dgvCvece.Columns["Kolicina"].HeaderText =
                        "Količina";

                    dgvCvece.Columns["Kolicina"].FillWeight = 40;
                }

                if (dgvCvece.Columns["Cena"] != null)
                {
                    dgvCvece.Columns["Cena"].FillWeight = 40;

                    dgvCvece.Columns["Cena"]
                        .DefaultCellStyle.Format = "N2";
                }

                if (dgvCvece.Columns["Dobavljac"] != null)
                    dgvCvece.Columns["Dobavljac"].HeaderText =
                        "Dobavljač";

                if (dgvCvece.Columns["Tipovi"] != null)
                    dgvCvece.Columns["Tipovi"].FillWeight = 120;

                OcistiPolja();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri učitavanju cveća:\n" + ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvCvece_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvCvece.CurrentRow == null ||
                !dgvCvece.CurrentRow.Selected)
                return;

            Cvece c =
                dgvCvece.CurrentRow.DataBoundItem as Cvece;

            if (c == null)
                return;

            izabraniId = c.CveceId;

            txtNaziv.Text = c.Naziv;
            txtBoja.Text = c.Boja;

            nudCena.Value = c.Cena;
            nudKolicina.Value = c.Kolicina;

            cmbDobavljac.SelectedValue = c.DobavljacId;

            List<int> tipIds =
                repo.VratiTipIds(c.CveceId);

            for (int i = 0; i < clbTipovi.Items.Count; i++)
            {
                TipCveca t =
                    (TipCveca)clbTipovi.Items[i];

                clbTipovi.SetItemChecked(
                    i,
                    tipIds.Contains(t.TipId));
            }
        }

        private void OcistiPolja()
        {
            dgvCvece.CurrentCell = null;
            dgvCvece.ClearSelection();

            izabraniId = 0;

            txtNaziv.Clear();
            txtBoja.Clear();

            nudCena.Value = 0;
            nudKolicina.Value = 0;

            if (cmbDobavljac.Items.Count > 0)
                cmbDobavljac.SelectedIndex = 0;

            for (int i = 0; i < clbTipovi.Items.Count; i++)
            {
                clbTipovi.SetItemChecked(i, false);
            }

            txtNaziv.Focus();
        }

        private bool ValidacijaUnosa()
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
            {
                MessageBox.Show(
                    "Unesite naziv cveća.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNaziv.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtBoja.Text))
            {
                MessageBox.Show(
                    "Unesite boju.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtBoja.Focus();
                return false;
            }

            if (nudCena.Value <= 0)
            {
                MessageBox.Show(
                    "Cena mora biti veća od 0.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                nudCena.Focus();
                return false;
            }

            if (cmbDobavljac.SelectedValue == null)
            {
                MessageBox.Show(
                    "Izaberite dobavljača.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        private Cvece NapraviIzPolja()
        {
            Cvece c = new Cvece();

            c.CveceId = izabraniId;
            c.Naziv = txtNaziv.Text.Trim();
            c.Boja = txtBoja.Text.Trim();
            c.Cena = nudCena.Value;
            c.Kolicina = Convert.ToInt32(nudKolicina.Value);
            c.DobavljacId =
                Convert.ToInt32(cmbDobavljac.SelectedValue);

            return c;
        }

        private List<int> IzabraniTipovi()
        {
            List<int> ids = new List<int>();

            foreach (object item in clbTipovi.CheckedItems)
            {
                ids.Add(((TipCveca)item).TipId);
            }

            return ids;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (!ValidacijaUnosa())
                return;

            try
            {
                repo.Dodaj(
                    NapraviIzPolja(),
                    IzabraniTipovi());

                UcitajCvece();

                MessageBox.Show(
                    "Cveće je dodato.",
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
                    "Izaberite cveće iz tabele.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidacijaUnosa())
                return;

            try
            {
                repo.Izmeni(
                    NapraviIzPolja(),
                    IzabraniTipovi());

                UcitajCvece();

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
                    "Izaberite cveće iz tabele.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Da li sigurno želite da obrišete cveće?",
                "Potvrda",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (odgovor != DialogResult.Yes)
                return;

            try
            {
                repo.Obrisi(izabraniId);

                UcitajCvece();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cveće nije moguće obrisati (verovatno je već u nekoj porudžbini).\n\n"
                    + ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
