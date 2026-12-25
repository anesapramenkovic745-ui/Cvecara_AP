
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

        public FormCvece()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1000, 650);

            PodesiFontove();
            PodesiIzgledTabele();

            dgvCvece.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCvece.MultiSelect = false;

            cmbSortiranje.Items.Clear();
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

            this.Resize += (s, e) =>
            {
                if (this.WindowState != FormWindowState.Minimized)
                    PodesiRaspored();
            };

            this.Load += FormCvece_Load;
        }

        // Fontovi kao na ostalim formama
        private void PodesiFontove()
        {
            lblNaslov.Font =
                new Font("Georgia", 24F, FontStyle.Bold);

            lblNaslov.ForeColor =
                Color.FromArgb(176, 42, 96);

            lblSortiranje.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            lblSortiranje.ForeColor =
                Color.FromArgb(90, 55, 70);

            lblNaziv.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            lblBoja.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            lblCena.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            lblKolicina.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            lblDobavljac.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            lblTipovi.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            Color bojaTeksta =
                Color.FromArgb(90, 55, 70);

            lblNaziv.ForeColor = bojaTeksta;
            lblBoja.ForeColor = bojaTeksta;
            lblCena.ForeColor = bojaTeksta;
            lblKolicina.ForeColor = bojaTeksta;
            lblDobavljac.ForeColor = bojaTeksta;
            lblTipovi.ForeColor = bojaTeksta;

            txtNaziv.Font = new Font("Segoe UI", 10F);
            txtBoja.Font = new Font("Segoe UI", 10F);

            nudCena.Font = new Font("Segoe UI", 10F);
            nudKolicina.Font = new Font("Segoe UI", 10F);

            cmbDobavljac.Font = new Font("Segoe UI", 10F);
            cmbSortiranje.Font = new Font("Segoe UI", 10F);

            clbTipovi.Font = new Font("Segoe UI", 10F);

            PodesiDugme(
                btnDodaj,
                Color.FromArgb(176, 42, 96));

            PodesiDugme(
                btnIzmeni,
                Color.FromArgb(176, 42, 96));

            PodesiDugme(
                btnObrisi,
                Color.FromArgb(135, 110, 120));

            PodesiDugme(
                btnOcisti,
                Color.FromArgb(135, 110, 120));
        }

        // Izgled dugmadi
        private void PodesiDugme(Button dugme, Color boja)
        {
            dugme.BackColor = boja;
            dugme.ForeColor = Color.White;

            dugme.FlatStyle = FlatStyle.Flat;
            dugme.FlatAppearance.BorderSize = 0;

            dugme.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dugme.UseVisualStyleBackColor = false;
        }

        // Prilagođavanje rasporeda veličini prozora
        private void PodesiRaspored()
        {
            int sirina = this.ClientSize.Width;
            int visina = this.ClientSize.Height;

            if (sirina < 700 || visina < 500)
                return;

            int margina = 30;
            int razmak = 30;

            int sirinaPanel = Math.Max(
                330,
                Math.Min(410, (int)(sirina * 0.32))
            );

            int sirinaTabele =
                sirina - margina * 2 - razmak - sirinaPanel;

            if (sirinaTabele < 350)
                sirinaTabele = 350;

            int xTabele = margina;
            int xPanel = xTabele + sirinaTabele + razmak;

            int vrhTabele = 145;
            int visinaTabele = visina - vrhTabele - 30;

            // Naslov centriran
            lblNaslov.Location = new Point(
                (sirina - lblNaslov.Width) / 2,
                22
            );

            // Sortiranje iznad tabele
            lblSortiranje.Location = new Point(
                xTabele,
                100
            );

            cmbSortiranje.Location = new Point(
                xTabele + 125,
                95
            );

            cmbSortiranje.Size = new Size(
                Math.Min(250, sirinaTabele - 130),
                30
            );

            // Tabela cveća
            dgvCvece.Location = new Point(
                xTabele,
                vrhTabele
            );

            dgvCvece.Size = new Size(
                sirinaTabele,
                Math.Max(250, visinaTabele)
            );

            // Polja za unos
            int sirinaPolja = sirinaPanel;
            int y = vrhTabele + 5;
            int razmakPolja = 64;

            PostaviPolje(lblNaziv, txtNaziv, xPanel, y, sirinaPolja);
            y += razmakPolja;

            PostaviPolje(lblBoja, txtBoja, xPanel, y, sirinaPolja);
            y += razmakPolja;

            PostaviPolje(lblCena, nudCena, xPanel, y, sirinaPolja);
            y += razmakPolja;

            PostaviPolje(lblKolicina, nudKolicina, xPanel, y, sirinaPolja);
            y += razmakPolja;

            PostaviPolje(lblDobavljac, cmbDobavljac, xPanel, y, sirinaPolja);
            y += razmakPolja;

            // Tipovi cveća
            lblTipovi.Location = new Point(xPanel, y);

            clbTipovi.Location = new Point(
                xPanel,
                y + 25
            );

            int preostalaVisina =
                visina - (y + 25) - 125;

            clbTipovi.Size = new Size(
                sirinaPolja,
                Math.Max(65, Math.Min(115, preostalaVisina))
            );

            // Dugmad
            int razmakDugmadi = 12;
            int sirinaDugmeta =
                (sirinaPanel - razmakDugmadi) / 2;

            int visinaDugmeta = 42;
            int yDugmadi = clbTipovi.Bottom + 15;

            btnDodaj.Location = new Point(
                xPanel,
                yDugmadi
            );

            btnDodaj.Size = new Size(
                sirinaDugmeta,
                visinaDugmeta
            );

            btnIzmeni.Location = new Point(
                xPanel + sirinaDugmeta + razmakDugmadi,
                yDugmadi
            );

            btnIzmeni.Size = new Size(
                sirinaDugmeta,
                visinaDugmeta
            );

            btnObrisi.Location = new Point(
                xPanel,
                yDugmadi + visinaDugmeta + 10
            );

            btnObrisi.Size = new Size(
                sirinaDugmeta,
                visinaDugmeta
            );

            btnOcisti.Location = new Point(
                xPanel + sirinaDugmeta + razmakDugmadi,
                yDugmadi + visinaDugmeta + 10
            );

            btnOcisti.Size = new Size(
                sirinaDugmeta,
                visinaDugmeta
            );
        }

        // Postavljanje jednog polja i njegove oznake
        private void PostaviPolje(
            Label label,
            Control polje,
            int x,
            int y,
            int sirina)
        {
            label.Location = new Point(x, y);
            polje.Location = new Point(x, y + 23);

            polje.Size = new Size(sirina, 30);
        }

        // Učitavanje forme
        private void FormCvece_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            PodesiRaspored();

            try
            {
                cmbDobavljac.DataSource =
                    dobavljacRepo.VratiSve();

                cmbDobavljac.DisplayMember = "Naziv";
                cmbDobavljac.ValueMember = "DobavljacId";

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

        // Promena sortiranja
        private void cmbSortiranje_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (!inicijalizovano)
                return;

            UcitajCvece();
        }

        // Učitavanje cveća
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

                dgvCvece.DataSource = null;
                dgvCvece.DataSource = lista;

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
                    dgvCvece.Columns["Cena"].HeaderText = "Cena";
                    dgvCvece.Columns["Cena"].FillWeight = 40;

                    dgvCvece.Columns["Cena"]
                        .DefaultCellStyle.Format = "N2";
                }

                if (dgvCvece.Columns["Dobavljac"] != null)
                    dgvCvece.Columns["Dobavljac"].HeaderText =
                        "Dobavljač";

                if (dgvCvece.Columns["Tipovi"] != null)
                    dgvCvece.Columns["Tipovi"].FillWeight = 120;

                PodesiIzgledTabele();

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

        // Izgled tabele kao na FormPorudzbine
        private void PodesiIzgledTabele()
        {
            dgvCvece.BackgroundColor = Color.White;
            dgvCvece.BorderStyle = BorderStyle.None;
            dgvCvece.EnableHeadersVisualStyles = false;

            dgvCvece.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(176, 42, 96);

            dgvCvece.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvCvece.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvCvece.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvCvece.DefaultCellStyle.BackColor = Color.White;

            dgvCvece.DefaultCellStyle.ForeColor =
                Color.FromArgb(60, 40, 50);

            dgvCvece.DefaultCellStyle.Font =
                new Font("Segoe UI", 10F);

            dgvCvece.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(235, 190, 210);

            dgvCvece.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(60, 40, 50);

            dgvCvece.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(253, 240, 245);

            dgvCvece.GridColor =
                Color.FromArgb(240, 220, 230);

            dgvCvece.ColumnHeadersHeight = 42;
            dgvCvece.RowTemplate.Height = 38;

            dgvCvece.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

            dgvCvece.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvCvece.RowHeadersVisible = false;
        }

        // Izbor cveća iz tabele
        private void dgvCvece_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvCvece.SelectedRows.Count == 0)
                return;

            if (dgvCvece.CurrentRow == null)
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

        // Čišćenje polja
        private void OcistiPolja()
        {
            izabraniId = 0;

            dgvCvece.ClearSelection();
            dgvCvece.CurrentCell = null;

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

        // Validacija unosa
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

        // Kreiranje objekta cveća iz polja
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

        // Lista izabranih tipova
        private List<int> IzabraniTipovi()
        {
            List<int> ids = new List<int>();

            foreach (object item in clbTipovi.CheckedItems)
            {
                ids.Add(((TipCveca)item).TipId);
            }

            return ids;
        }

        // Dodavanje cveća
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

        // Izmena cveća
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

        // Brisanje cveća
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
