using Cvecara_AP.Data;
using Cvecara_AP.Repositories;
using System;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormRadnik : Form
    {
        private FormLogin loginForma;
        private StatistikaRepository statistika = new StatistikaRepository();

        public FormRadnik(FormLogin login)
        {
            InitializeComponent();
            loginForma = login;

            lblDobrodosli.Text = "Dobrodošli, " + Sesija.TrenutniKorisnik.KorisnickoIme + "!";

            btnKupci.Click += (s, e) => Otvori(new FormKupci());
            lblIkonaKupci.Click += (s, e) => Otvori(new FormKupci());

            btnNovaPorudzbina.Click += (s, e) => NovaPorudzbina();
            lblIkonaNovaPorudzbina.Click += (s, e) => NovaPorudzbina();

            btnPorudzbine.Click += (s, e) => Otvori(new FormPorudzbine(true));
            lblIkonaPorudzbine.Click += (s, e) => Otvori(new FormPorudzbine(true));

            btnOdjava.Click += btnOdjava_Click;
            lblIkonaOdjava.Click += btnOdjava_Click;

            this.Load += (s, e) => OsveziBrojeve();
            this.FormClosed += FormRadnik_FormClosed;
        }

        private void NovaPorudzbina()
        {
            Otvori(new FormNovaPorudzbina());
        }

        private void Otvori(Form forma)
        {
            forma.ShowDialog();
            OsveziBrojeve();
        }

        private void OsveziBrojeve()
        {
            try
            {
                lblBrojKupci.Text = statistika.BrojKupaca().ToString();
                lblBrojCvece.Text = statistika.BrojCveca().ToString();
                lblBrojPorudzbine.Text = statistika.BrojPorudzbina().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju:\n" + ex.Message, "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOdjava_Click(object sender, EventArgs e)
        {
            Sesija.TrenutniKorisnik = null;
            loginForma.OcistiPolja();
            loginForma.Show();
            this.Hide();
        }

        private void FormRadnik_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}