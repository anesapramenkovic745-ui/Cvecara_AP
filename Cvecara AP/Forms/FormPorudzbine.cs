
using Cvecara_AP.Models;
using Cvecara_AP.Repositories;
using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormPorudzbine : Form
    {
        private PorudzbinaRepository repo = new PorudzbinaRepository();

        private ComboBox cmbSortiranje;
        private Label lblSortiranje;

        public FormPorudzbine()
        {
            InitializeComponent();

            dgvPorudzbine.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvPorudzbine.MultiSelect = false;

            // Kreiranje sortiranja automatski preko koda
            KreirajSortiranje();

            btnPretrazi.Click += (s, e) => UcitajPorudzbine();
            btnPrikaziSve.Click += btnPrikaziSve_Click;

            dgvPorudzbine.SelectionChanged +=
                dgvPorudzbine_SelectionChanged;

            this.AcceptButton = btnPretrazi;

            this.Load += (s, e) => UcitajPorudzbine();
        }

        private void KreirajSortiranje()
        {
            lblSortiranje = new Label();

            lblSortiranje.Text = "Sortiraj porudžbine:";
            lblSortiranje.AutoSize = true;
            lblSortiranje.Location =
                new Point(20, 20);

            cmbSortiranje = new ComboBox();

            cmbSortiranje.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbSortiranje.Items.Add("Podrazumevani redosled");
            cmbSortiranje.Items.Add("Najnovije prvo");
            cmbSortiranje.Items.Add("Najstarije prvo");
            cmbSortiranje.Items.Add("Najskuplje prvo");
            cmbSortiranje.Items.Add("Najjeftinije prvo");

            cmbSortiranje.SelectedIndex = 0;

            cmbSortiranje.Size = new Size(190, 25);

            cmbSortiranje.Location =
     new Point(150, 15);

            cmbSortiranje.SelectedIndexChanged +=
                (s, e) => UcitajPorudzbine();

            lblSortiranje.BringToFront();
            cmbSortiranje.BringToFront();

            this.Controls.Add(lblSortiranje);
            this.Controls.Add(cmbSortiranje);
        }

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

                // Preuzimanje porudžbina uz postojeću pretragu
                var lista =
                    repo.Pretrazi(txtPretraga.Text, od, doDatuma);

                // Sortiranje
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

                    default:
                        // Podrazumevani redosled iz baze
                        break;
                }

                dgvPorudzbine.DataSource = lista;

                if (dgvPorudzbine.Columns["PorudzbinaId"] != null)
                    dgvPorudzbine.Columns["PorudzbinaId"].HeaderText =
                        "Br. porudžbine";

                if (dgvPorudzbine.Columns["Datum"] != null)
                {
                    dgvPorudzbine.Columns["Datum"].HeaderText =
                        "Datum";

                    dgvPorudzbine.Columns["Datum"]
                        .DefaultCellStyle.Format = "dd.MM.yyyy";
                }

                if (dgvPorudzbine.Columns["UkupnaCena"] != null)
                {
                    dgvPorudzbine.Columns["UkupnaCena"].HeaderText =
                        "Ukupno (RSD)";

                    dgvPorudzbine.Columns["UkupnaCena"]
                        .DefaultCellStyle.Format = "N2";
                }

                // Uklanjanje automatski izabranog reda
                dgvPorudzbine.ClearSelection();
                dgvPorudzbine.CurrentCell = null;

                // Prazne stavke nakon učitavanja i pretrage
                OcistiStavke();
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

        private void btnPrikaziSve_Click(object sender, EventArgs e)
        {
            txtPretraga.Clear();

            dtpOd.Checked = false;
            dtpDo.Checked = false;

            UcitajPorudzbine();
        }

        private void dgvPorudzbine_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvPorudzbine.SelectedRows.Count == 0)
            {
                OcistiStavke();
                return;
            }

            PrikaziStavke();
        }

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
                    dgvStavke.Columns["Naziv"].HeaderText = "Cveće";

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
                    dgvStavke.Columns["Iznos"]
                        .DefaultCellStyle.Format = "N2";

                lblStavke.Text =
                    "Stavke porudžbine br. " + p.PorudzbinaId;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri učitavanju stavki:\n" + ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OcistiStavke()
        {
            dgvStavke.DataSource = null;
            dgvStavke.ClearSelection();

            lblStavke.Text = "Stavke izabrane porudžbine";
        }
    }
}
