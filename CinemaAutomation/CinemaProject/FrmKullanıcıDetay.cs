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
    public partial class FrmKullanıcıDetay : Form
    {
        public FrmKullanıcıDetay()
        {
            InitializeComponent();
        }
        sqlbaglantisi bgl = new sqlbaglantisi();
        public string KGirisAdı;
        private void LblBilgiGuncelle_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmBilgiDüzenleme fr = new FrmBilgiDüzenleme();
            fr.girisadi = LblGirisAdı.Text;
            fr.Show();
        }
        private void FrmKullanıcıDetay_Load(object sender, EventArgs e)
        {
            LblGirisAdı.Text = KGirisAdı;
            //Ad soyad getirme
            SqlCommand komut = new SqlCommand(" Select KullanıcıAd,KullanıcıSoyad From Tbl_Kullanıcılar where KullanıcıGirisAdı=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", LblGirisAdı.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                LblAdSoyad.Text = dr[0] + " " + dr[1];
            }
            bgl.baglanti().Close();

            //Bilet Geçmişi
           
            /*DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * From Tbl_Bilet where KullanıcıGirisAdı= " + KGirisAdı , bgl.baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            bgl.baglanti().Close();*/
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void BtnAnaSayfa_Click(object sender, EventArgs e)
        {
            FrmAnasayfa fr = new FrmAnasayfa();
            fr.Show();
            this.Hide();
        }
    }
}
