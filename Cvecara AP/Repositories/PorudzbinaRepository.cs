
using Cvecara_AP.Data;
using Cvecara_AP.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Cvecara_AP.Repositories
{
    public class PorudzbinaRepository
    {
        // Pretraga porudžbina
        public List<Porudzbina> Pretrazi(
            string tekst, DateTime? od, DateTime? @do)
        {
            List<Porudzbina> lista = new List<Porudzbina>();

            string sql =
                "SELECT p.porudzbine_id AS porudzbina_id, " +
                "COALESCE(NULLIF(TRIM(CONCAT(IFNULL(k.ime, ''), ' ', " +
                "IFNULL(k.prezime, ''))), ''), 'Anoniman kupac') AS kupac, " +
                "p.datum, p.datum_isporuke, p.ukupna_cena, p.status " +
                "FROM porudzbine p " +
                "LEFT JOIN korisnici k ON k.korisnici_id = p.kupac_id " +
                "WHERE 1 = 1 ";

            if (!string.IsNullOrWhiteSpace(tekst))
            {
                sql += "AND (k.ime LIKE @tekst OR k.prezime LIKE @tekst " +
                       "OR CAST(p.porudzbine_id AS CHAR) = @broj) ";
            }

            if (od.HasValue)
                sql += "AND p.datum >= @od ";

            if (@do.HasValue)
                sql += "AND p.datum <= @do ";

            sql += "ORDER BY p.porudzbine_id DESC";

            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(tekst))
                {
                    cmd.Parameters.AddWithValue(
                        "@tekst", "%" + tekst.Trim() + "%");

                    cmd.Parameters.AddWithValue(
                        "@broj", tekst.Trim());
                }

                if (od.HasValue)
                    cmd.Parameters.AddWithValue("@od", od.Value.Date);

                if (@do.HasValue)
                    cmd.Parameters.AddWithValue("@do", @do.Value.Date);

                conn.Open();

                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        lista.Add(NapraviPorudzbinu(r));
                }
            }

            return lista;
        }

        // Porudžbine jednog kupca
        public List<Porudzbina> VratiZaKupca(int kupacId)
        {
            List<Porudzbina> lista = new List<Porudzbina>();

            string sql =
                "SELECT p.porudzbine_id AS porudzbina_id, " +
                "CONCAT(k.ime, ' ', IFNULL(k.prezime, '')) AS kupac, " +
                "p.datum, p.datum_isporuke, p.ukupna_cena, p.status " +
                "FROM porudzbine p " +
                "JOIN korisnici k ON k.korisnici_id = p.kupac_id " +
                "WHERE p.kupac_id = @kupac " +
                "ORDER BY p.porudzbine_id DESC";

            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@kupac", kupacId);
                conn.Open();

                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        lista.Add(NapraviPorudzbinu(r));
                }
            }

            return lista;
        }

        // Stavke izabrane porudžbine
        public List<StavkaPorudzbine> VratiStavke(int porudzbinaId)
        {
            List<StavkaPorudzbine> lista =
                new List<StavkaPorudzbine>();

            string sql =
                "SELECT c.naziv, c.boja, s.kolicina, " +
                "s.cena_po_jedinici, " +
                "s.kolicina * s.cena_po_jedinici AS iznos " +
                "FROM stavke_porudzbine s " +
                "JOIN cvece c ON c.cvece_id = s.cvece_id " +
                "WHERE s.porudzbina_id = @id " +
                "ORDER BY s.stavke_porudzbine_id";

            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", porudzbinaId);
                conn.Open();

                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        StavkaPorudzbine s = new StavkaPorudzbine();

                        s.Naziv = r["naziv"].ToString();
                        s.Boja = r["boja"].ToString();
                        s.Kolicina = Convert.ToInt32(r["kolicina"]);
                        s.CenaPoJedinici =
                            Convert.ToDecimal(r["cena_po_jedinici"]);
                        s.Iznos = Convert.ToDecimal(r["iznos"]);

                        lista.Add(s);
                    }
                }
            }

            return lista;
        }

        // Kreiranje porudžbine sa datumom isporuke.
        // kupacId može biti null ako je kupac anoniman.
        public int Kupi(
            int? kupacId,
            List<StavkaKorpe> korpa,
            DateTime datumIsporuke)
        {
            if (korpa == null || korpa.Count == 0)
                throw new Exception("Korpa je prazna.");

            if (datumIsporuke.Date < DateTime.Today)
                throw new Exception(
                    "Datum isporuke ne može biti u prošlosti.");

            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            {
                conn.Open();

                using (MySqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        decimal ukupno = 0;

                        foreach (StavkaKorpe s in korpa)
                            ukupno += s.Iznos;

                        long porudzbinaId;

                        using (MySqlCommand cmd = new MySqlCommand(
                            "INSERT INTO porudzbine " +
                            "(kupac_id, datum, datum_isporuke, ukupna_cena, status) " +
                            "VALUES (@kupac, @datum, @datumIsporuke, @ukupno, 'AKTIVNA')",
                            conn, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@kupac",
                                kupacId.HasValue
                                    ? (object)kupacId.Value
                                    : DBNull.Value);

                            cmd.Parameters.AddWithValue(
                                "@datum", DateTime.Now.Date);

                            cmd.Parameters.AddWithValue(
                                "@datumIsporuke", datumIsporuke.Date);

                            cmd.Parameters.AddWithValue(
                                "@ukupno", ukupno);

                            cmd.ExecuteNonQuery();
                            porudzbinaId = cmd.LastInsertedId;
                        }

                        foreach (StavkaKorpe s in korpa)
                        {
                            int izmenjeno;

                            using (MySqlCommand cmd = new MySqlCommand(
                                "UPDATE cvece SET kolicina = kolicina - @kol " +
                                "WHERE cvece_id = @id AND kolicina >= @kol",
                                conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@kol", s.Kolicina);
                                cmd.Parameters.AddWithValue("@id", s.CveceId);

                                izmenjeno = cmd.ExecuteNonQuery();
                            }

                            if (izmenjeno == 0)
                                throw new Exception(
                                    "Nema dovoljno na stanju za: " + s.Naziv);

                            using (MySqlCommand cmd = new MySqlCommand(
                                "INSERT INTO stavke_porudzbine " +
                                "(porudzbina_id, cvece_id, kolicina, cena_po_jedinici) " +
                                "VALUES (@por, @cvece, @kol, @cena)",
                                conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@por", porudzbinaId);
                                cmd.Parameters.AddWithValue("@cvece", s.CveceId);
                                cmd.Parameters.AddWithValue("@kol", s.Kolicina);
                                cmd.Parameters.AddWithValue("@cena", s.Cena);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return (int)porudzbinaId;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        // Storniranje porudžbine i vraćanje cveća na stanje.
        public void Storniraj(int porudzbinaId)
        {
            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            {
                conn.Open();

                using (MySqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string status = null;

                        // Zaključavanje porudžbine tokom storniranja
                        using (MySqlCommand cmd = new MySqlCommand(
                            "SELECT status FROM porudzbine " +
                            "WHERE porudzbine_id = @id FOR UPDATE",
                            conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@id", porudzbinaId);

                            object rezultat = cmd.ExecuteScalar();

                            if (rezultat == null || rezultat == DBNull.Value)
                                throw new Exception("Porudžbina nije pronađena.");

                            status = rezultat.ToString();
                        }

                        if (status == "STORNIRANA")
                            throw new Exception(
                                "Ova porudžbina je već stornirana.");

                        if (status != "AKTIVNA")
                            throw new Exception(
                                "Porudžbina nema status AKTIVNA.");

                        List<Tuple<int, int>> stavke =
                            new List<Tuple<int, int>>();

                        using (MySqlCommand cmd = new MySqlCommand(
                            "SELECT cvece_id, kolicina " +
                            "FROM stavke_porudzbine " +
                            "WHERE porudzbina_id = @id",
                            conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@id", porudzbinaId);

                            using (MySqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    stavke.Add(Tuple.Create(
                                        Convert.ToInt32(r["cvece_id"]),
                                        Convert.ToInt32(r["kolicina"])));
                                }
                            }
                        }

                        if (stavke.Count == 0)
                            throw new Exception(
                                "Porudžbina nema stavke za vraćanje na stanje.");

                        // Vraćanje poručenog cveća na stanje
                        foreach (Tuple<int, int> stavka in stavke)
                        {
                            using (MySqlCommand cmd = new MySqlCommand(
                                "UPDATE cvece SET kolicina = kolicina + @kol " +
                                "WHERE cvece_id = @id",
                                conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@kol", stavka.Item2);
                                cmd.Parameters.AddWithValue("@id", stavka.Item1);

                                if (cmd.ExecuteNonQuery() == 0)
                                    throw new Exception(
                                        "Cveće iz porudžbine nije pronađeno.");
                            }
                        }

                        // Promena statusa porudžbine
                        using (MySqlCommand cmd = new MySqlCommand(
                            "UPDATE porudzbine SET status = 'STORNIRANA' " +
                            "WHERE porudzbine_id = @id AND status = 'AKTIVNA'",
                            conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@id", porudzbinaId);

                            if (cmd.ExecuteNonQuery() != 1)
                                throw new Exception(
                                    "Status porudžbine nije mogao biti promenjen.");
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        // Označavanje porudžbine kao isporučene
        public void OznaciKaoIsporucenu(int porudzbinaId)
        {
            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            {
                conn.Open();

                string sql =
                    "UPDATE porudzbine " +
                    "SET status = 'ISPORUCENA' " +
                    "WHERE porudzbine_id = @id AND status = 'AKTIVNA'";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", porudzbinaId);

                    int izmenjeno = cmd.ExecuteNonQuery();

                    if (izmenjeno == 0)
                    {
                        throw new Exception(
                            "Porudžbina nije pronađena ili više nije aktivna.");
                    }
                }
            }
        }

        // Pretvaranje podataka iz baze u model Porudzbina
        private Porudzbina NapraviPorudzbinu(MySqlDataReader r)
        {
            Porudzbina p = new Porudzbina();

            p.PorudzbinaId =
                Convert.ToInt32(r["porudzbina_id"]);

            p.Kupac = r["kupac"].ToString();
            p.Datum = Convert.ToDateTime(r["datum"]);

            p.DatumIsporuke = r["datum_isporuke"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(r["datum_isporuke"]);

            p.UkupnaCena = Convert.ToDecimal(r["ukupna_cena"]);
            p.Status = r["status"].ToString();

            return p;
        }
    }
}
