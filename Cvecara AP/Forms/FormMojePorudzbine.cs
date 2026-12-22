using Cvecara_AP.Data;
using Cvecara_AP.Models;
using Cvecara_AP.Repositories;
using System;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormMojePorudzbine : Form
    {
        private PorudzbinaRepository repo = new PorudzbinaRepository();

        public FormMojePorudzbine()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            dgvPorudzbine.CellClick += (s, e) => PrikaziStavke();
            this.Load += (s, e) => UcitajPorudzbine();
            this.Shown += (s, e) => OcistiIzbor();
        }

        private void UcitajPorudzbine()
        {
            int? kupacId = Sesija.TrenutniKorisnik.KupacId;
            if (kupacId == null)
            {
                MessageBox.Show("Ovaj nalog nije povezan sa kupcem.", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                dgvPorudzbine.DataSource = repo.VratiZaKupca(kupacId.Value);

                dgvPorudzbine.Columns["Kupac"].Visible = false;
                dgvPorudzbine.Columns["PorudzbinaId"].HeaderText = "Br. porudžbine";
                dgvPorudzbine.Columns["Datum"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvPorudzbine.Columns["UkupnaCena"].HeaderText = "Ukupno (RSD)";
                dgvPorudzbine.Columns["UkupnaCena"].DefaultCellStyle.Format = "N2";

                dgvPorudzbine.ClearSelection();
                dgvPorudzbine.CurrentCell = null;
                dgvStavke.DataSource = null;

                if (dgvPorudzbine.Rows.Count == 0)
                    lblStavke.Text = "Još nemate porudžbina.";
                else
                    lblStavke.Text = "Kliknite na porudžbinu da vidite kupljeno cveće.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju:\n" + ex.Message, "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void OcistiIzbor()
        {
            dgvPorudzbine.ClearSelection();
            dgvPorudzbine.CurrentCell = null;
            dgvStavke.DataSource = null;

            if (dgvPorudzbine.Rows.Count > 0)
                lblStavke.Text = "Kliknite na porudžbinu da vidite kupljeno cveće.";
        }
        private void PrikaziStavke()
        {
            if (dgvPorudzbine.CurrentRow == null)
            {
                dgvStavke.DataSource = null;
                return;
            }

            Porudzbina p = dgvPorudzbine.CurrentRow.DataBoundItem as Porudzbina;
            if (p == null) return;

            try
            {
                dgvStavke.DataSource = repo.VratiStavke(p.PorudzbinaId);

                dgvStavke.Columns["Naziv"].HeaderText = "Cveće";
                dgvStavke.Columns["Kolicina"].HeaderText = "Količina";
                dgvStavke.Columns["CenaPoJedinici"].HeaderText = "Cena po komadu";
                dgvStavke.Columns["CenaPoJedinici"].DefaultCellStyle.Format = "N2";
                dgvStavke.Columns["Iznos"].DefaultCellStyle.Format = "N2";

                lblStavke.Text = "Kupljeno cveće u porudžbini br. " + p.PorudzbinaId;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju stavki:\n" + ex.Message, "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}