using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OkulOdev
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            TablolariOlustur();

            void TablolariOlustur()
            {
                using (var con = new SqliteConnection("Data Source=okul.db"))
                {
                    con.Open();

                    var cmd = con.CreateCommand();
                    cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS DersKaydi (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            OgrenciNo TEXT,
            Ad TEXT,
            Soyad TEXT,
            DersAdi TEXT,
            DersKodu TEXT
        );
        ";

                    cmd.ExecuteNonQuery();
                }
            }

        }

        private void öğrenciKayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormOgrenciKayit frm = new FormOgrenciKayit();
            frm.MdiParent = this;
            frm.Show();
        }

        private void araToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dersKayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDersKayit frm = new FormDersKayit();
            frm.MdiParent = this;
            frm.Show();
        }

        private void dersAraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDersAra frm = new FormDersAra();
            frm.MdiParent = this;
            frm.Show();
        }

        private void dersAtaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDersAtama frm = new FormDersAtama();
            frm.MdiParent = this;
            frm.Show();
        }

        private void dersAtamalarıListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDersAtamaListe frm = new FormDersAtamaListe();
            frm.MdiParent = this;
            frm.Show();
        }

        private void dersToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dersKaydıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDersAtama frm = new FormDersAtama();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}
