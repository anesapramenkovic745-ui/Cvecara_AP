
using Cvecara_AP.Models;
using Cvecara_AP.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormNovaPorudzbina : Form
    {
        private CveceRepository repo = new CveceRepository();
        private TipCvecaRepository tipRepo = new TipCvecaRepository();
        private KorisnikRepository korisnikRepo = new KorisnikRepository();
        private PorudzbinaRepository porudzbinaRepo = new PorudzbinaRepository();

        private BindingList<StavkaKorpe> korpa =
            new BindingList<StavkaKorpe>();

        public FormNovaPorudzbina()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            btnPretrazi.Click += (s, e) => UcitajPonudu();
            btnPonisti.Click += btnPonisti_Click;
            btnDodajUKorpu.Click += btnDodajUKorpu_Click;
            btnUkloni.Click += btnUkloni_Click;
            btnPotvrdi.Click += btnPotvrdi_Click;

            chkAnoniman.CheckedChanged +=
                (s, e) => cmbKupac.Enabled = !chkAnoniman.Checked;

            korpa.ListChanged += (s, e) => OsveziUkupno();

            this.AcceptButton = btnPretrazi;
            this.Load += FormNovaPorudzbina_Load;
        }

        private void FormNovaPorudzbina_Load(object sender, EventArgs e)
        {
            try
            {
                dtpDatumIsporuke.MinDate = DateTime.Today;
                dtpDatumIsporuke.Value = DateTime.Today;
                dtpDatumIsporuke.Format = DateTimePickerFormat.Custom;
                dtpDatumIsporuke.CustomFormat = "dd.MM.yyyy.";

                cmbKupac.DataSource = korisnikRepo.VratiSve("KUPAC");

                chkAnoniman.Checked = false;
                cmbKupac.Enabled = true;

                List<TipCveca> tipovi = tipRepo.VratiSve();
                tipovi.Insert(0, new TipCveca(0, "Svi tipovi"));

                cmbTip.DataSource = tipovi;
                cmbTip.DisplayMember = "Naziv";
                cmbTip.ValueMember = "TipId";

                dgvKorpa.DataSource = korpa;

                dgvKorpa.Columns["CveceId"].Visible = false;
                dgvKorpa.Columns["Cena"].HeaderText = "Cena (RSD)";
                dgvKorpa.Columns["Cena"].DefaultCellStyle.Format = "N2";
                dgvKorpa.Columns["Iznos"].HeaderText = "Iznos (RSD)";
                dgvKorpa.Columns["Iznos"].DefaultCellStyle.Format = "N2";
                dgvKorpa.Columns["Kolicina"].HeaderText = "Količina";

                UcitajPonudu();
                OsveziUkupno();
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

        private void UcitajPonudu()
        {
            if (nudCenaDo.Value > 0 &&
                nudCenaOd.Value > nudCenaDo.Value)
            {
                MessageBox.Show(
                    "Cena \"od\" ne može biti veća od cene \"do\".",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                int tipId = Convert.ToInt32(cmbTip.SelectedValue);

                dgvPonuda.DataSource = repo.Pretrazi(
                    txtNaziv.Text,
                    txtBoja.Text,
                    nudCenaOd.Value,
                    nudCenaDo.Value,
                    tipId);

                dgvPonuda.Columns["CveceId"].Visible = false;
                dgvPonuda.Columns["Dobavljac"].Visible = false;

                dgvPonuda.Columns["Cena"].HeaderText = "Cena (RSD)";
                dgvPonuda.Columns["Cena"].DefaultCellStyle.Format = "N2";
                dgvPonuda.Columns["Kolicina"].HeaderText = "Na stanju";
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

        private void btnPonisti_Click(object sender, EventArgs e)
        {
            txtNaziv.Clear();
            txtBoja.Clear();
            nudCenaOd.Value = 0;
            nudCenaDo.Value = 0;
            cmbTip.SelectedIndex = 0;

            UcitajPonudu();
        }

        private void btnDodajUKorpu_Click(object sender, EventArgs e)
        {
            Cvece izabrano = dgvPonuda.CurrentRow == null
                ? null
                : dgvPonuda.CurrentRow.DataBoundItem as Cvece;

            if (izabrano == null)
            {
                MessageBox.Show(
                    "Izaberite cveće iz tabele.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int trazeno = Convert.ToInt32(nudKolicina.Value);

            StavkaKorpe postojeca = korpa.FirstOrDefault(
                s => s.CveceId == izabrano.CveceId);

            int ukupnoTrazeno = trazeno +
                (postojeca == null ? 0 : postojeca.Kolicina);

            if (ukupnoTrazeno > izabrano.Kolicina)
            {
                MessageBox.Show(
                    "Na stanju ima samo " + izabrano.Kolicina + " kom.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (postojeca != null)
            {
                postojeca.Kolicina = ukupnoTrazeno;
                korpa.ResetBindings();
            }
            else
            {
                StavkaKorpe s = new StavkaKorpe();

                s.CveceId = izabrano.CveceId;
                s.Naziv = izabrano.Naziv;
                s.Boja = izabrano.Boja;
                s.Cena = izabrano.Cena;
                s.Kolicina = trazeno;

                korpa.Add(s);
            }

            nudKolicina.Value = 1;
        }

        private void btnUkloni_Click(object sender, EventArgs e)
        {
            StavkaKorpe s = dgvKorpa.CurrentRow == null
                ? null
                : dgvKorpa.CurrentRow.DataBoundItem as StavkaKorpe;

            if (s == null)
            {
                MessageBox.Show(
                    "Izaberite stavku.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            korpa.Remove(s);
        }

        private void OsveziUkupno()
        {
            lblUkupno.Text =
                "Ukupno: " +
                korpa.Sum(s => s.Iznos).ToString("N2") +
                " RSD";
        }

        private void btnPotvrdi_Click(object sender, EventArgs e)
        {
            // Ako je označen anoniman kupac, ID kupca ostaje null.
            int? kupacId = null;

            string nazivKupca = "Anoniman kupac";

            if (!chkAnoniman.Checked)
            {
                Korisnik kupac = cmbKupac.SelectedItem as Korisnik;

                if (kupac == null)
                {
                    MessageBox.Show(
                        "Izaberite kupca ili označite opciju Anoniman kupac.",
                        "Upozorenje",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                kupacId = kupac.KorisniciId;
                nazivKupca = kupac.ToString();
            }

            if (korpa.Count == 0)
            {
                MessageBox.Show(
                    "Dodajte bar jedno cveće.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DateTime datumIsporuke = dtpDatumIsporuke.Value.Date;

            if (datumIsporuke < DateTime.Today)
            {
                MessageBox.Show(
                    "Datum isporuke ne može biti u prošlosti.",
                    "Upozorenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Kupac: " + nazivKupca +
                "\nDatum isporuke: " +
                datumIsporuke.ToString("dd.MM.yyyy.") +
                "\nUkupno: " +
                korpa.Sum(s => s.Iznos).ToString("N2") +
                " RSD\n\nPotvrditi porudžbinu?",
                "Potvrda",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (odgovor != DialogResult.Yes)
                return;

            try
            {
                int broj = porudzbinaRepo.Kupi(
                    kupacId,
                    korpa.ToList(),
                    datumIsporuke);

                korpa.Clear();

                UcitajPonudu();

                dtpDatumIsporuke.Value = DateTime.Today;

                MessageBox.Show(
                    "Porudžbina je sačuvana.\n" +
                    "Kupac: " + nazivKupca +
                    "\nBroj porudžbine: " + broj +
                    "\nDatum isporuke: " +
                    datumIsporuke.ToString("dd.MM.yyyy."),
                    "Uspeh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Porudžbina nije sačuvana:\n" + ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                UcitajPonudu();
            }
        }
    }
}
