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
    public partial class FormOgrenciKayit : Form
    {
        public FormOgrenciKayit()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            using (var con = new SqliteConnection("Data Source=okul.db"))
            {
                con.Open();

                var cmd = con.CreateCommand();
                cmd.CommandText =
                @"INSERT INTO Ogrenciler (Ad, Soyad, Numara)
          VALUES ($ad, $soyad, $numara);";

                cmd.Parameters.AddWithValue("$ad", txtAd.Text);
                cmd.Parameters.AddWithValue("$soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("$numara", txtNumara.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Öğrenci kaydedildi");

            txtAd.Clear();
            txtSoyad.Clear();
            txtNumara.Clear();
        }
    }
}
