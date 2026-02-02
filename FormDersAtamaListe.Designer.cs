namespace OkulOdev
{
    partial class FormDersAtamaListe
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
            lblOgrNo = new Label();
            txtOgrNo = new TextBox();
            btnListele = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblOgrNo
            // 
            lblOgrNo.AutoSize = true;
            lblOgrNo.Location = new Point(309, 70);
            lblOgrNo.Name = "lblOgrNo";
            lblOgrNo.Size = new Size(68, 15);
            lblOgrNo.TabIndex = 0;
            lblOgrNo.Text = "Öğrenci No";
            // 
            // txtOgrNo
            // 
            txtOgrNo.Location = new Point(423, 62);
            txtOgrNo.Name = "txtOgrNo";
            txtOgrNo.Size = new Size(100, 23);
            txtOgrNo.TabIndex = 1;
            txtOgrNo.TextChanged += txtOgrNo_TextChanged;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(356, 117);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(75, 23);
            btnListele.TabIndex = 2;
            btnListele.Text = "Dersleri Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(283, 164);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(240, 150);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // FormDersAtamaListe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(btnListele);
            Controls.Add(txtOgrNo);
            Controls.Add(lblOgrNo);
            Name = "FormDersAtamaListe";
            Text = "FormDersAtamaListe";
            Load += FormDersAtamaListe_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOgrNo;
        private TextBox txtOgrNo;
        private Button btnListele;
        private DataGridView dataGridView1;
    }
}