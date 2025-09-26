using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Proje_Sinema
{
    public partial class FrmBiletSilme : Form
    {
        public FrmBiletSilme()
        {
            InitializeComponent();
        }
        sqlbaglantisi bgl = new sqlbaglantisi();
        private void FrmBiletSilme_Load(object sender, EventArgs e)
        {

             DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * From Tbl_Bilet ", bgl.baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            bgl.baglanti().Close();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            Txtid.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            CmbFilmAd.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            CmbSalon.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            CmbSeans.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            TxtKoltuk.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            TxtTarih.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
            TxtGirisAdı.Text = dataGridView1.Rows[secilen].Cells[6].Value.ToString();
            TxtAd.Text = dataGridView1.Rows[secilen].Cells[7].Value.ToString();
            TxtSoyad.Text = dataGridView1.Rows[secilen].Cells[8].Value.ToString();
            
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Delete From Tbl_Bilet where Biletid=@p1 ", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", Txtid.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Film Silinmiştir", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }
    }
}
