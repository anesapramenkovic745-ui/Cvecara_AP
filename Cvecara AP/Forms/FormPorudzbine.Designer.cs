
namespace Cvecara_AP.Forms
{
    partial class FormPorudzbine
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblNaslov = new System.Windows.Forms.Label();
            this.lblSortiranje = new System.Windows.Forms.Label();
            this.cmbSortiranje = new System.Windows.Forms.ComboBox();
            this.btnStorniraj = new System.Windows.Forms.Button();
            this.btnIsporuceno = new System.Windows.Forms.Button();
            this.lblPretraga = new System.Windows.Forms.Label();
            this.txtPretraga = new System.Windows.Forms.TextBox();
            this.lblOd = new System.Windows.Forms.Label();
            this.dtpOd = new System.Windows.Forms.DateTimePicker();
            this.lblDo = new System.Windows.Forms.Label();
            this.dtpDo = new System.Windows.Forms.DateTimePicker();
            this.btnPretrazi = new System.Windows.Forms.Button();
            this.btnPrikaziSve = new System.Windows.Forms.Button();
            this.dgvPorudzbine = new System.Windows.Forms.DataGridView();
            this.lblStavke = new System.Windows.Forms.Label();
            this.dgvStavke = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvPorudzbine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStavke)).BeginInit();

            this.SuspendLayout();

            // NASLOV
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Font = new System.Drawing.Font(
                "Georgia", 24F, System.Drawing.FontStyle.Bold);
            this.lblNaslov.ForeColor =
                System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblNaslov.Location =
                new System.Drawing.Point(30, 22);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Text = "Pregled porudžbina";

            // SORTIRANJE
            this.lblSortiranje.AutoSize = true;
            this.lblSortiranje.Font =
                new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.lblSortiranje.ForeColor =
                System.Drawing.Color.FromArgb(90, 55, 70);
            this.lblSortiranje.Location =
                new System.Drawing.Point(850, 25);
            this.lblSortiranje.Name = "lblSortiranje";
            this.lblSortiranje.Text = "Sortiraj porudžbine:";

            this.cmbSortiranje.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortiranje.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSortiranje.Location =
                new System.Drawing.Point(850, 52);
            this.cmbSortiranje.Name = "cmbSortiranje";
            this.cmbSortiranje.Size =
                new System.Drawing.Size(320, 30);

            // PRETRAGA
            this.lblPretraga.AutoSize = true;
            this.lblPretraga.Font =
                new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.lblPretraga.ForeColor =
                System.Drawing.Color.FromArgb(90, 55, 70);
            this.lblPretraga.Location =
                new System.Drawing.Point(30, 105);
            this.lblPretraga.Name = "lblPretraga";
            this.lblPretraga.Text = "Kupac ili broj porudžbine";

            this.txtPretraga.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.txtPretraga.Location =
                new System.Drawing.Point(30, 132);
            this.txtPretraga.Size =
                new System.Drawing.Size(300, 30);
            this.txtPretraga.Name = "txtPretraga";

            // DATUM OD
            this.lblOd.AutoSize = true;
            this.lblOd.Font =
                new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.lblOd.ForeColor =
                System.Drawing.Color.FromArgb(90, 55, 70);
            this.lblOd.Location =
                new System.Drawing.Point(350, 105);
            this.lblOd.Name = "lblOd";
            this.lblOd.Text = "Od datuma";

            this.dtpOd.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.dtpOd.Format =
                System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOd.Location =
                new System.Drawing.Point(350, 132);
            this.dtpOd.Name = "dtpOd";
            this.dtpOd.ShowCheckBox = true;
            this.dtpOd.Checked = false;
            this.dtpOd.Size =
                new System.Drawing.Size(160, 30);

            // DATUM DO
            this.lblDo.AutoSize = true;
            this.lblDo.Font =
                new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.lblDo.ForeColor =
                System.Drawing.Color.FromArgb(90, 55, 70);
            this.lblDo.Location =
                new System.Drawing.Point(530, 105);
            this.lblDo.Name = "lblDo";
            this.lblDo.Text = "Do datuma";

            this.dtpDo.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDo.Format =
                System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDo.Location =
                new System.Drawing.Point(530, 132);
            this.dtpDo.Name = "dtpDo";
            this.dtpDo.ShowCheckBox = true;
            this.dtpDo.Checked = false;
            this.dtpDo.Size =
                new System.Drawing.Size(160, 30);

            // DUGME PRETRAZI
            this.btnPretrazi.BackColor =
                System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnPretrazi.FlatAppearance.BorderSize = 0;
            this.btnPretrazi.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnPretrazi.Font =
                new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.btnPretrazi.ForeColor =
                System.Drawing.Color.White;
            this.btnPretrazi.Location =
                new System.Drawing.Point(730, 126);
            this.btnPretrazi.Size =
                new System.Drawing.Size(150, 40);
            this.btnPretrazi.Name = "btnPretrazi";
            this.btnPretrazi.Text = "Pretraži";
            this.btnPretrazi.UseVisualStyleBackColor = false;

            // DUGME PRIKAZI SVE
            this.btnPrikaziSve.BackColor =
                System.Drawing.Color.FromArgb(135, 110, 120);
            this.btnPrikaziSve.FlatAppearance.BorderSize = 0;
            this.btnPrikaziSve.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnPrikaziSve.Font =
                new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.btnPrikaziSve.ForeColor =
                System.Drawing.Color.White;
            this.btnPrikaziSve.Location =
                new System.Drawing.Point(890, 126);
            this.btnPrikaziSve.Size =
                new System.Drawing.Size(150, 40);
            this.btnPrikaziSve.Name = "btnPrikaziSve";
            this.btnPrikaziSve.Text = "Prikaži sve";
            this.btnPrikaziSve.UseVisualStyleBackColor = false;

            // TABELA PORUDZBINA
            this.dgvPorudzbine.AllowUserToAddRows = false;
            this.dgvPorudzbine.AllowUserToDeleteRows = false;
            this.dgvPorudzbine.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPorudzbine.BackgroundColor =
                System.Drawing.Color.White;
            this.dgvPorudzbine.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            this.dgvPorudzbine.ColumnHeadersHeight = 42;
            this.dgvPorudzbine.EnableHeadersVisualStyles = false;
            this.dgvPorudzbine.Location =
                new System.Drawing.Point(30, 190);
            this.dgvPorudzbine.MultiSelect = false;
            this.dgvPorudzbine.Name = "dgvPorudzbine";
            this.dgvPorudzbine.ReadOnly = true;
            this.dgvPorudzbine.RowHeadersVisible = false;
            this.dgvPorudzbine.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPorudzbine.Size =
                new System.Drawing.Size(1140, 290);

            // NASLOV STAVKI
            this.lblStavke.AutoSize = true;
            this.lblStavke.Font =
                new System.Drawing.Font("Segoe UI", 14F,
                System.Drawing.FontStyle.Bold);
            this.lblStavke.ForeColor =
                System.Drawing.Color.FromArgb(176, 42, 96);
            this.lblStavke.Location =
                new System.Drawing.Point(30, 510);
            this.lblStavke.Name = "lblStavke";
            this.lblStavke.Text = "Stavke izabrane porudžbine";

            // DUGME STORNIRAJ
            this.btnStorniraj.BackColor =
                System.Drawing.Color.FromArgb(135, 75, 95);
            this.btnStorniraj.FlatAppearance.BorderSize = 0;
            this.btnStorniraj.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnStorniraj.Font =
                new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.btnStorniraj.ForeColor =
                System.Drawing.Color.White;
            this.btnStorniraj.Location =
                new System.Drawing.Point(850, 500);
            this.btnStorniraj.Size =
                new System.Drawing.Size(150, 40);
            this.btnStorniraj.Name = "btnStorniraj";
            this.btnStorniraj.Text = "Storniraj";
            this.btnStorniraj.UseVisualStyleBackColor = false;

            // DUGME ISPORUCENO
            this.btnIsporuceno.BackColor =
                System.Drawing.Color.FromArgb(176, 42, 96);
            this.btnIsporuceno.FlatAppearance.BorderSize = 0;
            this.btnIsporuceno.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnIsporuceno.Font =
                new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.btnIsporuceno.ForeColor =
                System.Drawing.Color.White;
            this.btnIsporuceno.Location =
                new System.Drawing.Point(1010, 500);
            this.btnIsporuceno.Size =
                new System.Drawing.Size(160, 40);
            this.btnIsporuceno.Name = "btnIsporuceno";
            this.btnIsporuceno.Text = "Isporučeno";
            this.btnIsporuceno.UseVisualStyleBackColor = false;

            // TABELA STAVKI
            this.dgvStavke.AllowUserToAddRows = false;
            this.dgvStavke.AllowUserToDeleteRows = false;
            this.dgvStavke.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStavke.BackgroundColor =
                System.Drawing.Color.White;
            this.dgvStavke.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            this.dgvStavke.ColumnHeadersHeight = 42;
            this.dgvStavke.EnableHeadersVisualStyles = false;
            this.dgvStavke.Location =
                new System.Drawing.Point(30, 555);
            this.dgvStavke.MultiSelect = false;
            this.dgvStavke.Name = "dgvStavke";
            this.dgvStavke.ReadOnly = true;
            this.dgvStavke.RowHeadersVisible = false;
            this.dgvStavke.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStavke.Size =
                new System.Drawing.Size(1140, 175);

            // FORMA
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor =
                System.Drawing.Color.FromArgb(253, 240, 245);
            this.ClientSize =
                new System.Drawing.Size(1200, 760);

            this.Controls.Add(this.dgvStavke);
            this.Controls.Add(this.btnIsporuceno);
            this.Controls.Add(this.btnStorniraj);
            this.Controls.Add(this.lblStavke);
            this.Controls.Add(this.dgvPorudzbine);
            this.Controls.Add(this.btnPrikaziSve);
            this.Controls.Add(this.btnPretrazi);
            this.Controls.Add(this.dtpDo);
            this.Controls.Add(this.lblDo);
            this.Controls.Add(this.dtpOd);
            this.Controls.Add(this.lblOd);
            this.Controls.Add(this.txtPretraga);
            this.Controls.Add(this.lblPretraga);
            this.Controls.Add(this.cmbSortiranje);
            this.Controls.Add(this.lblSortiranje);
            this.Controls.Add(this.lblNaslov);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize =
                new System.Drawing.Size(900, 650);
            this.Name = "FormPorudzbine";
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cvećara - Upravljanje porudžbinama";

            ((System.ComponentModel.ISupportInitialize)(this.dgvPorudzbine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStavke)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblSortiranje;
        private System.Windows.Forms.ComboBox cmbSortiranje;
        private System.Windows.Forms.Button btnStorniraj;
        private System.Windows.Forms.Button btnIsporuceno;
        private System.Windows.Forms.Label lblPretraga;
        private System.Windows.Forms.TextBox txtPretraga;
        private System.Windows.Forms.Label lblOd;
        private System.Windows.Forms.DateTimePicker dtpOd;
        private System.Windows.Forms.Label lblDo;
        private System.Windows.Forms.DateTimePicker dtpDo;
        private System.Windows.Forms.Button btnPretrazi;
        private System.Windows.Forms.Button btnPrikaziSve;
        private System.Windows.Forms.DataGridView dgvPorudzbine;
        private System.Windows.Forms.Label lblStavke;
        private System.Windows.Forms.DataGridView dgvStavke;
    }
}
