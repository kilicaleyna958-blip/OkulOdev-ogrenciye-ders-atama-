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
    public partial class FormDersKayit : Form
    {
        public FormDersKayit()
        {
            InitializeComponent();
        }

        private void btnDersKaydet_Click(object sender, EventArgs e)
        {
            using (var con = new SqliteConnection("Data Source=okul.db"))
            {
                con.Open();

                var cmd = con.CreateCommand();
                cmd.CommandText =
                @"INSERT INTO Dersler (DersAdi, DersKodu)
          VALUES ($ad, $kod);";

                cmd.Parameters.AddWithValue("$ad", txtDersAdi.Text);
                cmd.Parameters.AddWithValue("$kod", txtDersKodu.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Ders kaydedildi");

            txtDersAdi.Clear();
            txtDersKodu.Clear();
        }
    }
}
