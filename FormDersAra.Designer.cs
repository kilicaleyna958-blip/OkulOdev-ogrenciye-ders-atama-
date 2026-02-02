namespace OkulOdev
{
    partial class FormDersAra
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
            lblDersKodu = new Label();
            btnAra = new Button();
            txtDersKodu = new TextBox();
            SuspendLayout();
            // 
            // lblDersKodu
            // 
            lblDersKodu.AutoSize = true;
            lblDersKodu.Location = new Point(289, 113);
            lblDersKodu.Name = "lblDersKodu";
            lblDersKodu.Size = new Size(61, 15);
            lblDersKodu.TabIndex = 0;
            lblDersKodu.Text = "Ders Kodu";
            // 
            // btnAra
            // 
            btnAra.Location = new Point(333, 154);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(75, 23);
            btnAra.TabIndex = 1;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            // 
            // txtDersKodu
            // 
            txtDersKodu.Location = new Point(387, 105);
            txtDersKodu.Name = "txtDersKodu";
            txtDersKodu.Size = new Size(100, 23);
            txtDersKodu.TabIndex = 2;
            // 
            // FormDersAra
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtDersKodu);
            Controls.Add(btnAra);
            Controls.Add(lblDersKodu);
            Name = "FormDersAra";
            Text = "FormDersAra";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDersKodu;
        private Button btnAra;
        private TextBox txtDersKodu;
    }
}