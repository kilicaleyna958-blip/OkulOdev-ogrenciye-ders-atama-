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
    public partial class FormDersAtama : Form
    {
        public FormDersAtama()
        {
            InitializeComponent();
            TabloOlustur();
            OgrencileriYukle();
            DersleriYukle();
        }
        void TabloOlustur()
        {
            using (var con = new SqliteConnection("Data Source=okul.db"))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText =
                @"CREATE TABLE IF NOT EXISTS DersAtamalar (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            OgrenciNo INTEGER,
            DersAdi TEXT
        )";
                cmd.ExecuteNonQuery();
            }
        }


        void OgrencileriYukle()
        {
            using (var con = new SqliteConnection("Data Source=okul.db"))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT numara FROM ogrenciler";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbOgrenci.Items.Add(reader["numara"].ToString());
                    }
                }
            }
        }

        void DersleriYukle()
        {
            using (var con = new SqliteConnection("Data Source=okul.db"))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT dersAdi FROM dersler";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbDers.Items.Add(reader["dersAdi"].ToString());
                    }
                }
            }
        }

        private void btnDersAta_Click(object sender, EventArgs e)
        {
            using (var con = new SqliteConnection("Data Source=okul.db"))
            {
                con.Open();
                var cmd = con.CreateCommand();

                cmd.CommandText =
                "INSERT INTO DersAtamalar (OgrenciNo, DersAdi) VALUES (@no, @ders)";

                int ogrNo = int.Parse(cmbOgrenci.Text);
                cmd.Parameters.Add("@no", SqliteType.Integer).Value = ogrNo;
                cmd.Parameters.AddWithValue("@ders", cmbDers.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Ders öğrenciye başarıyla atandı ");
        }






    }
}
