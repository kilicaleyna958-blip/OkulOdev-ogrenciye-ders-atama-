namespace OkulOdev
{
    partial class FormDersAtama
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblOgrenci = new Label();
            cmbOgrenci = new ComboBox();
            lblDers = new Label();
            cmbDers = new ComboBox();
            btnDersAta = new Button();
            SuspendLayout();
            // 
            // lblOgrenci
            // 
            lblOgrenci.AutoSize = true;
            lblOgrenci.Location = new Point(335, 88);
            lblOgrenci.Name = "lblOgrenci";
            lblOgrenci.Size = new Size(49, 15);
            lblOgrenci.TabIndex = 0;
            lblOgrenci.Text = "Öğrenci";
            // 
            // cmbOgrenci
            // 
            cmbOgrenci.FormattingEnabled = true;
            cmbOgrenci.Location = new Point(423, 80);
            cmbOgrenci.Name = "cmbOgrenci";
            cmbOgrenci.Size = new Size(121, 23);
            cmbOgrenci.TabIndex = 1;
            // 
            // lblDers
            // 
            lblDers.AutoSize = true;
            lblDers.Location = new Point(335, 127);
            lblDers.Name = "lblDers";
            lblDers.Size = new Size(30, 15);
            lblDers.TabIndex = 2;
            lblDers.Text = "Ders";
            // 
            // cmbDers
            // 
            cmbDers.FormattingEnabled = true;
            cmbDers.Location = new Point(423, 119);
            cmbDers.Name = "cmbDers";
            cmbDers.Size = new Size(121, 23);
            cmbDers.TabIndex = 3;
            // 
            // btnDersAta
            // 
            btnDersAta.Location = new Point(369, 167);
            btnDersAta.Name = "btnDersAta";
            btnDersAta.Size = new Size(75, 23);
            btnDersAta.TabIndex = 4;
            btnDersAta.Text = "Dersi Ata";
            btnDersAta.UseVisualStyleBackColor = true;
            btnDersAta.Click += btnDersAta_Click;
            // 
            // FormDersAtama
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDersAta);
            Controls.Add(cmbDers);
            Controls.Add(lblDers);
            Controls.Add(cmbOgrenci);
            Controls.Add(lblOgrenci);
            Name = "FormDersAtama";
            Text = "FormDersAtama";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOgrenci;
        private ComboBox cmbOgrenci;
        private Label lblDers;
        private ComboBox cmbDers;
        private Button btnDersAta;
    }
}