using Cvecara_AP.Data;
using Cvecara_AP.Repositories;
using System;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormAdmin : Form
    {
        private FormLogin loginForma;
        private StatistikaRepository statistika = new StatistikaRepository();

        public FormAdmin(FormLogin login)
        {
            InitializeComponent();
            loginForma = login;

            // meni i ikonice otvaraju iste forme
            btnKupci.Click += (s, e) => Otvori(new FormKupci());
            lblIkonaKupci.Click += (s, e) => Otvori(new FormKupci());

            btnDobavljaci.Click += (s, e) => Otvori(new FormDobavljaci());
            lblIkonaDobavljaci.Click += (s, e) => Otvori(new FormDobavljaci());

            btnTipovi.Click += (s, e) => Otvori(new FormTipovi());
            lblIkonaTipovi.Click += (s, e) => Otvori(new FormTipovi());

            btnCvece.Click += (s, e) => Otvori(new FormCvece());
            lblIkonaCvece.Click += (s, e) => Otvori(new FormCvece());

            btnPorudzbine.Click += (s, e) => Otvori(new FormPorudzbine());
            lblIkonaPorudzbine.Click += (s, e) => Otvori(new FormPorudzbine());

            btnOdjava.Click += btnOdjava_Click;
            lblIkonaOdjava.Click += btnOdjava_Click;

            this.Load += (s, e) => OsveziBrojeve();
            this.FormClosed += FormAdmin_FormClosed;
        }

        // otvara formu, a posle zatvaranja osvežava brojeve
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

        // Ako se prozor zatvori na X, gasi se cela aplikacija
        private void FormAdmin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}