
using Cvecara_AP.Data;
using Cvecara_AP.Repositories;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Cvecara_AP.Forms
{
    public partial class FormRadnik : Form
    {
        private FormLogin loginForma;

        private StatistikaRepository statistika =
            new StatistikaRepository();

        private Color roze = Color.FromArgb(176, 42, 96);
        private Color tamno = Color.FromArgb(60, 40, 50);

        private bool rasporedPostavljen = false;

        public FormRadnik(FormLogin login)
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            loginForma = login;

            lblDobrodosli.Text =
                "Dobrodošli, " +
                Sesija.TrenutniKorisnik.KorisnickoIme + "!";

            // Dugme Kupci
            btnKupci.Click += (s, e) =>
                Otvori(new FormKupci());

            lblIkonaKupci.Click += (s, e) =>
                Otvori(new FormKupci());

            // Nova porudžbina
            btnNovaPorudzbina.Click += (s, e) =>
                NovaPorudzbina();

            lblIkonaNovaPorudzbina.Click += (s, e) =>
                NovaPorudzbina();

            // Porudžbine
            btnPorudzbine.Click += (s, e) =>
                Otvori(new FormPorudzbine(true));

            lblIkonaPorudzbine.Click += (s, e) =>
                Otvori(new FormPorudzbine(true));

            // Izveštaj
            btnIzvestaj.Click += btnIzvestaj_Click;
            lblIkonaIzvestaj.Click += btnIzvestaj_Click;

            // Odjava
            btnOdjava.Click += btnOdjava_Click;
            lblIkonaOdjava.Click += btnOdjava_Click;

            // Podešavanje izgleda
            PodesiGrafikone();
            PodesiTabele();

            // Kalendar
            kalendar.DateSelected += Kalendar_DateSelected;
            kalendar.DateChanged += Kalendar_DateChanged;

            // Prilagođavanje rasporeda veličini prozora
            this.Resize += (s, e) => PodesiRaspored();

            this.Load += (s, e) =>
            {
                PodesiRaspored();
                OsveziBrojeve();
                OsveziDodatke();
            };

            this.FormClosed += FormRadnik_FormClosed;
        }

        // =========================================
        // RASPORED ELEMENATA
        // =========================================

        private void PodesiRaspored()
        {
            if (pnlSadrzaj == null ||
                pnlSadrzaj.ClientSize.Width <= 0)
                return;

            int sirinaPanela = pnlSadrzaj.ClientSize.Width;

            // Maksimalna širina sadržaja
            int sirinaSadrzaja = Math.Min(
                1250,
                Math.Max(850, sirinaPanela - 40));

            int leviRazmak = Math.Max(
                20,
                (sirinaPanela - sirinaSadrzaja) / 2);

            int razmak = 16;

            int sirinaKolone =
                (sirinaSadrzaja - 40 - razmak * 2) / 3;

            int x1 = leviRazmak;
            int x2 = x1 + sirinaKolone + razmak;
            int x3 = x2 + sirinaKolone + razmak;

            int yKartice = 155;
            int visinaKartice = 95;

            // NASLOV I OPIS

            lblDobrodosli.Location =
                new Point(leviRazmak, 25);

            lblOpis.Location =
                new Point(leviRazmak, 85);

            pnlRazdelnik.Location =
                new Point(leviRazmak, 125);

            pnlRazdelnik.Size =
                new Size(sirinaSadrzaja, 2);

            // STATISTIČKE KARTICE

            PostaviKarticu(
                pnlStatKupci,
                lblBrojKupci,
                lblNazivKupci,
                x1,
                yKartice,
                sirinaKolone,
                visinaKartice);

            PostaviKarticu(
                pnlStatCvece,
                lblBrojCvece,
                lblNazivCvece,
                x2,
                yKartice,
                sirinaKolone,
                visinaKartice);

            PostaviKarticu(
                pnlStatPorudzbine,
                lblBrojPorudzbine,
                lblNazivPorudzbine,
                x3,
                yKartice,
                sirinaKolone,
                visinaKartice);

            // NASLOVI GRAFIKONA I KALENDARA

            int yNaslovGrafikona = 280;
            int yGrafikona = 310;
            int visinaGrafikona = 215;

            lblNaslovPromet.Location =
                new Point(x1, yNaslovGrafikona);

            lblNaslovPromet.Size =
                new Size(sirinaKolone, 25);

            lblNaslovPorudzbine.Location =
                new Point(x2, yNaslovGrafikona);

            lblNaslovPorudzbine.Size =
                new Size(sirinaKolone, 25);

            lblNaslovKalendar.Location =
                new Point(x3, yNaslovGrafikona);

            lblNaslovKalendar.Size =
                new Size(sirinaKolone, 25);

            // GRAFIKON PROMETA

            chartPromet.Location =
                new Point(x1, yGrafikona);

            chartPromet.Size =
                new Size(sirinaKolone, visinaGrafikona);

            // GRAFIKON PORUDŽBINA

            chartPorudzbine.Location =
                new Point(x2, yGrafikona);

            chartPorudzbine.Size =
                new Size(sirinaKolone, visinaGrafikona);

            // KALENDAR

            pnlKalendar.Location =
                new Point(x3, yGrafikona);

            pnlKalendar.Size =
                new Size(sirinaKolone, visinaGrafikona);

            // Kalendar ostaje centriran u svom panelu
            int sirinaKalendara = kalendar.Width;
            int visinaKalendara = kalendar.Height;

            kalendar.Location = new Point(
                Math.Max(5, (sirinaKolone - sirinaKalendara) / 2),
                5);

            lblBrojIsporukaDatum.Location =
                new Point(5, visinaGrafikona - 27);

            lblBrojIsporukaDatum.Size =
                new Size(sirinaKolone - 10, 20);

            // NASLOVI TABELA

            int yNaslovTabela = 550;
            int yTabela = 580;
            int visinaTabela = 155;

            int razmakTabela = 18;

            int ukupnaSirinaTabela =
                sirinaSadrzaja;

            int sirinaLeveTabele =
                (int)((ukupnaSirinaTabela - razmakTabela) * 0.60);

            int sirinaDesneTabele =
                ukupnaSirinaTabela -
                razmakTabela -
                sirinaLeveTabele;

            int xLevaTabela = leviRazmak;

            int xDesnaTabela =
                xLevaTabela +
                sirinaLeveTabele +
                razmakTabela;

            lblNaslovPoslednje.Location =
                new Point(xLevaTabela, yNaslovTabela);

            lblNaslovPoslednje.Size =
                new Size(sirinaLeveTabele, 25);

            lblNaslovZalihe.Location =
                new Point(xDesnaTabela, yNaslovTabela);

            lblNaslovZalihe.Size =
                new Size(sirinaDesneTabele, 25);

            // TABELA POSLEDNJIH PORUDŽBINA

            dgvPoslednje.Location =
                new Point(xLevaTabela, yTabela);

            dgvPoslednje.Size =
                new Size(sirinaLeveTabele, visinaTabela);

            // TABELA MALIH ZALIHA

            dgvZalihe.Location =
                new Point(xDesnaTabela, yTabela);

            dgvZalihe.Size =
                new Size(sirinaDesneTabele, visinaTabela);

            // FOOTER

            lblFooter.Location =
                new Point(leviRazmak, 755);

            // Visina sadržaja za skrolovanje
            pnlSadrzaj.AutoScrollMinSize =
                new Size(
                    sirinaSadrzaja + 40,
                    790);

            // ODJAVA UVEK PRI DNU MENIJA
            int yOdjava =
                Math.Max(400, pnlMeni.ClientSize.Height - 80);

            btnOdjava.Location =
                new Point(65, yOdjava);

            lblIkonaOdjava.Location =
                new Point(25, yOdjava + 5);

            rasporedPostavljen = true;
        }

        private void PostaviKarticu(
            Panel panel,
            Label lblBroj,
            Label lblNaziv,
            int x,
            int y,
            int sirina,
            int visina)
        {
            panel.Location = new Point(x, y);
            panel.Size = new Size(sirina, visina);

            lblBroj.Location =
                new Point(5, 2);

            lblBroj.Size =
                new Size(sirina - 10, 55);

            lblNaziv.Location =
                new Point(5, 62);

            lblNaziv.Size =
                new Size(sirina - 10, 25);

            lblBroj.TextAlign =
                ContentAlignment.MiddleCenter;

            lblNaziv.TextAlign =
                ContentAlignment.MiddleCenter;
        }

        // =========================================
        // GRAFIKONI
        // =========================================

        private void PodesiGrafikone()
        {
            chartPromet.BackColor = Color.White;

            ChartArea oblastPromet =
                new ChartArea("Glavna");

            oblastPromet.BackColor = Color.White;

            oblastPromet.AxisX.MajorGrid.Enabled = false;

            oblastPromet.AxisY.MajorGrid.LineColor =
                Color.FromArgb(235, 220, 228);

            oblastPromet.AxisX.LabelStyle.Font =
                new Font("Segoe UI", 8F);

            oblastPromet.AxisY.LabelStyle.Font =
                new Font("Segoe UI", 8F);

            chartPromet.ChartAreas.Clear();
            chartPromet.ChartAreas.Add(oblastPromet);

            Series serijaPromet =
                new Series("Promet");

            serijaPromet.ChartArea = "Glavna";

            serijaPromet.ChartType =
                SeriesChartType.Column;

            serijaPromet.Color = roze;
            serijaPromet.IsValueShownAsLabel = true;

            serijaPromet.Font =
                new Font("Segoe UI", 8F);

            chartPromet.Series.Clear();
            chartPromet.Series.Add(serijaPromet);

            chartPromet.Legends.Clear();

            // Grafikon porudžbina

            chartPorudzbine.BackColor = Color.White;

            ChartArea oblastPorudzbine =
                new ChartArea("Glavna");

            oblastPorudzbine.BackColor = Color.White;

            oblastPorudzbine.AxisX.MajorGrid.Enabled = false;

            oblastPorudzbine.AxisY.MajorGrid.LineColor =
                Color.FromArgb(235, 220, 228);

            oblastPorudzbine.AxisX.LabelStyle.Font =
                new Font("Segoe UI", 8F);

            oblastPorudzbine.AxisY.LabelStyle.Font =
                new Font("Segoe UI", 8F);

            chartPorudzbine.ChartAreas.Clear();

            chartPorudzbine.ChartAreas.Add(
                oblastPorudzbine);

            Series serijaPorudzbine =
                new Series("Porudžbine");

            serijaPorudzbine.ChartArea = "Glavna";

            serijaPorudzbine.ChartType =
                SeriesChartType.Line;

            serijaPorudzbine.Color = roze;
            serijaPorudzbine.BorderWidth = 3;

            serijaPorudzbine.MarkerStyle =
                MarkerStyle.Circle;

            serijaPorudzbine.MarkerSize = 7;

            serijaPorudzbine.IsValueShownAsLabel = true;

            serijaPorudzbine.Font =
                new Font("Segoe UI", 8F);

            chartPorudzbine.Series.Clear();

            chartPorudzbine.Series.Add(
                serijaPorudzbine);

            chartPorudzbine.Legends.Clear();
        }

        // =========================================
        // TABELE
        // =========================================

        private void PodesiTabele()
        {
            PodesiJednuTabelu(dgvPoslednje);
            PodesiJednuTabelu(dgvZalihe);
        }

        private void PodesiJednuTabelu(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;

            dgv.BorderStyle =
                BorderStyle.FixedSingle;

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;

            dgv.ReadOnly = true;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;

            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                roze;

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgv.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);

            dgv.DefaultCellStyle.ForeColor = tamno;

            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(245, 210, 225);

            dgv.DefaultCellStyle.SelectionForeColor =
                tamno;

            dgv.RowTemplate.Height = 25;
        }

        // =========================================
        // OSVEŽAVANJE STATISTIKE
        // =========================================

        private void OsveziBrojeve()
        {
            try
            {
                lblBrojKupci.Text =
                    statistika.BrojKupaca().ToString();

                lblBrojCvece.Text =
                    statistika.BrojCveca().ToString();

                lblBrojPorudzbine.Text =
                    statistika.BrojPorudzbina().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri učitavanju statistike:\n" +
                    ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OsveziDodatke()
        {
            try
            {
                UcitajGrafikonPrometa();
                UcitajGrafikonPorudzbina();
                UcitajPoslednjePorudzbine();
                UcitajMaleZalihe();
                UcitajKalendar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri učitavanju dodatnih podataka:\n" +
                    ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // GRAFIKON PROMETA
        // =========================================

        private void UcitajGrafikonPrometa()
        {
            DataTable tabela =
                statistika.PrometPoMesecima();

            chartPromet.Series[0].Points.Clear();

            foreach (DataRow red in tabela.Rows)
            {
                string mesec =
                    red["Mesec"].ToString();

                decimal promet =
                    Convert.ToDecimal(red["Promet"]);

                chartPromet.Series[0].Points.AddXY(
                    mesec, promet);
            }

            chartPromet.Titles.Clear();

            chartPromet.Titles.Add(
                new Title(
                    "Promet po mesecima",
                    Docking.Top,
                    new Font("Segoe UI", 9F, FontStyle.Bold),
                    tamno));
        }

        // =========================================
        // GRAFIKON PORUDŽBINA
        // =========================================

        private void UcitajGrafikonPorudzbina()
        {
            DataTable tabela =
                statistika.PorudzbinePoMesecima();

            chartPorudzbine.Series[0].Points.Clear();

            foreach (DataRow red in tabela.Rows)
            {
                string mesec =
                    red["Mesec"].ToString();

                int broj =
                    Convert.ToInt32(red["Broj"]);

                chartPorudzbine.Series[0].Points.AddXY(
                    mesec, broj);
            }

            chartPorudzbine.Titles.Clear();

            chartPorudzbine.Titles.Add(
                new Title(
                    "Porudžbine po mesecima",
                    Docking.Top,
                    new Font("Segoe UI", 9F, FontStyle.Bold),
                    tamno));
        }

        // =========================================
        // POSLEDNJE PORUDŽBINE
        // =========================================

        private void UcitajPoslednjePorudzbine()
        {
            dgvPoslednje.DataSource =
                statistika.PoslednjePorudzbine();

            if (dgvPoslednje.Columns.Contains("Iznos"))
            {
                dgvPoslednje.Columns["Iznos"]
                    .DefaultCellStyle.Format = "N2";
            }
        }

        // =========================================
        // MALE ZALIHE
        // =========================================

        private void UcitajMaleZalihe()
        {
            dgvZalihe.DataSource =
                statistika.CveceSaMalomZalihom();
        }

        // =========================================
        // KALENDAR ISPORUKA
        // =========================================

        private void UcitajKalendar()
        {
            kalendar.RemoveAllBoldedDates();

            SelectionRange opseg =
                kalendar.GetDisplayRange(false);

            var datumi =
                statistika.VratiDatumeIsporuke(
                    opseg.Start,
                    opseg.End);

            foreach (DateTime datum in datumi)
            {
                kalendar.AddBoldedDate(datum);
            }

            kalendar.UpdateBoldedDates();

            PrikaziBrojIsporuka(
                kalendar.SelectionStart);
        }

        private void Kalendar_DateSelected(
            object sender,
            DateRangeEventArgs e)
        {
            PrikaziBrojIsporuka(e.Start);
        }

        private void Kalendar_DateChanged(
            object sender,
            DateRangeEventArgs e)
        {
            UcitajKalendar();
        }

        private void PrikaziBrojIsporuka(DateTime datum)
        {
            int broj =
                statistika.BrojIsporukaNaDatum(datum);

            lblBrojIsporukaDatum.Text =
                "Isporuke " +
                datum.ToString("dd.MM.yyyy") +
                ": " + broj;
        }

        // =========================================
        // NOVA PORUDŽBINA
        // =========================================

        private void NovaPorudzbina()
        {
            Otvori(new FormNovaPorudzbina());
        }

        // =========================================
        // OTVARANJE FORMI
        // =========================================

        private void Otvori(Form forma)
        {
            forma.ShowDialog();

            OsveziBrojeve();
            OsveziDodatke();
        }

        // =========================================
        // IZVEŠTAJ
        // =========================================

        private void btnIzvestaj_Click(
            object sender,
            EventArgs e)
        {
            Otvori(new FormIzvestaj());
        }

        // =========================================
        // ODJAVA
        // =========================================

        private void btnOdjava_Click(
            object sender,
            EventArgs e)
        {
            Sesija.TrenutniKorisnik = null;

            loginForma.OcistiPolja();

            loginForma.Show();

            this.Hide();
        }

        // =========================================
        // ZATVARANJE FORME
        // =========================================

        private void FormRadnik_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
