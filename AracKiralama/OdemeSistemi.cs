using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AracKiralama
{
    public interface IOdemeSistemi
    {
        void Ode(double tutar);
    }

    public class KrediKarti : IOdemeSistemi
    {
        public void Ode(double tutar)
        {
            MessageBox.Show($"{tutar} TL Kredi Kartından çekildi.", "Ödeme Başarılı");
        }
    }

    public class NakitOdeme : IOdemeSistemi
    {
        public void Ode(double tutar)
        {
            MessageBox.Show($"{tutar} TL Nakit tahsil edildi.", "Ödeme Başarılı");
        }
    }
}
