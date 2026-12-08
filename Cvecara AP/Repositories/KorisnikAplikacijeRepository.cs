using Cvecara_AP.Data;
using Cvecara_AP.Models;
using MySql.Data.MySqlClient;
using System;

namespace Cvecara_AP.Repositories
{
    public class KorisnikAplikacijeRepository
    {
        // Vraća korisnika ako su podaci tačni, a ako nisu vraća null
        public KorisnikAplikacije Prijavi(string korisnickoIme, string lozinka)
        {
            string sql = "SELECT korisnik_id, korisnicko_ime, lozinka, uloga, kupac_id " +
                         "FROM korisnici_aplikacije " +
                         "WHERE korisnicko_ime = @ime AND lozinka = @lozinka";

            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ime", korisnickoIme);
                cmd.Parameters.AddWithValue("@lozinka", lozinka);

                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int? kupacId = null;
                        if (reader["kupac_id"] != DBNull.Value)
                            kupacId = Convert.ToInt32(reader["kupac_id"]);

                        return new KorisnikAplikacije(
                            Convert.ToInt32(reader["korisnik_id"]),
                            reader["korisnicko_ime"].ToString(),
                            reader["lozinka"].ToString(),
                            reader["uloga"].ToString(),
                            kupacId);
                    }
                }
            }
            return null;
        }

        // Da li korisničko ime već postoji
        public bool KorisnickoImePostoji(string korisnickoIme)
        {
            string sql = "SELECT COUNT(*) FROM korisnici_aplikacije WHERE korisnicko_ime = @ime";
            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ime", korisnickoIme);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Registruje novog kupca: red u korisnici + red u korisnici_aplikacije (transakcija)
        public void Registruj(Korisnik kupac, string korisnickoIme, string lozinka)
        {
            using (MySqlConnection conn = Konekcija.NapraviKonekciju())
            {
                conn.Open();
                using (MySqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        long noviId;
                        using (MySqlCommand cmd = new MySqlCommand(
                            "INSERT INTO korisnici (ime, prezime, email, telefon, adresa, tip) " +
                            "VALUES (@ime, @prezime, @email, @telefon, @adresa, 'KUPAC')", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ime", kupac.Ime);
                            cmd.Parameters.AddWithValue("@prezime", kupac.Prezime);
                            cmd.Parameters.AddWithValue("@email", kupac.Email);
                            cmd.Parameters.AddWithValue("@telefon", kupac.Telefon);
                            cmd.Parameters.AddWithValue("@adresa", kupac.Adresa);
                            cmd.ExecuteNonQuery();
                            noviId = cmd.LastInsertedId;
                        }

                        using (MySqlCommand cmd = new MySqlCommand(
                            "INSERT INTO korisnici_aplikacije (korisnicko_ime, lozinka, uloga, kupac_id) " +
                            "VALUES (@ime, @lozinka, 'KUPAC', @kupac)", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ime", korisnickoIme);
                            cmd.Parameters.AddWithValue("@lozinka", lozinka);
                            cmd.Parameters.AddWithValue("@kupac", noviId);
                            cmd.ExecuteNonQuery();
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
    }
}