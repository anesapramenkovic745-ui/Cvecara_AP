namespace Cvecara_AP.Forms
{
    partial class FormMojePorudzbine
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
            this.dgvPorudzbine = new System.Windows.Forms.DataGridView();
            this.lblStavke = new System.Windows.Forms.Label();
            this.dgvStavke = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPorudzbine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStavke)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNaslov
            // 
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(214, 51, 108);
            this.lblNaslov.Location = new System.Drawing.Point(20, 15);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Text = "Moje porudžbine";
            // 
            // dgvPorudzbine
            // 
            this.dgvPorudzbine.AllowUserToAddRows = false;
            this.dgvPorudzbine.AllowUserToDeleteRows = false;
            this.dgvPorudzbine.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPorudzbine.BackgroundColor = System.Drawing.Color.White;
            this.dgvPorudzbine.Location = new System.Drawing.Point(20, 70);
            this.dgvPorudzbine.MultiSelect = false;
            this.dgvPorudzbine.Name = "dgvPorudzbine";
            this.dgvPorudzbine.ReadOnly = true;
            this.dgvPorudzbine.RowHeadersVisible = false;
            this.dgvPorudzbine.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPorudzbine.Size = new System.Drawing.Size(760, 200);
            this.dgvPorudzbine.TabIndex = 1;
            // 
            // lblStavke
            // 
            this.lblStavke.AutoSize = true;
            this.lblStavke.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStavke.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblStavke.Location = new System.Drawing.Point(20, 290);
            this.lblStavke.Name = "lblStavke";
            this.lblStavke.TabIndex = 2;
            this.lblStavke.Text = "Kupljeno cveće";
            // 
            // dgvStavke
            // 
            this.dgvStavke.AllowUserToAddRows = false;
            this.dgvStavke.AllowUserToDeleteRows = false;
            this.dgvStavke.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStavke.BackgroundColor = System.Drawing.Color.White;
            this.dgvStavke.Location = new System.Drawing.Point(20, 320);
            this.dgvStavke.MultiSelect = false;
            this.dgvStavke.Name = "dgvStavke";
            this.dgvStavke.ReadOnly = true;
            this.dgvStavke.RowHeadersVisible = false;
            this.dgvStavke.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStavke.Size = new System.Drawing.Size(760, 200);
            this.dgvStavke.TabIndex = 3;
            // 
            // FormMojePorudzbine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 250, 252);
            this.ClientSize = new System.Drawing.Size(800, 540);
            this.Controls.Add(this.dgvStavke);
            this.Controls.Add(this.lblStavke);
            this.Controls.Add(this.dgvPorudzbine);
            this.Controls.Add(this.lblNaslov);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMojePorudzbine";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Moje porudžbine";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPorudzbine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStavke)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.DataGridView dgvPorudzbine;
        private System.Windows.Forms.Label lblStavke;
        private System.Windows.Forms.DataGridView dgvStavke;
    }
}