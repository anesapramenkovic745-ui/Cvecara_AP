
using Cvecara_AP.Models;
using Cvecara_AP.Repositories;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormPorudzbine : Form
    {
        private PorudzbinaRepository repo =
            new PorudzbinaRepository();

        private bool radnik;

        // Podaci za prilagođavanje veličine forme
        private Dictionary<Control, Rectangle> pocetneDimenzije =
            new Dictionary<Control, Rectangle>();

        private Dictionary<Control, float> pocetneVelicineFonta =
            new Dictionary<Control, float>();

        private Size pocetnaVelicinaForme;
        private bool rasporedSacuvan = false;

        public FormPorudzbine(bool otvorioRadnik = false)
        {
            InitializeComponent();

            radnik = otvorioRadnik;

            SacuvajRaspored(this);
            PodesiIzgledTabela();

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

            this.Resize +=
                (s, e) =>
                {
                    if (this.WindowState != FormWindowState.Minimized)
                        PodesiRaspored();
                };

            this.Load +=
                FormPorudzbine_Load;

            btnIsporuceno.Visible = radnik;

            btnStorniraj.Enabled = false;
            btnIsporuceno.Enabled = false;
        }

        // Učitavanje forme
        private void FormPorudzbine_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            PodesiRaspored();
            UcitajPorudzbine();
        }

        // Čuvanje početnog rasporeda kontrola
        private void SacuvajRaspored(Control roditelj)
        {
            if (roditelj == this)
                pocetnaVelicinaForme = this.ClientSize;

            foreach (Control kontrola in roditelj.Controls)
            {
                pocetneDimenzije[kontrola] = kontrola.Bounds;
                pocetneVelicineFonta[kontrola] =
                    kontrola.Font.Size;

                if (kontrola.HasChildren)
                    SacuvajRaspored(kontrola);
            }

            rasporedSacuvan = true;
        }

        // Prilagođavanje rasporeda veličini prozora
        private void PodesiRaspored()
        {
            if (!rasporedSacuvan ||
                pocetnaVelicinaForme.Width == 0 ||
                pocetnaVelicinaForme.Height == 0)
                return;

            float faktorX =
                (float)this.ClientSize.Width /
                pocetnaVelicinaForme.Width;

            float faktorY =
                (float)this.ClientSize.Height /
                pocetnaVelicinaForme.Height;

            foreach (var stavka in pocetneDimenzije)
            {
                Control kontrola = stavka.Key;

                if (kontrola.IsDisposed)
                    continue;

                Rectangle pocetni = stavka.Value;

                kontrola.Bounds = new Rectangle(
                    (int)(pocetni.X * faktorX),
                    (int)(pocetni.Y * faktorY),
                    (int)(pocetni.Width * faktorX),
                    (int)(pocetni.Height * faktorY)
                );

                if (pocetneVelicineFonta.ContainsKey(kontrola))
                {
                    float velicina =
                        pocetneVelicineFonta[kontrola] *
                        Math.Min(faktorX, faktorY);

                    kontrola.Font = new Font(
                        kontrola.Font.FontFamily,
                        Math.Max(7F, velicina),
                        kontrola.Font.Style
                    );
                }
            }

            PodesiVisinuRedova(dgvPorudzbine, faktorY);
            PodesiVisinuRedova(dgvStavke, faktorY);
        }

        private void PodesiVisinuRedova(
            DataGridView tabela, float faktorY)
        {
            if (tabela == null || tabela.IsDisposed)
                return;

            tabela.ColumnHeadersHeight =
                Math.Max(30, (int)(42 * faktorY));

            tabela.RowTemplate.Height =
                Math.Max(25, (int)(38 * faktorY));

            foreach (DataGridViewRow red in tabela.Rows)
            {
                red.Height = Math.Max(
                    25, (int)(38 * faktorY));
            }
        }

        // Ružičasti izgled tabela
        private void PodesiIzgledTabela()
        {
            PodesiIzgledJedneTabele(dgvPorudzbine);
            PodesiIzgledJedneTabele(dgvStavke);
        }

        private void PodesiIzgledJedneTabele(
            DataGridView tabela)
        {
            tabela.BackgroundColor = Color.White;
            tabela.BorderStyle = BorderStyle.None;
            tabela.EnableHeadersVisualStyles = false;

            tabela.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(176, 42, 96);

            tabela.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            tabela.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            tabela.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            tabela.DefaultCellStyle.BackColor = Color.White;

            tabela.DefaultCellStyle.ForeColor =
                Color.FromArgb(60, 40, 50);

            tabela.DefaultCellStyle.Font =
                new Font("Segoe UI", 10F);

            tabela.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(235, 190, 210);

            tabela.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(60, 40, 50);

            tabela.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(253, 240, 245);

            tabela.GridColor =
                Color.FromArgb(240, 220, 230);

            tabela.ColumnHeadersHeight = 42;
            tabela.RowTemplate.Height = 38;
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

                PodesiKolonePorudzbina();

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

        // Podešavanje naziva kolona
        private void PodesiKolonePorudzbina()
        {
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

                PodesiIzgledJedneTabele(dgvStavke);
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
