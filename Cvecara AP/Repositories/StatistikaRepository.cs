using Cvecara_AP.Data;
using MySql.Data.MySqlClient;
using System;

namespace Cvecara_AP.Repositories
{
    public class StatistikaRepository
    {
        public int BrojKupaca()
        {
            return Prebroj("SELECT COUNT(*) FROM korisnici WHERE tip = 'KUPAC'");
        }

        public int BrojCveca()
        {
            return Prebroj("SELECT COUNT(*) FROM cvece");
        }

        public int BrojPorudzbina()
        {
            return Prebroj("SELECT COUNT(*) FROM porudzbine");
        }

        private int Prebroj(string sql)
        {
            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}