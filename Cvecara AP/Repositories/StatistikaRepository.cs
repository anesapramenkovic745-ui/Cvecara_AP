
using Cvecara_AP.Data;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace Cvecara_AP.Repositories
{
    public class StatistikaRepository
    {
        // =========================================
        // OSNOVNA STATISTIKA
        // =========================================

        public int BrojKupaca()
        {
            return Prebroj(
                "SELECT COUNT(*) FROM korisnici WHERE tip = 'KUPAC'");
        }

        public int BrojCveca()
        {
            return Prebroj(
                "SELECT COUNT(*) FROM cvece");
        }

        public int BrojPorudzbina()
        {
            return Prebroj(
                "SELECT COUNT(*) FROM porudzbine");
        }

        public int BrojIsporukaNaDatum(DateTime datum)
        {
            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(
                @"SELECT COUNT(*) FROM porudzbine
                  WHERE DATE(datum_isporuke) = @datum
                  AND status = 'AKTIVNA'", conn))
            {
                cmd.Parameters.AddWithValue("@datum", datum.Date);
                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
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

        // =========================================
        // POSLEDNJE PORUDŽBINE
        // =========================================

        public DataTable PoslednjePorudzbine()
        {
            DataTable tabela = new DataTable();

            string sql = @"
                SELECT
                    p.porudzbine_id AS 'Broj',
                    COALESCE(
                        NULLIF(TRIM(CONCAT(
                            IFNULL(k.ime, ''),
                            ' ',
                            IFNULL(k.prezime, '')
                        )), ''),
                        'Anoniman kupac'
                    ) AS 'Kupac',
                    DATE_FORMAT(p.datum, '%d.%m.%Y') AS 'Datum',
                    p.ukupna_cena AS 'Iznos',
                    p.status AS 'Status'
                FROM porudzbine p
                LEFT JOIN korisnici k
                    ON p.kupac_id = k.korisnici_id
                ORDER BY p.datum DESC, p.porudzbine_id DESC
                LIMIT 5";

            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
            {
                adapter.Fill(tabela);
            }

            return tabela;
        }

        // =========================================
        // GRAFIKONI
        // =========================================

        public DataTable PrometPoMesecima()
        {
            DataTable tabela = new DataTable();

            string sql = @"
                SELECT
                    DATE_FORMAT(datum, '%m.%Y') AS Mesec,
                    SUM(ukupna_cena) AS Promet
                FROM porudzbine
                WHERE datum >= DATE_SUB(CURDATE(), INTERVAL 5 MONTH)
                  AND status <> 'STORNIRANA'
                GROUP BY YEAR(datum), MONTH(datum)
                ORDER BY YEAR(datum), MONTH(datum)";

            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
            {
                adapter.Fill(tabela);
            }

            return tabela;
        }

        public DataTable PorudzbinePoMesecima()
        {
            DataTable tabela = new DataTable();

            string sql = @"
                SELECT
                    DATE_FORMAT(datum, '%m.%Y') AS Mesec,
                    COUNT(*) AS Broj
                FROM porudzbine
                WHERE datum >= DATE_SUB(CURDATE(), INTERVAL 5 MONTH)
                  AND status <> 'STORNIRANA'
                GROUP BY YEAR(datum), MONTH(datum)
                ORDER BY YEAR(datum), MONTH(datum)";

            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
            {
                adapter.Fill(tabela);
            }

            return tabela;
        }

        // =========================================
        // KALENDAR ISPORUKA
        // =========================================

        public List<DateTime> VratiDatumeIsporuke(
            DateTime od, DateTime doDatuma)
        {
            List<DateTime> datumi = new List<DateTime>();

            string sql = @"
                SELECT DISTINCT DATE(datum_isporuke) AS Datum
                FROM porudzbine
                WHERE datum_isporuke IS NOT NULL
                  AND DATE(datum_isporuke) BETWEEN @od AND @do
                  AND status = 'AKTIVNA'";

            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@od", od.Date);
                cmd.Parameters.AddWithValue("@do", doDatuma.Date);

                conn.Open();

                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        datumi.Add(Convert.ToDateTime(r["Datum"]));
                    }
                }
            }

            return datumi;
        }

        // =========================================
        // MALE ZALIHE
        // =========================================

        public DataTable CveceSaMalomZalihom()
        {
            DataTable tabela = new DataTable();

            string sql = @"
                SELECT
                    naziv AS 'Cveće',
                    kolicina AS 'Na stanju'
                FROM cvece
                WHERE kolicina <= 5
                ORDER BY kolicina ASC, naziv ASC";

            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
            {
                adapter.Fill(tabela);
            }

            return tabela;
        }

        // =========================================
        // IZVEŠTAJ - STATISTIKA ZA PERIOD
        // =========================================

        public int BrojPorudzbinaPeriod(
            DateTime od, DateTime doDatuma)
        {
            return PrebrojZaPeriod(
                @"SELECT COUNT(*)
                  FROM porudzbine
                  WHERE DATE(datum) BETWEEN @od AND @do",
                od, doDatuma);
        }

        public int BrojIsporucenihPeriod(
            DateTime od, DateTime doDatuma)
        {
            return PrebrojZaPeriod(
                @"SELECT COUNT(*)
                  FROM porudzbine
                  WHERE DATE(datum) BETWEEN @od AND @do
                  AND status = 'ISPORUCENA'",
                od, doDatuma);
        }

        public int BrojStorniranihPeriod(
            DateTime od, DateTime doDatuma)
        {
            return PrebrojZaPeriod(
                @"SELECT COUNT(*)
                  FROM porudzbine
                  WHERE DATE(datum) BETWEEN @od AND @do
                  AND status = 'STORNIRANA'",
                od, doDatuma);
        }

        public decimal UkupanPrometPeriod(
            DateTime od, DateTime doDatuma)
        {
            string sql = @"
                SELECT IFNULL(SUM(ukupna_cena), 0)
                FROM porudzbine
                WHERE DATE(datum) BETWEEN @od AND @do
                AND status <> 'STORNIRANA'";

            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@od", od.Date);
                cmd.Parameters.AddWithValue("@do", doDatuma.Date);

                conn.Open();

                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private int PrebrojZaPeriod(
            string sql, DateTime od, DateTime doDatuma)
        {
            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@od", od.Date);
                cmd.Parameters.AddWithValue("@do", doDatuma.Date);

                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // =========================================
        // IZVEŠTAJ - TABELA PORUDŽBINA ZA PERIOD
        // =========================================

        public DataTable PorudzbineZaIzvestaj(
            DateTime od, DateTime doDatuma)
        {
            DataTable tabela = new DataTable();

            string sql = @"
                SELECT
                    p.porudzbine_id AS 'Broj porudžbine',

                    COALESCE(
                        NULLIF(TRIM(CONCAT(
                            IFNULL(k.ime, ''),
                            ' ',
                            IFNULL(k.prezime, '')
                        )), ''),
                        'Anoniman kupac'
                    ) AS 'Kupac',

                    DATE_FORMAT(
                        p.datum, '%d.%m.%Y'
                    ) AS 'Datum porudžbine',

                    DATE_FORMAT(
                        p.datum_isporuke, '%d.%m.%Y'
                    ) AS 'Datum isporuke',

                    p.ukupna_cena AS 'Iznos',

                    p.status AS 'Status'

                FROM porudzbine p

                LEFT JOIN korisnici k
                    ON p.kupac_id = k.korisnici_id

                WHERE DATE(p.datum) BETWEEN @od AND @do

                ORDER BY p.datum DESC, p.porudzbine_id DESC";

            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@od", od.Date);
                cmd.Parameters.AddWithValue("@do", doDatuma.Date);

                using (MySqlDataAdapter adapter =
                    new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(tabela);
                }
            }

            return tabela;
        }
    }
}
