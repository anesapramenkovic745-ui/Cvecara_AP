
namespace Cvecara_AP.Forms
{
    partial class FormNovaPorudzbina
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblNaslov = new System.Windows.Forms.Label();
            this.lblKupac = new System.Windows.Forms.Label();
            this.cmbKupac = new System.Windows.Forms.ComboBox();
            this.chkAnoniman = new System.Windows.Forms.CheckBox();
            this.lblDatumIsporuke = new System.Windows.Forms.Label();
            this.dtpDatumIsporuke = new System.Windows.Forms.DateTimePicker();
            this.lblNaziv = new System.Windows.Forms.Label();
            this.txtNaziv = new System.Windows.Forms.TextBox();
            this.lblBoja = new System.Windows.Forms.Label();
            this.txtBoja = new System.Windows.Forms.TextBox();
            this.lblCenaOd = new System.Windows.Forms.Label();
            this.nudCenaOd = new System.Windows.Forms.NumericUpDown();
            this.lblCenaDo = new System.Windows.Forms.Label();
            this.nudCenaDo = new System.Windows.Forms.NumericUpDown();
            this.lblTip = new System.Windows.Forms.Label();
            this.cmbTip = new System.Windows.Forms.ComboBox();
            this.btnPretrazi = new System.Windows.Forms.Button();
            this.btnPonisti = new System.Windows.Forms.Button();
            this.dgvPonuda = new System.Windows.Forms.DataGridView();
            this.lblKolicina = new System.Windows.Forms.Label();
            this.nudKolicina = new System.Windows.Forms.NumericUpDown();
            this.btnDodajUKorpu = new System.Windows.Forms.Button();
            this.lblKorpa = new System.Windows.Forms.Label();
            this.dgvKorpa = new System.Windows.Forms.DataGridView();
            this.lblUkupno = new System.Windows.Forms.Label();
            this.btnUkloni = new System.Windows.Forms.Button();
            this.btnPotvrdi = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.nudCenaOd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCenaDo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPonuda)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKolicina)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKorpa)).BeginInit();

            this.SuspendLayout();

            // lblNaslov
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Font = new System.Drawing.Font(
                "Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblNaslov.ForeColor =
                System.Drawing.Color.FromArgb(214, 51, 108);
            this.lblNaslov.Location =
                new System.Drawing.Point(20, 10);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Text = "Nova porudžbina";

            // lblKupac
            this.lblKupac.AutoSize = true;
            this.lblKupac.Location =
                new System.Drawing.Point(420, 18);
            this.lblKupac.Name = "lblKupac";
            this.lblKupac.TabIndex = 1;
            this.lblKupac.Text = "Kupac *";

            // cmbKupac
            this.cmbKupac.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKupac.Location =
                new System.Drawing.Point(480, 14);
            this.cmbKupac.Name = "cmbKupac";
            this.cmbKupac.Size =
                new System.Drawing.Size(300, 24);
            this.cmbKupac.TabIndex = 2;

            // chkAnoniman
            this.chkAnoniman.AutoSize = true;
            this.chkAnoniman.Location =
                new System.Drawing.Point(480, 43);
            this.chkAnoniman.Name = "chkAnoniman";
            this.chkAnoniman.Size =
                new System.Drawing.Size(140, 20);
            this.chkAnoniman.TabIndex = 26;
            this.chkAnoniman.Text = "Anoniman kupac";
            this.chkAnoniman.UseVisualStyleBackColor = true;

            // lblDatumIsporuke
            this.lblDatumIsporuke.AutoSize = true;
            this.lblDatumIsporuke.Location =
                new System.Drawing.Point(790, 5);
            this.lblDatumIsporuke.Name = "lblDatumIsporuke";
            this.lblDatumIsporuke.TabIndex = 3;
            this.lblDatumIsporuke.Text = "Datum isporuke *";

            // dtpDatumIsporuke
            this.dtpDatumIsporuke.Format =
                System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDatumIsporuke.CustomFormat = "dd.MM.yyyy.";
            this.dtpDatumIsporuke.Location =
                new System.Drawing.Point(790, 28);
            this.dtpDatumIsporuke.Name = "dtpDatumIsporuke";
            this.dtpDatumIsporuke.Size =
                new System.Drawing.Size(210, 22);
            this.dtpDatumIsporuke.TabIndex = 4;

            // lblNaziv
            this.lblNaziv.AutoSize = true;
            this.lblNaziv.Location =
                new System.Drawing.Point(20, 65);
            this.lblNaziv.Name = "lblNaziv";
            this.lblNaziv.TabIndex = 5;
            this.lblNaziv.Text = "Naziv";

            // txtNaziv
            this.txtNaziv.Location =
                new System.Drawing.Point(20, 87);
            this.txtNaziv.Name = "txtNaziv";
            this.txtNaziv.Size =
                new System.Drawing.Size(170, 22);
            this.txtNaziv.TabIndex = 6;

            // lblBoja
            this.lblBoja.AutoSize = true;
            this.lblBoja.Location =
                new System.Drawing.Point(205, 65);
            this.lblBoja.Name = "lblBoja";
            this.lblBoja.TabIndex = 7;
            this.lblBoja.Text = "Boja";

            // txtBoja
            this.txtBoja.Location =
                new System.Drawing.Point(205, 87);
            this.txtBoja.Name = "txtBoja";
            this.txtBoja.Size =
                new System.Drawing.Size(130, 22);
            this.txtBoja.TabIndex = 8;

            // lblCenaOd
            this.lblCenaOd.AutoSize = true;
            this.lblCenaOd.Location =
                new System.Drawing.Point(350, 65);
            this.lblCenaOd.Name = "lblCenaOd";
            this.lblCenaOd.TabIndex = 9;
            this.lblCenaOd.Text = "Cena od";

            // nudCenaOd
            this.nudCenaOd.Location =
                new System.Drawing.Point(350, 87);
            this.nudCenaOd.Maximum =
                new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudCenaOd.Name = "nudCenaOd";
            this.nudCenaOd.Size =
                new System.Drawing.Size(100, 22);
            this.nudCenaOd.TabIndex = 10;

            // lblCenaDo
            this.lblCenaDo.AutoSize = true;
            this.lblCenaDo.Location =
                new System.Drawing.Point(465, 65);
            this.lblCenaDo.Name = "lblCenaDo";
            this.lblCenaDo.TabIndex = 11;
            this.lblCenaDo.Text = "Cena do";

            // nudCenaDo
            this.nudCenaDo.Location =
                new System.Drawing.Point(465, 87);
            this.nudCenaDo.Maximum =
                new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudCenaDo.Name = "nudCenaDo";
            this.nudCenaDo.Size =
                new System.Drawing.Size(100, 22);
            this.nudCenaDo.TabIndex = 12;

            // lblTip
            this.lblTip.AutoSize = true;
            this.lblTip.Location =
                new System.Drawing.Point(580, 65);
            this.lblTip.Name = "lblTip";
            this.lblTip.TabIndex = 13;
            this.lblTip.Text = "Tip cveća";

            // cmbTip
            this.cmbTip.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTip.Location =
                new System.Drawing.Point(580, 86);
            this.cmbTip.Name = "cmbTip";
            this.cmbTip.Size =
                new System.Drawing.Size(190, 24);
            this.cmbTip.TabIndex = 14;

            // btnPretrazi
            this.btnPretrazi.BackColor =
                System.Drawing.Color.FromArgb(214, 51, 108);
            this.btnPretrazi.FlatAppearance.BorderSize = 0;
            this.btnPretrazi.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnPretrazi.ForeColor =
                System.Drawing.Color.White;
            this.btnPretrazi.Location =
                new System.Drawing.Point(790, 80);
            this.btnPretrazi.Name = "btnPretrazi";
            this.btnPretrazi.Size =
                new System.Drawing.Size(100, 36);
            this.btnPretrazi.TabIndex = 15;
            this.btnPretrazi.Text = "Pretraži";
            this.btnPretrazi.UseVisualStyleBackColor = false;

            // btnPonisti
            this.btnPonisti.BackColor =
                System.Drawing.Color.FromArgb(120, 120, 120);
            this.btnPonisti.FlatAppearance.BorderSize = 0;
            this.btnPonisti.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnPonisti.ForeColor =
                System.Drawing.Color.White;
            this.btnPonisti.Location =
                new System.Drawing.Point(900, 80);
            this.btnPonisti.Name = "btnPonisti";
            this.btnPonisti.Size =
                new System.Drawing.Size(100, 36);
            this.btnPonisti.TabIndex = 16;
            this.btnPonisti.Text = "Poništi";
            this.btnPonisti.UseVisualStyleBackColor = false;

            // dgvPonuda
            this.dgvPonuda.AllowUserToAddRows = false;
            this.dgvPonuda.AllowUserToDeleteRows = false;
            this.dgvPonuda.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPonuda.BackgroundColor =
                System.Drawing.Color.White;
            this.dgvPonuda.Location =
                new System.Drawing.Point(20, 130);
            this.dgvPonuda.MultiSelect = false;
            this.dgvPonuda.Name = "dgvPonuda";
            this.dgvPonuda.ReadOnly = true;
            this.dgvPonuda.RowHeadersVisible = false;
            this.dgvPonuda.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPonuda.Size =
                new System.Drawing.Size(980, 210);
            this.dgvPonuda.TabIndex = 17;

            // lblKolicina
            this.lblKolicina.AutoSize = true;
            this.lblKolicina.Location =
                new System.Drawing.Point(20, 358);
            this.lblKolicina.Name = "lblKolicina";
            this.lblKolicina.TabIndex = 18;
            this.lblKolicina.Text = "Količina";

            // nudKolicina
            this.nudKolicina.Location =
                new System.Drawing.Point(90, 355);
            this.nudKolicina.Maximum =
                new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudKolicina.Minimum =
                new decimal(new int[] { 1, 0, 0, 0 });
            this.nudKolicina.Name = "nudKolicina";
            this.nudKolicina.Size =
                new System.Drawing.Size(80, 22);
            this.nudKolicina.TabIndex = 19;
            this.nudKolicina.Value =
                new decimal(new int[] { 1, 0, 0, 0 });

            // btnDodajUKorpu
            this.btnDodajUKorpu.BackColor =
                System.Drawing.Color.FromArgb(214, 51, 108);
            this.btnDodajUKorpu.FlatAppearance.BorderSize = 0;
            this.btnDodajUKorpu.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnDodajUKorpu.ForeColor =
                System.Drawing.Color.White;
            this.btnDodajUKorpu.Location =
                new System.Drawing.Point(190, 348);
            this.btnDodajUKorpu.Name = "btnDodajUKorpu";
            this.btnDodajUKorpu.Size =
                new System.Drawing.Size(170, 36);
            this.btnDodajUKorpu.TabIndex = 20;
            this.btnDodajUKorpu.Text = "Dodaj u korpu";
            this.btnDodajUKorpu.UseVisualStyleBackColor = false;

            // lblKorpa
            this.lblKorpa.AutoSize = true;
            this.lblKorpa.Font =
                new System.Drawing.Font(
                    "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblKorpa.ForeColor =
                System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblKorpa.Location =
                new System.Drawing.Point(20, 398);
            this.lblKorpa.Name = "lblKorpa";
            this.lblKorpa.TabIndex = 21;
            this.lblKorpa.Text = "Stavke porudžbine";

            // dgvKorpa
            this.dgvKorpa.AllowUserToAddRows = false;
            this.dgvKorpa.AllowUserToDeleteRows = false;
            this.dgvKorpa.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKorpa.BackgroundColor =
                System.Drawing.Color.White;
            this.dgvKorpa.Location =
                new System.Drawing.Point(20, 428);
            this.dgvKorpa.MultiSelect = false;
            this.dgvKorpa.Name = "dgvKorpa";
            this.dgvKorpa.ReadOnly = true;
            this.dgvKorpa.RowHeadersVisible = false;
            this.dgvKorpa.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKorpa.Size =
                new System.Drawing.Size(640, 160);
            this.dgvKorpa.TabIndex = 22;

            // lblUkupno
            this.lblUkupno.AutoSize = true;
            this.lblUkupno.Font =
                new System.Drawing.Font(
                    "Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblUkupno.ForeColor =
                System.Drawing.Color.FromArgb(214, 51, 108);
            this.lblUkupno.Location =
                new System.Drawing.Point(690, 430);
            this.lblUkupno.Name = "lblUkupno";
            this.lblUkupno.TabIndex = 23;
            this.lblUkupno.Text = "Ukupno: 0,00 RSD";

            // btnUkloni
            this.btnUkloni.BackColor =
                System.Drawing.Color.FromArgb(120, 120, 120);
            this.btnUkloni.FlatAppearance.BorderSize = 0;
            this.btnUkloni.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnUkloni.ForeColor =
                System.Drawing.Color.White;
            this.btnUkloni.Location =
                new System.Drawing.Point(690, 480);
            this.btnUkloni.Name = "btnUkloni";
            this.btnUkloni.Size =
                new System.Drawing.Size(310, 38);
            this.btnUkloni.TabIndex = 24;
            this.btnUkloni.Text = "Ukloni stavku";
            this.btnUkloni.UseVisualStyleBackColor = false;

            // btnPotvrdi
            this.btnPotvrdi.BackColor =
                System.Drawing.Color.FromArgb(214, 51, 108);
            this.btnPotvrdi.FlatAppearance.BorderSize = 0;
            this.btnPotvrdi.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnPotvrdi.Font =
                new System.Drawing.Font(
                    "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPotvrdi.ForeColor =
                System.Drawing.Color.White;
            this.btnPotvrdi.Location =
                new System.Drawing.Point(690, 528);
            this.btnPotvrdi.Name = "btnPotvrdi";
            this.btnPotvrdi.Size =
                new System.Drawing.Size(310, 60);
            this.btnPotvrdi.TabIndex = 25;
            this.btnPotvrdi.Text = "POTVRDI PORUDŽBINU";
            this.btnPotvrdi.UseVisualStyleBackColor = false;

            // FormNovaPorudzbina
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor =
                System.Drawing.Color.FromArgb(255, 250, 252);

            this.ClientSize =
                new System.Drawing.Size(1020, 610);

            this.Controls.Add(this.btnPotvrdi);
            this.Controls.Add(this.btnUkloni);
            this.Controls.Add(this.lblUkupno);
            this.Controls.Add(this.dgvKorpa);
            this.Controls.Add(this.lblKorpa);
            this.Controls.Add(this.btnDodajUKorpu);
            this.Controls.Add(this.nudKolicina);
            this.Controls.Add(this.lblKolicina);
            this.Controls.Add(this.dgvPonuda);
            this.Controls.Add(this.btnPonisti);
            this.Controls.Add(this.btnPretrazi);
            this.Controls.Add(this.cmbTip);
            this.Controls.Add(this.lblTip);
            this.Controls.Add(this.nudCenaDo);
            this.Controls.Add(this.lblCenaDo);
            this.Controls.Add(this.nudCenaOd);
            this.Controls.Add(this.lblCenaOd);
            this.Controls.Add(this.txtBoja);
            this.Controls.Add(this.lblBoja);
            this.Controls.Add(this.txtNaziv);
            this.Controls.Add(this.lblNaziv);
            this.Controls.Add(this.dtpDatumIsporuke);
            this.Controls.Add(this.lblDatumIsporuke);
            this.Controls.Add(this.chkAnoniman);
            this.Controls.Add(this.cmbKupac);
            this.Controls.Add(this.lblKupac);
            this.Controls.Add(this.lblNaslov);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormNovaPorudzbina";
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nova porudžbina";

            ((System.ComponentModel.ISupportInitialize)(this.nudCenaOd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCenaDo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPonuda)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKolicina)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKorpa)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblKupac;
        private System.Windows.Forms.ComboBox cmbKupac;
        private System.Windows.Forms.CheckBox chkAnoniman;
        private System.Windows.Forms.Label lblDatumIsporuke;
        private System.Windows.Forms.DateTimePicker dtpDatumIsporuke;
        private System.Windows.Forms.Label lblNaziv;
        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.Label lblBoja;
        private System.Windows.Forms.TextBox txtBoja;
        private System.Windows.Forms.Label lblCenaOd;
        private System.Windows.Forms.NumericUpDown nudCenaOd;
        private System.Windows.Forms.Label lblCenaDo;
        private System.Windows.Forms.NumericUpDown nudCenaDo;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.ComboBox cmbTip;
        private System.Windows.Forms.Button btnPretrazi;
        private System.Windows.Forms.Button btnPonisti;
        private System.Windows.Forms.DataGridView dgvPonuda;
        private System.Windows.Forms.Label lblKolicina;
        private System.Windows.Forms.NumericUpDown nudKolicina;
        private System.Windows.Forms.Button btnDodajUKorpu;
        private System.Windows.Forms.Label lblKorpa;
        private System.Windows.Forms.DataGridView dgvKorpa;
        private System.Windows.Forms.Label lblUkupno;
        private System.Windows.Forms.Button btnUkloni;
        private System.Windows.Forms.Button btnPotvrdi;
    }
}
