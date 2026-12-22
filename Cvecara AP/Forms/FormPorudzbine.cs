
using Cvecara_AP.Models;
using Cvecara_AP.Repositories;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormPorudzbine : Form
    {
        private PorudzbinaRepository repo =
            new PorudzbinaRepository();

        private bool radnik;

        public FormPorudzbine(bool otvorioRadnik = false)
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            radnik = otvorioRadnik;

            dgvPorudzbine.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvPorudzbine.MultiSelect = false;

            cmbSortiranje.Items.Clear();
            cmbSortiranje.Items.Add("Podrazumevani redosled");
            cmbSortiranje.Items.Add("Najnovije prvo");
            cmbSortiranje.Items.Add("Najstarije prvo");
            cmbSortiranje.Items.Add("Najskuplje prvo");
            cmbSortiranje.Items.Add("Najjeftinije prvo");
            cmbSortiranje.Items.Add("Samo aktivne porudžbine");

            cmbSortiranje.SelectedIndex = 0;

            cmbSortiranje.SelectedIndexChanged +=
                (s, e) => UcitajPorudzbine();

            btnPretrazi.Click +=
                (s, e) => UcitajPorudzbine();

            btnPrikaziSve.Click +=
                btnPrikaziSve_Click;

            btnStorniraj.Click +=
                btnStorniraj_Click;

            btnIsporuceno.Click +=
                btnIsporuceno_Click;

            dgvPorudzbine.SelectionChanged +=
                dgvPorudzbine_SelectionChanged;

            this.AcceptButton = btnPretrazi;

            this.Load +=
                (s, e) => UcitajPorudzbine();

            btnIsporuceno.Visible = radnik;

            btnStorniraj.Enabled = false;
            btnIsporuceno.Enabled = false;
        }

        // Učitavanje porudžbina
        private void UcitajPorudzbine()
        {
            try
            {
                DateTime? od = dtpOd.Checked
                    ? dtpOd.Value.Date
                    : (DateTime?)null;

                DateTime? doDatuma = dtpDo.Checked
                    ? dtpDo.Value.Date
                    : (DateTime?)null;

                var lista = repo.Pretrazi(
                    txtPretraga.Text,
                    od,
                    doDatuma);

                // Sortiranje i filtriranje
                switch (cmbSortiranje.SelectedIndex)
                {
                    case 1:
                        lista = lista
                            .OrderByDescending(p => p.Datum)
                            .ToList();
                        break;

                    case 2:
                        lista = lista
                            .OrderBy(p => p.Datum)
                            .ToList();
                        break;

                    case 3:
                        lista = lista
                            .OrderByDescending(p => p.UkupnaCena)
                            .ToList();
                        break;

                    case 4:
                        lista = lista
                            .OrderBy(p => p.UkupnaCena)
                            .ToList();
                        break;

                    case 5:
                        lista = lista
                            .Where(p => p.Status == "AKTIVNA")
                            .OrderByDescending(p => p.Datum)
                            .ToList();
                        break;

                    default:
                        lista = lista
                            .OrderBy(p => p.PorudzbinaId)
                            .ToList();
                        break;
                }

                dgvPorudzbine.DataSource = null;
                dgvPorudzbine.DataSource = lista;

                if (dgvPorudzbine.Columns["PorudzbinaId"] != null)
                {
                    dgvPorudzbine.Columns["PorudzbinaId"].HeaderText =
                        "Br. porudžbine";
                }

                if (dgvPorudzbine.Columns["Kupac"] != null)
                {
                    dgvPorudzbine.Columns["Kupac"].HeaderText =
                        "Kupac";
                }

                if (dgvPorudzbine.Columns["Datum"] != null)
                {
                    dgvPorudzbine.Columns["Datum"].HeaderText =
                        "Datum porudžbine";

                    dgvPorudzbine.Columns["Datum"]
                        .DefaultCellStyle.Format = "dd.MM.yyyy.";
                }

                if (dgvPorudzbine.Columns["DatumIsporuke"] != null)
                {
                    dgvPorudzbine.Columns["DatumIsporuke"].HeaderText =
                        "Datum isporuke";

                    dgvPorudzbine.Columns["DatumIsporuke"]
                        .DefaultCellStyle.Format = "dd.MM.yyyy.";
                }

                if (dgvPorudzbine.Columns["UkupnaCena"] != null)
                {
                    dgvPorudzbine.Columns["UkupnaCena"].HeaderText =
                        "Ukupno (RSD)";

                    dgvPorudzbine.Columns["UkupnaCena"]
                        .DefaultCellStyle.Format = "N2";
                }

                if (dgvPorudzbine.Columns["Status"] != null)
                {
                    dgvPorudzbine.Columns["Status"].HeaderText =
                        "Status";
                }

                dgvPorudzbine.ClearSelection();
                dgvPorudzbine.CurrentCell = null;

                OcistiStavke();

                btnStorniraj.Enabled = false;
                btnIsporuceno.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri učitavanju porudžbina:\n" +
                    ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Prikaz svih porudžbina
        private void btnPrikaziSve_Click(
            object sender, EventArgs e)
        {
            txtPretraga.Clear();

            dtpOd.Checked = false;
            dtpDo.Checked = false;

            cmbSortiranje.SelectedIndex = 0;

            UcitajPorudzbine();
        }

        // Kada se izabere porudžbina
        private void dgvPorudzbine_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvPorudzbine.SelectedRows.Count == 0)
            {
                OcistiStavke();

                btnStorniraj.Enabled = false;
                btnIsporuceno.Enabled = false;

                return;
            }

            PrikaziStavke();

            Porudzbina p =
                dgvPorudzbine.SelectedRows[0].DataBoundItem
                as Porudzbina;

            bool aktivna = p != null &&
                           p.Status == "AKTIVNA";

            btnStorniraj.Enabled = aktivna;
            btnIsporuceno.Enabled = radnik && aktivna;
        }

        // Prikaz stavki izabrane porudžbine
        private void PrikaziStavke()
        {
            if (dgvPorudzbine.SelectedRows.Count == 0)
            {
                OcistiStavke();
                return;
            }

            Porudzbina p =
                dgvPorudzbine.SelectedRows[0].DataBoundItem
                as Porudzbina;

            if (p == null)
            {
                OcistiStavke();
                return;
            }

            try
            {
                dgvStavke.DataSource =
                    repo.VratiStavke(p.PorudzbinaId);

                if (dgvStavke.Columns["Naziv"] != null)
                    dgvStavke.Columns["Naziv"].HeaderText =
                        "Cveće";

                if (dgvStavke.Columns["Boja"] != null)
                    dgvStavke.Columns["Boja"].HeaderText =
                        "Boja";

                if (dgvStavke.Columns["Kolicina"] != null)
                    dgvStavke.Columns["Kolicina"].HeaderText =
                        "Količina";

                if (dgvStavke.Columns["CenaPoJedinici"] != null)
                {
                    dgvStavke.Columns["CenaPoJedinici"].HeaderText =
                        "Cena po komadu";

                    dgvStavke.Columns["CenaPoJedinici"]
                        .DefaultCellStyle.Format = "N2";
                }

                if (dgvStavke.Columns["Iznos"] != null)
                {
                    dgvStavke.Columns["Iznos"].HeaderText =
                        "Ukupno";

                    dgvStavke.Columns["Iznos"]
                        .DefaultCellStyle.Format = "N2";
                }

                lblStavke.Text =
                    "Stavke porudžbine br. " +
                    p.PorudzbinaId;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri učitavanju stavki:\n" +
                    ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Storniranje porudžbine
        private void btnStorniraj_Click(
            object sender, EventArgs e)
        {
            if (dgvPorudzbine.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Prvo izaberite porudžbinu koju želite da stornirate.",
                    "Obaveštenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            Porudzbina p =
                dgvPorudzbine.SelectedRows[0].DataBoundItem
                as Porudzbina;

            if (p == null)
                return;

            if (p.Status != "AKTIVNA")
            {
                MessageBox.Show(
                    "Možete stornirati samo aktivnu porudžbinu.",
                    "Obaveštenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Da li ste sigurni da želite da stornirate račun broj " +
                p.PorudzbinaId + "?\n\n" +
                "Poručeno cveće biće vraćeno na stanje.",
                "Potvrda storniranja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (odgovor != DialogResult.Yes)
                return;

            try
            {
                repo.Storniraj(p.PorudzbinaId);

                MessageBox.Show(
                    "Račun je uspešno storniran.\n" +
                    "Količine cveća vraćene su na stanje.",
                    "Uspešna stornacija",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                UcitajPorudzbine();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška prilikom storniranja:\n" +
                    ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Označavanje porudžbine kao isporučene
        private void btnIsporuceno_Click(
            object sender, EventArgs e)
        {
            if (!radnik)
                return;

            if (dgvPorudzbine.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Prvo izaberite porudžbinu.",
                    "Obaveštenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            Porudzbina p =
                dgvPorudzbine.SelectedRows[0].DataBoundItem
                as Porudzbina;

            if (p == null)
                return;

            if (p.Status != "AKTIVNA")
            {
                MessageBox.Show(
                    "Samo aktivna porudžbina može biti označena kao isporučena.",
                    "Obaveštenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Da li je porudžbina broj " +
                p.PorudzbinaId +
                " uspešno isporučena?",
                "Potvrda isporuke",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (odgovor != DialogResult.Yes)
                return;

            try
            {
                repo.OznaciKaoIsporucenu(p.PorudzbinaId);

                MessageBox.Show(
                    "Porudžbina je uspešno označena kao isporučena.",
                    "Uspešna isporuka",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                UcitajPorudzbine();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška prilikom označavanja isporuke:\n" +
                    ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Brisanje prikaza stavki
        private void OcistiStavke()
        {
            dgvStavke.DataSource = null;
            dgvStavke.ClearSelection();

            lblStavke.Text =
                "Stavke izabrane porudžbine";
        }
    }
}
