using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Proje_Sinema
{
    class sqlbaglantisi
    {
        public SqlConnection baglanti()
        {
            SqlConnection baglan = new SqlConnection("Data Source=LAPTOP-P1VJ9A0U\\;Initial Catalog=SinemaProje;Integrated Security=True ");
            baglan.Open();
            return baglan;
        }
    }
}
