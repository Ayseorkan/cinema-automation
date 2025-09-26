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
    public partial class FrmSeansEkle : Form
    {
        public FrmSeansEkle()
        {
            InitializeComponent();
        }
        sqlbaglantisi bgl = new sqlbaglantisi();

        string seans = "";

        private void RadioButtonSeciliyse()
        {
            if (radioButton1.Checked == true)
                seans = radioButton1.Text;
            else if (radioButton2.Checked == true)
                seans = radioButton2.Text;
            else if (radioButton3.Checked == true)
                seans = radioButton3.Text;
            else if (radioButton4.Checked == true)
                seans = radioButton4.Text;
            else if (radioButton5.Checked == true)
                seans = radioButton5.Text;
            else if (radioButton6.Checked == true)
                seans = radioButton6.Text;

        }



        private void BtnEkle_Click(object sender, EventArgs e)
        {
            RadioButtonSeciliyse();

            if(seans != "")
            {
                SqlCommand komut = new SqlCommand("insert into Tbl_Seanslar (FilmAdı,SalonAdı,Tarih,SeansSaati) values (@p1,@p2,@p3,@p4)", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", CmbFilm.Text);
                komut.Parameters.AddWithValue("@p2", CmbSalon.Text);
                komut.Parameters.AddWithValue("@p3", dateTimePicker1.Text);
                komut.Parameters.AddWithValue("@p4", seans);
                komut.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("Seans İşlemi Gerçekleşmiştir.", "Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if(seans == "")
            {
                MessageBox.Show("Seans Seçimi Yapmadınız.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            CmbSalon.Text = "";
            CmbFilm.Text = "";
            dateTimePicker1.Text = DateTime.Now.ToShortDateString();

        }
        private void FrmSeansEkle_Load(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Select FilmAd from Tbl_Filmler", bgl.baglanti());
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                CmbFilm.Items.Add(dr[0].ToString());
            }
            bgl.baglanti().Close();
            SqlCommand komut1 = new SqlCommand("Select SalonNo From Tbl_Salonlar", bgl.baglanti());
            SqlDataReader dr1 = komut1.ExecuteReader();
            while (dr1.Read())
            {
                CmbSalon.Items.Add(dr1[0].ToString());
            }
            bgl.baglanti().Close();


        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            foreach (Control item3 in groupBox1.Controls)
            {
                item3.Enabled = true;
            }

            DateTime bugun = DateTime.Parse(DateTime.Now.ToShortDateString());
            DateTime yeni = DateTime.Parse(dateTimePicker1.Text);

            if(yeni == bugun)
            {

            }
            else if(yeni > bugun)
            {
                SqlCommand komut = new SqlCommand("Select * From Tbl_Seanslar where SalonAdı='" + CmbSalon.Text + "' and Tarih='" + dateTimePicker1.Text + "'", bgl.baglanti());
                SqlDataReader dr = komut.ExecuteReader();
                while (dr.Read() == true)
                {
                    foreach ( Control item1 in groupBox1.Controls)
                    {
                        if(dr["SeansSaati"].ToString() == item1.Text)
                        {
                            item1.Enabled = false;
                        }
                    }
                }
                bgl.baglanti().Close();
            }
            else
            {
                MessageBox.Show("Geçmişe Dönük Seans Yapılamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dateTimePicker1.Text = DateTime.Now.ToShortDateString();
            }

        }
    }
}
