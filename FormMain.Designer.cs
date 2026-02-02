namespace OkulOdev
{
    partial class FormMain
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
            menuStrip1 = new MenuStrip();
            öğrenciToolStripMenuItem = new ToolStripMenuItem();
            öğrenciKayıtToolStripMenuItem = new ToolStripMenuItem();
            araToolStripMenuItem = new ToolStripMenuItem();
            dersToolStripMenuItem = new ToolStripMenuItem();
            dersKayıtToolStripMenuItem = new ToolStripMenuItem();
            dersAraToolStripMenuItem = new ToolStripMenuItem();
            dersAtaToolStripMenuItem = new ToolStripMenuItem();
            dersAtamalarıListeleToolStripMenuItem = new ToolStripMenuItem();
            dersKaydıToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { öğrenciToolStripMenuItem, dersToolStripMenuItem, dersKaydıToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // öğrenciToolStripMenuItem
            // 
            öğrenciToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { öğrenciKayıtToolStripMenuItem, araToolStripMenuItem });
            öğrenciToolStripMenuItem.Name = "öğrenciToolStripMenuItem";
            öğrenciToolStripMenuItem.Size = new Size(61, 20);
            öğrenciToolStripMenuItem.Text = "Öğrenci";
            // 
            // öğrenciKayıtToolStripMenuItem
            // 
            öğrenciKayıtToolStripMenuItem.Name = "öğrenciKayıtToolStripMenuItem";
            öğrenciKayıtToolStripMenuItem.Size = new Size(145, 22);
            öğrenciKayıtToolStripMenuItem.Text = "Öğrenci Kayıt";
            öğrenciKayıtToolStripMenuItem.Click += öğrenciKayıtToolStripMenuItem_Click;
            // 
            // araToolStripMenuItem
            // 
            araToolStripMenuItem.Name = "araToolStripMenuItem";
            araToolStripMenuItem.Size = new Size(145, 22);
            araToolStripMenuItem.Text = "Ara";
            araToolStripMenuItem.Click += araToolStripMenuItem_Click;
            // 
            // dersToolStripMenuItem
            // 
            dersToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { dersKayıtToolStripMenuItem, dersAraToolStripMenuItem, dersAtaToolStripMenuItem, dersAtamalarıListeleToolStripMenuItem });
            dersToolStripMenuItem.Name = "dersToolStripMenuItem";
            dersToolStripMenuItem.Size = new Size(42, 20);
            dersToolStripMenuItem.Text = "Ders";
            dersToolStripMenuItem.Click += dersToolStripMenuItem_Click;
            // 
            // dersKayıtToolStripMenuItem
            // 
            dersKayıtToolStripMenuItem.Name = "dersKayıtToolStripMenuItem";
            dersKayıtToolStripMenuItem.Size = new Size(187, 22);
            dersKayıtToolStripMenuItem.Text = "Ders Kayıt ";
            dersKayıtToolStripMenuItem.Click += dersKayıtToolStripMenuItem_Click;
            // 
            // dersAraToolStripMenuItem
            // 
            dersAraToolStripMenuItem.Name = "dersAraToolStripMenuItem";
            dersAraToolStripMenuItem.Size = new Size(187, 22);
            dersAraToolStripMenuItem.Text = "Ders Ara";
            dersAraToolStripMenuItem.Click += dersAraToolStripMenuItem_Click;
            // 
            // dersAtaToolStripMenuItem
            // 
            dersAtaToolStripMenuItem.Name = "dersAtaToolStripMenuItem";
            dersAtaToolStripMenuItem.Size = new Size(187, 22);
            dersAtaToolStripMenuItem.Text = "Ders Ata";
            dersAtaToolStripMenuItem.Click += dersAtaToolStripMenuItem_Click;
            // 
            // dersAtamalarıListeleToolStripMenuItem
            // 
            dersAtamalarıListeleToolStripMenuItem.Name = "dersAtamalarıListeleToolStripMenuItem";
            dersAtamalarıListeleToolStripMenuItem.Size = new Size(187, 22);
            dersAtamalarıListeleToolStripMenuItem.Text = "Ders Atamaları Listele";
            dersAtamalarıListeleToolStripMenuItem.Click += dersAtamalarıListeleToolStripMenuItem_Click;
            // 
            // dersKaydıToolStripMenuItem
            // 
            dersKaydıToolStripMenuItem.Name = "dersKaydıToolStripMenuItem";
            dersKaydıToolStripMenuItem.Size = new Size(74, 20);
            dersKaydıToolStripMenuItem.Text = "Ders Kaydı";
            dersKaydıToolStripMenuItem.Click += dersKaydıToolStripMenuItem_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormMain";
            Text = "Okul Otomasyonu";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem öğrenciToolStripMenuItem;
        private ToolStripMenuItem öğrenciKayıtToolStripMenuItem;
        private ToolStripMenuItem araToolStripMenuItem;
        private ToolStripMenuItem dersToolStripMenuItem;
        private ToolStripMenuItem dersKayıtToolStripMenuItem;
        private ToolStripMenuItem dersAraToolStripMenuItem;
        private ToolStripMenuItem dersKaydıToolStripMenuItem;
        private ToolStripMenuItem dersAtaToolStripMenuItem;
        private ToolStripMenuItem dersAtamalarıListeleToolStripMenuItem;
    }
}