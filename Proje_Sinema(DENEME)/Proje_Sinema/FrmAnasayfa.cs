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
    public partial class FrmAnasayfa : Form
    {
        public FrmAnasayfa()
        {
            InitializeComponent();
        }

         int sayac = 0;
        sqlbaglantisi bgl = new sqlbaglantisi();

        private void Bos_Koltuklar()
        {
            sayac = 1;
            for (int i = 0; i < 8; i++)
            {

                for (int j = 0; j < 9; j++)
                {
                    Button btn = new Button();
                    btn.Size = new Size(30, 30);
                    btn.BackColor = Color.White;
                    btn.Location = new Point(j * 30 + 20, i * 30 + 20);
                    btn.Name = sayac.ToString();
                    btn.Text = sayac.ToString();
                    if (j == 4)
                    {
                        continue;
                    }
                    sayac++;
                    this.panel1.Controls.Add(btn);
                    btn.Click += Btn_Click;
                }

            }
        }
        private void ComboDoluKoltuk()
        {

            Cmbkoltukiptal.Items.Clear();
            Cmbkoltukiptal.Text = "";

            foreach (Control item in panel1.Controls)
            {
                if(item is Button)
                {
                    if(item.BackColor == Color.Red)
                    {
                        Cmbkoltukiptal.Items.Add(item.Text);
                    }
                }
            }
        }

        private void DoluKoltukRenklendir()
        {
            foreach (Control item in panel1.Controls)
            {
                if(item is Button)
                {
                    item.BackColor = Color.White;

                }
            }

        }
        private void SqlDoluKoltuk()
        {
            SqlCommand komut = new SqlCommand("Select *From Tbl_Bilet where BiletFilm='" + CmbFilmAd.SelectedItem + "' and BiletSalon='" + CmbSalon.SelectedItem + "'and BiletTarih='" + CmbTarih.SelectedItem + "'and BiletSeans='" + CmbSeans.SelectedItem + "'", bgl.baglanti());
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                foreach (Control item in panel1.Controls)
                {
                    if(item is Button)
                    {
                        if (dr["BiletKoltuk"].ToString() == item.Text)
                        {
                            item.BackColor = Color.Red;
                        }

                    }
                }
            }
            bgl.baglanti().Close();
        }

        private void FilmSeansi_Getir()
        {
            CmbSeans.Text="";
            CmbSeans.Items.Clear();

            SqlCommand komut = new SqlCommand("Select * From Tbl_Seanslar where FilmAdı='" + CmbFilmAd.SelectedItem + "'and SalonAdı='" + CmbSalon.SelectedItem + "'and Tarih='" + CmbTarih.SelectedItem + "'", bgl.baglanti());
            SqlDataReader read = komut.ExecuteReader();
            while (read.Read())
            {
                if(DateTime.Parse(read["Tarih"].ToString()) == DateTime.Parse(DateTime.Now.ToShortDateString()))
                {
                    if(DateTime.Parse(read["Seans"].ToString()) > DateTime.Parse(DateTime.Now.ToShortDateString()))
                    {
                        CmbSeans.Items.Add(read["Seans"].ToString());
                    }
                }
                else if(DateTime.Parse(read["Tarih"].ToString()) > DateTime.Parse(DateTime.Now.ToShortDateString()))
                {
                    CmbSeans.Items.Add(read["Seans"].ToString());
                }
            }
            bgl.baglanti().Close();
        }

        private void SalonveFilmGetir(ComboBox combo,string sql1,string sql2)
        {
            SqlCommand komut = new SqlCommand(sql1, bgl.baglanti());
            SqlDataReader read = komut.ExecuteReader();
            while (read.Read())
            {
                combo.Items.Add(read[sql2].ToString());
            }
            bgl.baglanti().Close();
        }

        private void FrmAnasayfa_Load(object sender, EventArgs e)

        {
            

            SalonveFilmGetir(CmbFilmAd, "Select * From Tbl_Filmler", "FilmAd");
            SalonveFilmGetir(CmbSalon, "Select * From Tbl_Salonlar", "SalonNo");

        }

        private void CmbFilmAd_SelectedIndexChanged(object sender, EventArgs e)
        {

            //DoluKoltukRenklendir();
            //ComboDoluKoltuk();

        }
        private void Btn_Click(object sender, EventArgs e)
        {
            Button b =(Button)sender;
            if(b.BackColor == Color.White)
            {
                TxtKoltuk.Text = b.Text;

            }
        }
        private void BtnKaydet_Click(object sender, EventArgs e)
        {

            if(TxtKoltuk.Text != "")
            {
                try
                {
                       SqlCommand komutkaydet = new SqlCommand("insert into Tbl_Bilet (BiletFilm,BiletSalon,BiletSeans,BiletKoltuk,BiletTarih,KullanıcıGirisAdı,KullanıcıAd,KullanıcıSoyad,BiletFiyat) values (@r1,@r2,@r3,@r4,@r5,@r6,@r7,@r8,@r9)", bgl.baglanti());
                       komutkaydet.Parameters.AddWithValue("@r1", CmbFilmAd.Text);
                       komutkaydet.Parameters.AddWithValue("@r2", CmbSalon.Text);
                       komutkaydet.Parameters.AddWithValue("@r3", CmbSeans.Text);
                       komutkaydet.Parameters.AddWithValue("@r4", TxtKoltuk.Text);
                       komutkaydet.Parameters.AddWithValue("@r5", CmbTarih.Text);
                       komutkaydet.Parameters.AddWithValue("@r6", TxtGirisAdı.Text);
                       komutkaydet.Parameters.AddWithValue("@r7", TxtAd.Text);
                       komutkaydet.Parameters.AddWithValue("@r8", TxtSoyad.Text);
                       komutkaydet.Parameters.AddWithValue("@r9", LblFiyat.Text);
                       komutkaydet.ExecuteNonQuery();
                       bgl.baglanti().Close();
                       MessageBox.Show("Bilet Oluşturuldu");

                }
                catch
                {
                    MessageBox.Show("Bilet Oluşturulamadı.Hata");
                }
            }
            else
            {
                MessageBox.Show("Koltuk Seçimi Yapmadınız.");
            }
        }

        private void CmbSalon_SelectedIndexChanged(object sender, EventArgs e)
        {
            

            CmbTarih.Items.Clear();//sonradan eklenen

            SqlCommand komut1 = new SqlCommand("Select Tarih From Tbl_Seanslar Where FilmAdı='" + CmbFilmAd.SelectedItem + "' and SalonAdı='" + CmbSalon.SelectedItem + "'", bgl.baglanti());
            SqlDataReader dr = komut1.ExecuteReader();
            /* while (dr.Read())
             {
                 CmbTarih.Items.Add(dr[0].ToString());
             }
             bgl.baglanti().Close();*/
            while (dr.Read())
            {
                if (DateTime.Parse(dr["Tarih"].ToString()) >= DateTime.Parse(DateTime.Now.ToShortDateString()))
                {
                    if (!CmbTarih.Items.Contains(dr["Tarih"].ToString()))//aynı tarihe ait iki tane tarih comboboxda karşımıza çıkmasın diye koşul koyduk
                    {
                        CmbTarih.Items.Add(dr["Tarih"].ToString());

                    }
                }

            }
            bgl.baglanti().Close();


        }

        private void TxtGirisAdı_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

            if (radioButton1.Checked == true)
            {
                LblFiyat.Text = "12 TL";
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

            if (radioButton2.Checked == true)
            {
                LblFiyat.Text = "17 TL";

            }
        }

        private void LblFiyat_TextChanged(object sender, EventArgs e)
        {
            if (LblFiyat.Text == "12 TL")
            {
                radioButton1.Checked = true;
            }
            if (LblFiyat.Text == "17 TL")
            {
                radioButton2.Checked = true;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void CmbSeans_SelectedIndexChanged(object sender, EventArgs e)
        {
             Bos_Koltuklar();//sonradan
             DoluKoltukRenklendir();//sonradan
             SqlDoluKoltuk();//sonradan

        }


        private void MskTarih_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
           // MskTarih.Text = dateTimePicker1.Value.ToString();
        }

        private void TxtTarih_TextChanged(object sender, EventArgs e)
        {
            //TxtTarih.Text = dateTimePicker1.Value.ToString();
        }

        private void CmbTarih_SelectedIndexChanged(object sender, EventArgs e)
        {
            CmbSeans.Items.Clear();//sonradan eklenen
            SqlCommand komut1 = new SqlCommand("Select SeansSaati From Tbl_Seanslar where FilmAdı='"+ CmbFilmAd.SelectedItem + "'and SalonAdı='" + CmbSalon.SelectedItem + "'and Tarih='" + CmbTarih.SelectedItem + "'", bgl.baglanti());
            SqlDataReader dr = komut1.ExecuteReader();
            while (dr.Read())
            {
                CmbSeans.Items.Add(dr["SeansSaati"].ToString());
            }

           // DoluKoltukRenklendir();//sonradan
           // SqlDoluKoltuk();//sonradan
          
            bgl.baglanti().Close();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            FrmYoneticiGirisi fr = new FrmYoneticiGirisi();
            fr.Show();

        }

        private void Cmbkoltukiptal_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        //DENEMEDENEME
    }
}
