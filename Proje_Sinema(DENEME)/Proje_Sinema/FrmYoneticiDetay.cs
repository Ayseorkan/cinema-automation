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
    public partial class FrmYoneticiDetay : Form
    {
        public FrmYoneticiDetay()
        {
            InitializeComponent();
        }
        sqlbaglantisi bgl = new sqlbaglantisi();


        private void FrmYoneticiDetay_Load(object sender, EventArgs e)
        {

            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter("Select * From Tbl_Filmler", bgl.baglanti());
            da1.Fill(dt1);
            dataGridView1.DataSource = dt1;
            bgl.baglanti().Close();

        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("insert into Tbl_Filmler (FilmAd,FilmTur,FilmSüre,FilmTarih) values (@d1,@d2,@d3,@d4)", bgl.baglanti());
            komut.Parameters.AddWithValue("@d1", TxtFilmAd.Text);
            komut.Parameters.AddWithValue("@d2", TxtTur.Text);         
            komut.Parameters.AddWithValue("@d3", TxtSure.Text);
            komut.Parameters.AddWithValue("@d4",dateTimePicker1.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Film Eklendi", " Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            Txtİd.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            TxtFilmAd.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            TxtTur.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();           
            TxtSure.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            dateTimePicker1.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Delete From Tbl_Filmler where FilmAd=@p1 ", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", TxtFilmAd.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Film Silinmiştir", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Update Tbl_Filmler set FilmAd=@d1,FilmTur=@d2,FilmSüre=@d3,FilmTarih=@d4 where Filmid=@d5", bgl.baglanti());
            komut.Parameters.AddWithValue("@d1", TxtFilmAd.Text);
            komut.Parameters.AddWithValue("@d2", TxtTur.Text);          
            komut.Parameters.AddWithValue("@d3", TxtSure.Text);
            komut.Parameters.AddWithValue("@d4", dateTimePicker1.Text);
            komut.Parameters.AddWithValue("@d5", Txtİd.Text);

            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Film Bilgileri Güncellendi", " Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void BtnBiletSilme_Click(object sender, EventArgs e)
        {
            FrmBiletSilme fr = new FrmBiletSilme();
            fr.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmSeansEkle frs = new FrmSeansEkle();
            frs.Show();
        }
    }
}
