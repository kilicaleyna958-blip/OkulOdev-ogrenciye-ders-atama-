namespace OkulOdev
{
    partial class FormOgrenciKayit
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
            lblad = new Label();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtNumara = new TextBox();
            btnKaydet = new Button();
            lblSoyad = new Label();
            lblNumara = new Label();
            SuspendLayout();
            // 
            // lblad
            // 
            lblad.AutoSize = true;
            lblad.Location = new Point(305, 102);
            lblad.Name = "lblad";
            lblad.Size = new Size(22, 15);
            lblad.TabIndex = 0;
            lblad.Text = "Ad";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(421, 94);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(100, 23);
            txtAd.TabIndex = 1;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(421, 123);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(100, 23);
            txtSoyad.TabIndex = 2;
            // 
            // txtNumara
            // 
            txtNumara.Location = new Point(421, 152);
            txtNumara.Name = "txtNumara";
            txtNumara.Size = new Size(100, 23);
            txtNumara.TabIndex = 3;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(352, 205);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(75, 23);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(305, 131);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(39, 15);
            lblSoyad.TabIndex = 5;
            lblSoyad.Text = "Soyad";
            // 
            // lblNumara
            // 
            lblNumara.AutoSize = true;
            lblNumara.Location = new Point(305, 160);
            lblNumara.Name = "lblNumara";
            lblNumara.Size = new Size(50, 15);
            lblNumara.TabIndex = 6;
            lblNumara.Text = "Numara";
            // 
            // FormOgrenciKayit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblNumara);
            Controls.Add(lblSoyad);
            Controls.Add(btnKaydet);
            Controls.Add(txtNumara);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(lblad);
            Name = "FormOgrenciKayit";
            Text = "FormOgrenciKayit";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblad;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtNumara;
        private Button btnKaydet;
        private Label lblSoyad;
        private Label lblNumara;
    }
}