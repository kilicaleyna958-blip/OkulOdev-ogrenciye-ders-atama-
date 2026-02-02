namespace OkulOdev
{
    partial class FormDersKayit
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
            lblDersAdi = new Label();
            lblDersKodu = new Label();
            btnDersKaydet = new Button();
            txtDersAdi = new TextBox();
            txtDersKodu = new TextBox();
            SuspendLayout();
            // 
            // lblDersAdi
            // 
            lblDersAdi.AutoSize = true;
            lblDersAdi.Location = new Point(340, 114);
            lblDersAdi.Name = "lblDersAdi";
            lblDersAdi.Size = new Size(51, 15);
            lblDersAdi.TabIndex = 0;
            lblDersAdi.Text = "Ders Adı";
            // 
            // lblDersKodu
            // 
            lblDersKodu.AutoSize = true;
            lblDersKodu.Location = new Point(340, 154);
            lblDersKodu.Name = "lblDersKodu";
            lblDersKodu.Size = new Size(61, 15);
            lblDersKodu.TabIndex = 1;
            lblDersKodu.Text = "Ders Kodu";
            // 
            // btnDersKaydet
            // 
            btnDersKaydet.Location = new Point(362, 191);
            btnDersKaydet.Name = "btnDersKaydet";
            btnDersKaydet.Size = new Size(75, 23);
            btnDersKaydet.TabIndex = 2;
            btnDersKaydet.Text = "Kaydet";
            btnDersKaydet.UseVisualStyleBackColor = true;
            btnDersKaydet.Click += btnDersKaydet_Click;
            // 
            // txtDersAdi
            // 
            txtDersAdi.Location = new Point(418, 106);
            txtDersAdi.Name = "txtDersAdi";
            txtDersAdi.Size = new Size(100, 23);
            txtDersAdi.TabIndex = 3;
            // 
            // txtDersKodu
            // 
            txtDersKodu.Location = new Point(418, 146);
            txtDersKodu.Name = "txtDersKodu";
            txtDersKodu.Size = new Size(100, 23);
            txtDersKodu.TabIndex = 4;
            // 
            // FormDersKayit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtDersKodu);
            Controls.Add(txtDersAdi);
            Controls.Add(btnDersKaydet);
            Controls.Add(lblDersKodu);
            Controls.Add(lblDersAdi);
            Name = "FormDersKayit";
            Text = "FormDersKayit";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDersAdi;
        private Label lblDersKodu;
        private Button btnDersKaydet;
        private TextBox txtDersAdi;
        private TextBox txtDersKodu;
    }
}