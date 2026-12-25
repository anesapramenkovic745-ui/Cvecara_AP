using Cvecara_AP.Models;
using Cvecara_AP.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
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

        private Dictionary<Control, Rectangle> pocetneDimenzije =
            new Dictionary<Control, Rectangle>();

        private Dictionary<Control, float> pocetneVelicineFonta =
            new Dictionary<Control, float>();

        private Size pocetnaVelicinaForme;
        private bool rasporedSacuvan = false;

        private readonly Color tamnoRoze = Color.FromArgb(176, 42, 96);
        private readonly Color svetloRoze = Color.FromArgb(253, 240, 245);
        private readonly Color sekundarnoDugme = Color.FromArgb(125, 92, 105);

        public FormNovaPorudzbina()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(900, 600);
            this.BackColor = svetloRoze;

            PodesiIzgled();
            SacuvajRaspored(this);

            this.Resize += (s, e) =>
            {
                if (this.WindowState != FormWindowState.Minimized &&
                    rasporedSacuvan)
                {
                    PodesiRaspored();
                }
            };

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

        private void PodesiIzgled()
        {
            lblNaslov.Font = new Font("Georgia", 26F, FontStyle.Bold);
            lblNaslov.ForeColor = tamnoRoze;

            lblKorpa.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblKorpa.ForeColor = tamnoRoze;

            lblUkupno.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblUkupno.ForeColor = tamnoRoze;

            foreach (Control kontrola in this.Controls)
            {
                if (kontrola is Label &&
                    kontrola != lblNaslov &&
                    kontrola != lblKorpa &&
                    kontrola != lblUkupno)
                {
                    kontrola.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    kontrola.ForeColor = Color.FromArgb(75, 55, 65);
                }

                if (kontrola is TextBox)
                {
                    kontrola.Font = new Font("Segoe UI", 10F);
                }

                if (kontrola is ComboBox)
                {
                    kontrola.Font = new Font("Segoe UI", 10F);
                }

                if (kontrola is NumericUpDown)
                {
                    kontrola.Font = new Font("Segoe UI", 10F);
                }

                if (kontrola is DateTimePicker)
                {
                    kontrola.Font = new Font("Segoe UI", 10F);
                }

                if (kontrola is CheckBox)
                {
                    kontrola.Font = new Font("Segoe UI", 10F);
                    kontrola.ForeColor = Color.FromArgb(75, 55, 65);
                }
            }

            PodesiDugme(btnPretrazi, tamnoRoze);
            PodesiDugme(btnPonisti, sekundarnoDugme);
            PodesiDugme(btnDodajUKorpu, tamnoRoze);
            PodesiDugme(btnUkloni, sekundarnoDugme);
            PodesiDugme(btnPotvrdi, tamnoRoze);

            btnPotvrdi.Font = new Font("Segoe UI", 13F, FontStyle.Bold);

            PodesiTabelu(dgvPonuda);
            PodesiTabelu(dgvKorpa);
        }

        private void PodesiDugme(Button dugme, Color boja)
        {
            dugme.BackColor = boja;
            dugme.ForeColor = Color.White;
            dugme.FlatStyle = FlatStyle.Flat;
            dugme.FlatAppearance.BorderSize = 0;
            dugme.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dugme.Cursor = Cursors.Hand;
        }

        private void PodesiTabelu(DataGridView tabela)
        {
            tabela.BackgroundColor = Color.White;
            tabela.BorderStyle = BorderStyle.None;
            tabela.EnableHeadersVisualStyles = false;

            tabela.ColumnHeadersDefaultCellStyle.BackColor = tamnoRoze;
            tabela.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tabela.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            tabela.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            tabela.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            tabela.DefaultCellStyle.ForeColor = Color.FromArgb(65, 50, 60);
            tabela.DefaultCellStyle.BackColor = Color.White;

            tabela.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(235, 190, 210);

            tabela.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(55, 35, 45);

            tabela.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(253, 240, 245);

            tabela.GridColor = Color.FromArgb(235, 220, 228);
            tabela.RowTemplate.Height = 34;
            tabela.ColumnHeadersHeight = 42;

            tabela.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        }

        private void SacuvajRaspored(Control roditelj)
        {
            if (roditelj == this)
                pocetnaVelicinaForme = this.ClientSize;

            foreach (Control kontrola in roditelj.Controls)
            {
                pocetneDimenzije[kontrola] = kontrola.Bounds;
                pocetneVelicineFonta[kontrola] = kontrola.Font.Size;

                if (kontrola.HasChildren)
                    SacuvajRaspored(kontrola);
            }

            rasporedSacuvan = true;
        }

        private void PodesiRaspored()
        {
            if (!rasporedSacuvan ||
                pocetnaVelicinaForme.Width == 0 ||
                pocetnaVelicinaForme.Height == 0)
                return;

            float faktorX =
                (float)this.ClientSize.Width / pocetnaVelicinaForme.Width;

            float faktorY =
                (float)this.ClientSize.Height / pocetnaVelicinaForme.Height;

            float faktor = Math.Min(faktorX, faktorY);

            float pomerajX =
                (this.ClientSize.Width - pocetnaVelicinaForme.Width * faktor) / 2f;

            float pomerajY =
                (this.ClientSize.Height - pocetnaVelicinaForme.Height * faktor) / 2f;

            this.SuspendLayout();

            foreach (var stavka in pocetneDimenzije)
            {
                Control kontrola = stavka.Key;
                Rectangle pocetni = stavka.Value;

                int x = (int)(pocetni.X * faktor + pomerajX);
                int y = (int)(pocetni.Y * faktor + pomerajY);

                int sirina = Math.Max(1, (int)(pocetni.Width * faktor));
                int visina = Math.Max(1, (int)(pocetni.Height * faktor));

                kontrola.Bounds = new Rectangle(x, y, sirina, visina);

                float velicinaFonta =
                    pocetneVelicineFonta[kontrola] * faktor;

                kontrola.Font = new Font(
                    kontrola.Font.FontFamily,
                    Math.Max(7F, velicinaFonta),
                    kontrola.Font.Style);
            }

            foreach (Control kontrola in this.Controls)
            {
                if (kontrola is DataGridView)
                {
                    DataGridView tabela = (DataGridView)kontrola;

                    tabela.ColumnHeadersHeight =
                        Math.Max(30, (int)(42 * faktor));

                    tabela.RowTemplate.Height =
                        Math.Max(24, (int)(34 * faktor));

                    foreach (DataGridViewRow red in tabela.Rows)
                    {
                        red.Height = Math.Max(24, (int)(34 * faktor));
                    }
                }
            }

            this.ResumeLayout();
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

                PodesiRaspored();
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

                PodesiTabelu(dgvPonuda);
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