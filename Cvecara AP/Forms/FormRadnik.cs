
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

        public FormRadnik(FormLogin login)
        {
            InitializeComponent();

            loginForma = login;

            lblDobrodosli.Text =
                "Dobrodošli, " +
                Sesija.TrenutniKorisnik.KorisnickoIme + "!";

            // Dugmad menija
            btnKupci.Click += (s, e) =>
                Otvori(new FormKupci());

            lblIkonaKupci.Click += (s, e) =>
                Otvori(new FormKupci());

            btnNovaPorudzbina.Click += (s, e) =>
                NovaPorudzbina();

            lblIkonaNovaPorudzbina.Click += (s, e) =>
                NovaPorudzbina();

            btnPorudzbine.Click += (s, e) =>
                Otvori(new FormPorudzbine(true));

            lblIkonaPorudzbine.Click += (s, e) =>
                Otvori(new FormPorudzbine(true));

            btnOdjava.Click += btnOdjava_Click;
            lblIkonaOdjava.Click += btnOdjava_Click;

            // Podešavanje izgleda
            PodesiGrafikone();
            PodesiTabele();

            // Kalendar
            kalendar.DateSelected += Kalendar_DateSelected;
            kalendar.DateChanged += Kalendar_DateChanged;

            // Učitavanje podataka
            this.Load += (s, e) =>
            {
                OsveziBrojeve();
                OsveziDodatke();
            };

            this.FormClosed += FormRadnik_FormClosed;
        }

        private void PodesiGrafikone()
        {
            // Grafikon prometa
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
            chartPorudzbine.ChartAreas.Add(oblastPorudzbine);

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
            chartPorudzbine.Series.Add(serijaPorudzbine);

            chartPorudzbine.Legends.Clear();
        }

        private void PodesiTabele()
        {
            PodesiJednuTabelu(dgvPoslednje);
            PodesiJednuTabelu(dgvZalihe);
        }

        private void PodesiJednuTabelu(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;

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

        private void UcitajGrafikonPrometa()
        {
            DataTable tabela =
                statistika.PrometPoMesecima();

            chartPromet.Series[0].Points.Clear();

            foreach (DataRow red in tabela.Rows)
            {
                string mesec = red["Mesec"].ToString();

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

        private void UcitajGrafikonPorudzbina()
        {
            DataTable tabela =
                statistika.PorudzbinePoMesecima();

            chartPorudzbine.Series[0].Points.Clear();

            foreach (DataRow red in tabela.Rows)
            {
                string mesec = red["Mesec"].ToString();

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

        private void UcitajMaleZalihe()
        {
            dgvZalihe.DataSource =
                statistika.CveceSaMalomZalihom();
        }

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

            PrikaziBrojIsporuka(kalendar.SelectionStart);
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

        private void NovaPorudzbina()
        {
            Otvori(new FormNovaPorudzbina());
        }

        private void Otvori(Form forma)
        {
            forma.ShowDialog();

            OsveziBrojeve();
            OsveziDodatke();
        }

        private void btnOdjava_Click(
            object sender,
            EventArgs e)
        {
            Sesija.TrenutniKorisnik = null;

            loginForma.OcistiPolja();
            loginForma.Show();

            this.Hide();
        }

        private void FormRadnik_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
