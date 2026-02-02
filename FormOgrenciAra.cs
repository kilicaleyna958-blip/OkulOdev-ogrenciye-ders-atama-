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
    public partial class FormOgrenciAra : Form
    {
        public FormOgrenciAra()
        {
            InitializeComponent();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (var con = new SqliteConnection("Data Source=okul.db"))
            {
                con.Open();

                var cmd = con.CreateCommand();
                cmd.CommandText =
                @"SELECT Ad, Soyad 
          FROM Ogrenciler 
          WHERE Numara = $numara;";

                cmd.Parameters.AddWithValue("$numara", txtNumaraAra.Text);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblAdSonuc.Text = reader["Ad"].ToString();
                        lblSoyadSonuc.Text = reader["Soyad"].ToString();
                    }
                    else
                    {
                        lblAdSonuc.Text = "Bulunamadı";
                        lblSoyadSonuc.Text = "-";
                    }
                }
            }
        }

        private void lblAdText_Click(object sender, EventArgs e)
        {

        }

        private void txtNumaraAra_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
