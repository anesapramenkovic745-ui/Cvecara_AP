
using Cvecara_AP.Models;
using Cvecara_AP.Repositories;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormTipovi : Form
    {
        private TipCvecaRepository repo = new TipCvecaRepository();
        private int izabraniId = 0;
        private bool ignorisiSelekciju = false;

        public FormTipovi()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            btnDodaj.Click += btnDodaj_Click;
            btnIzmeni.Click += btnIzmeni_Click;
            btnObrisi.Click += btnObrisi_Click;
            btnOcisti.Click += (s, e) => OcistiPolja();

            dgvTipovi.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvTipovi.MultiSelect = false;

            dgvTipovi.SelectionChanged +=
                dgvTipovi_SelectionChanged;

            this.Resize += (s, e) =>
            {
                if (this.WindowState != FormWindowState.Minimized)
                    PodesiRaspored();
            };

            this.Load += FormTipovi_Load;
        }

        // Učitavanje forme
        private void FormTipovi_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            PodesiRaspored();
            UcitajTipove();
        }

        // Prilagođavanje rasporeda veličini prozora
        private void PodesiRaspored()
        {
            int sirina = this.ClientSize.Width;
            int visina = this.ClientSize.Height;

            if (sirina < 500 || visina < 400)
                return;

            int margina = 30;
            int razmak = 30;

            int sirinaPanel = Math.Max(
                260,
                Math.Min(340, (int)(sirina * 0.27))
            );

            int sirinaTabele =
                sirina - margina * 2 - razmak - sirinaPanel;

            int vrhTabele = 110;
            int visinaTabele = visina - vrhTabele - 35;

            int xTabele = margina;
            int xPanel = xTabele + sirinaTabele + razmak;

            // Centriranje naslova
            lblNaslov.Location = new Point(
                (sirina - lblNaslov.Width) / 2,
                22
            );

            // Tabela
            dgvTipovi.Location = new Point(
                xTabele,
                vrhTabele
            );

            dgvTipovi.Size = new Size(
                sirinaTabele,
                Math.Max(250, visinaTabele)
            );

            // Desni deo forme
            lblNaziv.Location = new Point(
                xPanel,
                vrhTabele + 25
            );

            txtNaziv.Location = new Point(
                xPanel,
                vrhTabele + 55
            );

            txtNaziv.Size = new Size(
                sirinaPanel,
                32
            );

            // Dugmad
            int razmakDugmadi = 12;
            int sirinaDugmeta =
                (sirinaPanel - razmakDugmadi) / 2;

            int visinaDugmeta = 44;
            int yDugmadi = vrhTabele + 115;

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
                yDugmadi + visinaDugmeta + 14
            );

            btnObrisi.Size = new Size(
                sirinaDugmeta,
                visinaDugmeta
            );

            btnOcisti.Location = new Point(
                xPanel + sirinaDugmeta + razmakDugmadi,
                yDugmadi + visinaDugmeta + 14
            );

            btnOcisti.Size = new Size(
                sirinaDugmeta,
                visinaDugmeta
            );
        }

        // Učitavanje tipova cveća
        private void UcitajTipove()
        {
            try
            {
                ignorisiSelekciju = true;

                dgvTipovi.DataSource = null;
                dgvTipovi.DataSource = repo.VratiSve();

                if (dgvTipovi.Columns["TipId"] != null)
                    dgvTipovi.Columns["TipId"].Visible = false;

                if (dgvTipovi.Columns["Naziv"] != null)
                    dgvTipovi.Columns["Naziv"].HeaderText = "Naziv tipa";

                PodesiIzgledTabele();

                dgvTipovi.ClearSelection();
                dgvTipovi.CurrentCell = null;

                OcistiPolja();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri učitavanju:\n" + ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                ignorisiSelekciju = false;
            }
        }

        // Izgled tabele kao na FormPorudzbine
        private void PodesiIzgledTabele()
        {
            dgvTipovi.BackgroundColor = Color.White;
            dgvTipovi.BorderStyle = BorderStyle.None;
            dgvTipovi.EnableHeadersVisualStyles = false;

            dgvTipovi.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(176, 42, 96);

            dgvTipovi.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvTipovi.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvTipovi.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvTipovi.DefaultCellStyle.BackColor =
                Color.White;

            dgvTipovi.DefaultCellStyle.ForeColor =
                Color.FromArgb(60, 40, 50);

            dgvTipovi.DefaultCellStyle.Font =
                new Font("Segoe UI", 10F);

            dgvTipovi.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(235, 190, 210);

            dgvTipovi.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(60, 40, 50);

            dgvTipovi.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(253, 240, 245);

            dgvTipovi.GridColor =
                Color.FromArgb(240, 220, 230);

            dgvTipovi.ColumnHeadersHeight = 42;
            dgvTipovi.RowTemplate.Height = 38;

            dgvTipovi.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

            dgvTipovi.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
        }

        // Izbor reda u tabeli
        private void dgvTipovi_SelectionChanged(
            object sender, EventArgs e)
        {
            if (ignorisiSelekciju)
                return;

            if (dgvTipovi.SelectedRows.Count == 0)
                return;

            if (dgvTipovi.CurrentRow == null)
                return;

            TipCveca t =
                dgvTipovi.CurrentRow.DataBoundItem as TipCveca;

            if (t == null)
                return;

            izabraniId = t.TipId;
            txtNaziv.Text = t.Naziv;
        }

        // Čišćenje polja
        private void OcistiPolja()
        {
            ignorisiSelekciju = true;

            izabraniId = 0;
            txtNaziv.Clear();

            dgvTipovi.ClearSelection();
            dgvTipovi.CurrentCell = null;

            ignorisiSelekciju = false;

            txtNaziv.Focus();
        }

        // Provera unosa
        private bool ValidacijaUnosa()
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
            {
                MessageBox.Show(
                    "Unesite naziv tipa.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtNaziv.Focus();
                return false;
            }

            return true;
        }

        // Kreiranje objekta iz polja
        private TipCveca NapraviIzPolja()
        {
            TipCveca t = new TipCveca();

            t.TipId = izabraniId;
            t.Naziv = txtNaziv.Text.Trim();

            return t;
        }

        // Dodavanje
        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (!ValidacijaUnosa())
                return;

            try
            {
                repo.Dodaj(NapraviIzPolja());

                UcitajTipove();

                MessageBox.Show(
                    "Tip je dodat.",
                    "Uspeh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (MySqlException ex)
            {
                PrikaziGresku(ex, "dodavanju");
            }
        }

        // Izmena
        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (izabraniId == 0)
            {
                MessageBox.Show(
                    "Izaberite tip iz tabele.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!ValidacijaUnosa())
                return;

            try
            {
                repo.Izmeni(NapraviIzPolja());

                UcitajTipove();

                MessageBox.Show(
                    "Tip je izmenjen.",
                    "Uspeh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (MySqlException ex)
            {
                PrikaziGresku(ex, "izmeni");
            }
        }

        // Brisanje
        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (izabraniId == 0)
            {
                MessageBox.Show(
                    "Izaberite tip iz tabele.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Da li sigurno želite da obrišete tip?",
                "Potvrda",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (odgovor != DialogResult.Yes)
                return;

            try
            {
                repo.Obrisi(izabraniId);

                UcitajTipove();

                MessageBox.Show(
                    "Tip je obrisan.",
                    "Uspeh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Tip nije moguće obrisati (verovatno je dodeljen nekom cveću).\n\n" +
                    ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Prikaz greške
        private void PrikaziGresku(MySqlException ex, string akcija)
        {
            if (ex.Number == 1062)
            {
                MessageBox.Show(
                    "Tip sa tim nazivom već postoji.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            else
            {
                MessageBox.Show(
                    "Greška pri " + akcija + ":\n" + ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
