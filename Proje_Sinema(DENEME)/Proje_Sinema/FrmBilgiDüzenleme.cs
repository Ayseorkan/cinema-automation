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
    public partial class FrmBilgiDüzenleme : Form
    {
        public FrmBilgiDüzenleme()
        {
            InitializeComponent();
        }
        public string girisadi;
        sqlbaglantisi bgl = new sqlbaglantisi();
        private void FrmBilgiDüzenleme_Load(object sender, EventArgs e)
        {
            TxtGirisAdı.Text = girisadi;
            SqlCommand komut = new SqlCommand(" Select * From Tbl_Kullanıcılar where KullanıcıGirisAdı=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1",TxtGirisAdı.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                Txtid.Text = dr[0].ToString();
                TxtAd.Text = dr[1].ToString();
                TxtSoyad.Text = dr[2].ToString();
                TxtSifre.Text = dr[4].ToString();
                MskTelefon.Text = dr[5].ToString();
            }    
            bgl.baglanti().Close();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            SqlCommand komut2 = new SqlCommand(" Update Tbl_Kullanıcılar set KullanıcıAd=@p1,KullanıcıSoyad=@p2,KullanıcıGirisAdı=@p3,KullanıcıSifre=@p4,KullanıcıTelefon=@p5 where Kullanıcıid=@p6", bgl.baglanti());
            komut2.Parameters.AddWithValue("@p1", TxtAd.Text);
            komut2.Parameters.AddWithValue("@p2", TxtSoyad.Text);
            komut2.Parameters.AddWithValue("@p3", TxtGirisAdı.Text);
            komut2.Parameters.AddWithValue("@p4", TxtSifre.Text);
            komut2.Parameters.AddWithValue("@p5", MskTelefon.Text);
            komut2.Parameters.AddWithValue("@p6", Txtid.Text);
           
          
            komut2.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Bilgileriniz Güncellenmiştir", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }

        private void TxtGirisAdı_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
