using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracKiralama
{
    public class Musteri
    {
        public string Ad { get; private set; }
        public string Soyad { get; private set; }
        public string TC { get; private set; }
        public string Telefon { get; private set; }
        public string Email { get; private set; }
        public string Password;
        public string EhliyetSinifi { get; private set; }
        public Musteri(string ad, string soyad, string tc, string telefon, string email, string sifre, string ehliyet)
        {
            Ad = ad;
            Soyad = soyad;
            TC = tc;
            Telefon = telefon;
            Email = email;
            Password = sifre;
            EhliyetSinifi = ehliyet;
        }

        public bool SifreDogruMu(string girilenSifre)
        {
            return Password == girilenSifre;
        }

        public override string ToString()
        {
            return $"{TC} | {Ad} {Soyad} ({EhliyetSinifi} Sınıfı)";
        }
    }


}
