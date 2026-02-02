namespace OkulOdev
{
    partial class FormOgrenciAra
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
            lblNumara = new Label();
            lblAdText = new Label();
            lblAdSonuc = new Label();
            btnAra = new Button();
            txtNumaraAra = new TextBox();
            lblSoyadText = new Label();
            lblSoyadSonuc = new Label();
            SuspendLayout();
            // 
            // lblNumara
            // 
            lblNumara.AutoSize = true;
            lblNumara.Location = new Point(327, 77);
            lblNumara.Name = "lblNumara";
            lblNumara.Size = new Size(50, 15);
            lblNumara.TabIndex = 0;
            lblNumara.Text = "Numara";
            // 
            // lblAdText
            // 
            lblAdText.AutoSize = true;
            lblAdText.Location = new Point(327, 164);
            lblAdText.Name = "lblAdText";
            lblAdText.Size = new Size(25, 15);
            lblAdText.TabIndex = 1;
            lblAdText.Text = "Ad:";
            lblAdText.Click += lblAdText_Click;
            // 
            // lblAdSonuc
            // 
            lblAdSonuc.AutoSize = true;
            lblAdSonuc.Location = new Point(397, 164);
            lblAdSonuc.Name = "lblAdSonuc";
            lblAdSonuc.Size = new Size(12, 15);
            lblAdSonuc.TabIndex = 2;
            lblAdSonuc.Text = "-";
            // 
            // btnAra
            // 
            btnAra.Location = new Point(367, 107);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(75, 23);
            btnAra.TabIndex = 3;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // txtNumaraAra
            // 
            txtNumaraAra.Location = new Point(419, 69);
            txtNumaraAra.Name = "txtNumaraAra";
            txtNumaraAra.Size = new Size(100, 23);
            txtNumaraAra.TabIndex = 4;
            txtNumaraAra.TextChanged += txtNumaraAra_TextChanged;
            // 
            // lblSoyadText
            // 
            lblSoyadText.AutoSize = true;
            lblSoyadText.Location = new Point(327, 189);
            lblSoyadText.Name = "lblSoyadText";
            lblSoyadText.Size = new Size(42, 15);
            lblSoyadText.TabIndex = 5;
            lblSoyadText.Text = "Soyad:";
            // 
            // lblSoyadSonuc
            // 
            lblSoyadSonuc.AutoSize = true;
            lblSoyadSonuc.Location = new Point(397, 189);
            lblSoyadSonuc.Name = "lblSoyadSonuc";
            lblSoyadSonuc.Size = new Size(12, 15);
            lblSoyadSonuc.TabIndex = 6;
            lblSoyadSonuc.Text = "-";
            // 
            // FormOgrenciAra
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSoyadSonuc);
            Controls.Add(lblSoyadText);
            Controls.Add(txtNumaraAra);
            Controls.Add(btnAra);
            Controls.Add(lblAdSonuc);
            Controls.Add(lblAdText);
            Controls.Add(lblNumara);
            Name = "FormOgrenciAra";
            Text = "FormOgrenciAra";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumara;
        private Label lblAdText;
        private Label lblAdSonuc;
        private Button btnAra;
        private TextBox txtNumaraAra;
        private Label lblSoyadText;
        private Label lblSoyadSonuc;
    }
}