using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracKiralama
{
    public abstract class Arac
    {
        public string AracTuru { get { return GetType().Name; } }
        public string Plaka { get; private set; }
        public string Marka { get; private set; }
        public string Model { get; private set; }
        public string Renk { get; private set; }
        public double GunlukUcret { get; private set; }
        public bool MusaitMi { get; private set; }
        public string FotografYolu { get; private set; }

        public Arac(string plaka, string marka, string model, string renk, double gunlukUcret, bool musaitMi, string fotografYolu)
        {
            Plaka = plaka;
            Marka = marka;
            Model = model;
            Renk = renk;
            GunlukUcret = gunlukUcret;
            MusaitMi = musaitMi;
            FotografYolu = fotografYolu;
        }

        public abstract double FiyatHesapla(int gunSayisi);
        public abstract bool EhliyetUygunMu(string musteriEhliyeti);

        public void Kirala()
        {
            if (!MusaitMi)
            {
                throw new Exception("Arac Zaten Kirada");
            }
            MusaitMi = false;
        }

        public void TeslimAl()
        {
            MusaitMi = true;
        }

        public override string ToString()
        {
            return $"[{AracTuru}] {Plaka} - {Marka} {Model} ({Renk}) | {GunlukUcret}₺/gün";
        }
    }
    public class Otomobil : Arac
    {
        public Otomobil(string plaka, string marka, string model, string renk, double gunlukUcret, bool musaitMi, string fotografYolu)
            : base(plaka, marka, model, renk, gunlukUcret, musaitMi, fotografYolu) { }

        public override double FiyatHesapla(int gunSayisi)
        {
            if (gunSayisi > 4)
            {
                return (GunlukUcret * gunSayisi) * 0.80;
            }
            else
            {
                return GunlukUcret * gunSayisi;
            }
        }
        public override bool EhliyetUygunMu(string musteriEhliyeti)
        {
            return musteriEhliyeti == "B" || musteriEhliyeti == "A-B";
        }
    }
    public class Motosiklet : Arac
    {
        public Motosiklet(string plaka, string marka, string model, string renk, double ucret, bool musait, string foto)
            : base(plaka, marka, model, renk, ucret, musait, foto) { }

        public override double FiyatHesapla(int gunSayisi)
        {
            return GunlukUcret * gunSayisi;
        }

        public override bool EhliyetUygunMu(string musteriEhliyeti)
        {
            return musteriEhliyeti == "A" || musteriEhliyeti == "A-B";
        }

    }
}
