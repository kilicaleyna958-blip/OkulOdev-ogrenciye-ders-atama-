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
    public partial class FormDersAtamaListe : Form
    {
        public FormDersAtamaListe()
        {
            InitializeComponent();
        }

        private void FormDersAtamaListe_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            using (var con = new SqliteConnection("Data Source=okul.db"))
            {
                con.Open();

                var cmd = con.CreateCommand();
                cmd.CommandText = @"
        SELECT 
            OgrenciNo,
            DersKodu
        FROM DersAtamalar
        WHERE OgrenciNo = @no
        ";

                int ogrNo;
                if (!int.TryParse(txtOgrNo.Text, out ogrNo))
                {
                    MessageBox.Show("Öğrenci numarası sadece sayı olmalıdır.");
                    return;
                }

                cmd.Parameters.Add("@no", SqliteType.Integer).Value = ogrNo;

                var reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                dataGridView1.DataSource = dt;
            }
        }

        private void txtOgrNo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
