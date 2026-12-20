namespace Cvecara_AP.Forms
{
    partial class FormPonuda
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
            this.btnPrikaziSve = new System.Windows.Forms.Button();
            this.dgvPonuda = new System.Windows.Forms.DataGridView();
            this.lblKolicina = new System.Windows.Forms.Label();
            this.nudKolicina = new System.Windows.Forms.NumericUpDown();
            this.btnDodajUKorpu = new System.Windows.Forms.Button();
            this.lblKorpa = new System.Windows.Forms.Label();
            this.dgvKorpa = new System.Windows.Forms.DataGridView();
            this.lblUkupno = new System.Windows.Forms.Label();
            this.btnUkloni = new System.Windows.Forms.Button();
            this.btnKupi = new System.Windows.Forms.Button();
            this.lblDatumIsporuke = new System.Windows.Forms.Label();
            this.dtpDatumIsporuke = new System.Windows.Forms.DateTimePicker();

            ((System.ComponentModel.ISupportInitialize)(this.nudCenaOd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCenaDo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPonuda)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKolicina)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKorpa)).BeginInit();

            this.SuspendLayout();

            // FormPonuda
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1020, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ponuda cveća";

            // lblNaslov
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblNaslov.Location = new System.Drawing.Point(20, 15);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(230, 31);
            this.lblNaslov.Text = "Ponuda cveća";

            // lblNaziv
            this.lblNaziv.AutoSize = true;
            this.lblNaziv.Location = new System.Drawing.Point(20, 75);
            this.lblNaziv.Name = "lblNaziv";
            this.lblNaziv.Size = new System.Drawing.Size(45, 16);
            this.lblNaziv.Text = "Naziv:";

            // txtNaziv
            this.txtNaziv.Location = new System.Drawing.Point(75, 70);
            this.txtNaziv.Name = "txtNaziv";
            this.txtNaziv.Size = new System.Drawing.Size(150, 22);

            // lblBoja
            this.lblBoja.AutoSize = true;
            this.lblBoja.Location = new System.Drawing.Point(245, 75);
            this.lblBoja.Name = "lblBoja";
            this.lblBoja.Size = new System.Drawing.Size(34, 16);
            this.lblBoja.Text = "Boja:";

            // txtBoja
            this.txtBoja.Location = new System.Drawing.Point(290, 70);
            this.txtBoja.Name = "txtBoja";
            this.txtBoja.Size = new System.Drawing.Size(120, 22);

            // lblCenaOd
            this.lblCenaOd.AutoSize = true;
            this.lblCenaOd.Location = new System.Drawing.Point(425, 75);
            this.lblCenaOd.Name = "lblCenaOd";
            this.lblCenaOd.Size = new System.Drawing.Size(60, 16);
            this.lblCenaOd.Text = "Cena od:";

            // nudCenaOd
            this.nudCenaOd.Location = new System.Drawing.Point(490, 70);
            this.nudCenaOd.Maximum = new decimal(new int[] {
                1000000, 0, 0, 0});
            this.nudCenaOd.Name = "nudCenaOd";
            this.nudCenaOd.Size = new System.Drawing.Size(90, 22);

            // lblCenaDo
            this.lblCenaDo.AutoSize = true;
            this.lblCenaDo.Location = new System.Drawing.Point(590, 75);
            this.lblCenaDo.Name = "lblCenaDo";
            this.lblCenaDo.Size = new System.Drawing.Size(59, 16);
            this.lblCenaDo.Text = "Cena do:";

            // nudCenaDo
            this.nudCenaDo.Location = new System.Drawing.Point(655, 70);
            this.nudCenaDo.Maximum = new decimal(new int[] {
                1000000, 0, 0, 0});
            this.nudCenaDo.Name = "nudCenaDo";
            this.nudCenaDo.Size = new System.Drawing.Size(90, 22);

            // lblTip
            this.lblTip.AutoSize = true;
            this.lblTip.Location = new System.Drawing.Point(760, 75);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(25, 16);
            this.lblTip.Text = "Tip:";

            // cmbTip
            this.cmbTip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTip.FormattingEnabled = true;
            this.cmbTip.Location = new System.Drawing.Point(795, 70);
            this.cmbTip.Name = "cmbTip";
            this.cmbTip.Size = new System.Drawing.Size(205, 24);

            // btnPretrazi
            this.btnPretrazi.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnPretrazi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPretrazi.ForeColor = System.Drawing.Color.White;
            this.btnPretrazi.Location = new System.Drawing.Point(795, 105);
            this.btnPretrazi.Name = "btnPretrazi";
            this.btnPretrazi.Size = new System.Drawing.Size(100, 30);
            this.btnPretrazi.Text = "Pretraži";
            this.btnPretrazi.UseVisualStyleBackColor = false;

            // btnPrikaziSve
            this.btnPrikaziSve.BackColor = System.Drawing.Color.LightGray;
            this.btnPrikaziSve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrikaziSve.Location = new System.Drawing.Point(900, 105);
            this.btnPrikaziSve.Name = "btnPrikaziSve";
            this.btnPrikaziSve.Size = new System.Drawing.Size(100, 30);
            this.btnPrikaziSve.Text = "Prikaži sve";
            this.btnPrikaziSve.UseVisualStyleBackColor = false;

            // dgvPonuda
            this.dgvPonuda.AllowUserToAddRows = false;
            this.dgvPonuda.AllowUserToDeleteRows = false;
            this.dgvPonuda.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPonuda.BackgroundColor = System.Drawing.Color.White;
            this.dgvPonuda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPonuda.Location = new System.Drawing.Point(20, 145);
            this.dgvPonuda.MultiSelect = false;
            this.dgvPonuda.Name = "dgvPonuda";
            this.dgvPonuda.ReadOnly = true;
            this.dgvPonuda.RowHeadersWidth = 51;
            this.dgvPonuda.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPonuda.Size = new System.Drawing.Size(980, 220);

            // lblKolicina
            this.lblKolicina.AutoSize = true;
            this.lblKolicina.Location = new System.Drawing.Point(20, 380);
            this.lblKolicina.Name = "lblKolicina";
            this.lblKolicina.Size = new System.Drawing.Size(53, 16);
            this.lblKolicina.Text = "Količina:";

            // nudKolicina
            this.nudKolicina.Location = new System.Drawing.Point(85, 375);
            this.nudKolicina.Maximum = new decimal(new int[] {
                1000, 0, 0, 0});
            this.nudKolicina.Minimum = new decimal(new int[] {
                1, 0, 0, 0});
            this.nudKolicina.Name = "nudKolicina";
            this.nudKolicina.Size = new System.Drawing.Size(70, 22);
            this.nudKolicina.Value = new decimal(new int[] {
                1, 0, 0, 0});

            // btnDodajUKorpu
            this.btnDodajUKorpu.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnDodajUKorpu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDodajUKorpu.ForeColor = System.Drawing.Color.White;
            this.btnDodajUKorpu.Location = new System.Drawing.Point(170, 372);
            this.btnDodajUKorpu.Name = "btnDodajUKorpu";
            this.btnDodajUKorpu.Size = new System.Drawing.Size(150, 30);
            this.btnDodajUKorpu.Text = "Dodaj u korpu";
            this.btnDodajUKorpu.UseVisualStyleBackColor = false;

            // lblKorpa
            this.lblKorpa.AutoSize = true;
            this.lblKorpa.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblKorpa.ForeColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblKorpa.Location = new System.Drawing.Point(20, 415);
            this.lblKorpa.Name = "lblKorpa";
            this.lblKorpa.Size = new System.Drawing.Size(56, 18);
            this.lblKorpa.Text = "Korpa";

            // dgvKorpa
            this.dgvKorpa.AllowUserToAddRows = false;
            this.dgvKorpa.AllowUserToDeleteRows = false;
            this.dgvKorpa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKorpa.BackgroundColor = System.Drawing.Color.White;
            this.dgvKorpa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKorpa.Location = new System.Drawing.Point(20, 445);
            this.dgvKorpa.MultiSelect = false;
            this.dgvKorpa.Name = "dgvKorpa";
            this.dgvKorpa.ReadOnly = true;
            this.dgvKorpa.RowHeadersWidth = 51;
            this.dgvKorpa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKorpa.Size = new System.Drawing.Size(640, 155);

            // lblDatumIsporuke
            this.lblDatumIsporuke.AutoSize = true;
            this.lblDatumIsporuke.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblDatumIsporuke.ForeColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblDatumIsporuke.Location = new System.Drawing.Point(690, 420);
            this.lblDatumIsporuke.Name = "lblDatumIsporuke";
            this.lblDatumIsporuke.Size = new System.Drawing.Size(105, 15);
            this.lblDatumIsporuke.Text = "Datum isporuke:";

            // dtpDatumIsporuke
            this.dtpDatumIsporuke.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDatumIsporuke.Location = new System.Drawing.Point(690, 445);
            this.dtpDatumIsporuke.MinDate = System.DateTime.Today;
            this.dtpDatumIsporuke.Name = "dtpDatumIsporuke";
            this.dtpDatumIsporuke.Size = new System.Drawing.Size(310, 22);
            this.dtpDatumIsporuke.Value = System.DateTime.Today;

            // lblUkupno
            this.lblUkupno.AutoSize = true;
            this.lblUkupno.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lblUkupno.ForeColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblUkupno.Location = new System.Drawing.Point(690, 480);
            this.lblUkupno.Name = "lblUkupno";
            this.lblUkupno.Size = new System.Drawing.Size(180, 22);
            this.lblUkupno.Text = "Ukupno: 0,00 RSD";

            // btnUkloni
            this.btnUkloni.BackColor = System.Drawing.Color.LightGray;
            this.btnUkloni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUkloni.Location = new System.Drawing.Point(690, 515);
            this.btnUkloni.Name = "btnUkloni";
            this.btnUkloni.Size = new System.Drawing.Size(145, 35);
            this.btnUkloni.Text = "Ukloni iz korpe";
            this.btnUkloni.UseVisualStyleBackColor = false;

            // btnKupi
            this.btnKupi.BackColor = System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnKupi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKupi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.btnKupi.ForeColor = System.Drawing.Color.White;
            this.btnKupi.Location = new System.Drawing.Point(845, 515);
            this.btnKupi.Name = "btnKupi";
            this.btnKupi.Size = new System.Drawing.Size(155, 45);
            this.btnKupi.Text = "Kupi";
            this.btnKupi.UseVisualStyleBackColor = false;

            // Add controls
            this.Controls.Add(this.lblNaslov);
            this.Controls.Add(this.lblNaziv);
            this.Controls.Add(this.txtNaziv);
            this.Controls.Add(this.lblBoja);
            this.Controls.Add(this.txtBoja);
            this.Controls.Add(this.lblCenaOd);
            this.Controls.Add(this.nudCenaOd);
            this.Controls.Add(this.lblCenaDo);
            this.Controls.Add(this.nudCenaDo);
            this.Controls.Add(this.lblTip);
            this.Controls.Add(this.cmbTip);
            this.Controls.Add(this.btnPretrazi);
            this.Controls.Add(this.btnPrikaziSve);
            this.Controls.Add(this.dgvPonuda);
            this.Controls.Add(this.lblKolicina);
            this.Controls.Add(this.nudKolicina);
            this.Controls.Add(this.btnDodajUKorpu);
            this.Controls.Add(this.lblKorpa);
            this.Controls.Add(this.dgvKorpa);
            this.Controls.Add(this.lblDatumIsporuke);
            this.Controls.Add(this.dtpDatumIsporuke);
            this.Controls.Add(this.lblUkupno);
            this.Controls.Add(this.btnUkloni);
            this.Controls.Add(this.btnKupi);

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
        private System.Windows.Forms.Button btnPrikaziSve;
        private System.Windows.Forms.DataGridView dgvPonuda;
        private System.Windows.Forms.Label lblKolicina;
        private System.Windows.Forms.NumericUpDown nudKolicina;
        private System.Windows.Forms.Button btnDodajUKorpu;
        private System.Windows.Forms.Label lblKorpa;
        private System.Windows.Forms.DataGridView dgvKorpa;
        private System.Windows.Forms.Label lblUkupno;
        private System.Windows.Forms.Button btnUkloni;
        private System.Windows.Forms.Button btnKupi;
        private System.Windows.Forms.Label lblDatumIsporuke;
        private System.Windows.Forms.DateTimePicker dtpDatumIsporuke;
    }
}