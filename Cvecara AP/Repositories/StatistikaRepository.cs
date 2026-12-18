using Cvecara_AP.Data;
using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace Cvecara_AP.Repositories
{
    public class StatistikaRepository
    {
        // Broj registrovanih kupaca
        public int BrojKupaca()
        {
            return Prebroj(
                "SELECT COUNT(*) FROM korisnici WHERE tip = 'KUPAC'");
        }

        // Broj različitih vrsta cveća
        public int BrojCveca()
        {
            return Prebroj(
                "SELECT COUNT(*) FROM cvece");
        }

        // Ukupan broj porudžbina
        public int BrojPorudzbina()
        {
            return Prebroj(
                "SELECT COUNT(*) FROM porudzbine");
        }

        // Zajednička metoda za brojanje
        private int Prebroj(string sql)
        {
            using (MySqlConnection conn =
                Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd =
                new MySqlCommand(sql, conn))
            {
                conn.Open();

                return Convert.ToInt32(
                    cmd.ExecuteScalar());
            }
        }

        // Učitavanje poslednjih pet porudžbina
        public DataTable PoslednjePorudzbine()
        {
            DataTable tabela = new DataTable();

            string sql = @"
                SELECT
                    p.porudzbine_id AS 'Broj porudžbine',
                    CONCAT(k.ime, ' ', k.prezime) AS 'Kupac',
                    p.datum AS 'Datum',
                    p.ukupna_cena AS 'Ukupna cena'
                FROM porudzbine p
                LEFT JOIN korisnici k
                    ON p.kupac_id = k.korisnici_id
                ORDER BY
                    p.datum DESC,
                    p.porudzbine_id DESC
                LIMIT 5";

            using (MySqlConnection conn =
                Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd =
                new MySqlCommand(sql, conn))
            using (MySqlDataAdapter adapter =
                new MySqlDataAdapter(cmd))
            {
                adapter.Fill(tabela);
            }

            return tabela;
        }
    }
}