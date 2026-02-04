using System.Text.Json;

namespace Konu13KapsullemeEncapsulation
{
    internal class Bolum
    {
        private string BolumAdi; // dışarıdan erişime kapalı değişkenimiz.
        public string GetBolumAdi() // dışarıya string veri gönderen metot
        {
            return BolumAdi;    // GetBolumAdi çağırılınca BolumAdi değişken değerini yolla
        }
        public void SetBolumAdi(string istenenEgitim)
        {
            if (istenenEgitim == "Yazılım Eğitimi")
            {
                BolumAdi = istenenEgitim; // Mutator (setter) seçilen eğitime izin verildi.
            }
            else
            {
                Console.WriteLine("Kurumumuzda bu eğitim verilmemektedir!");
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Konu13 Kapsulleme Encapsulation");
            Console.WriteLine("Metot ile Kapsulleme"); 
            Bolum bolum = new Bolum(); // Bolum calassından bolum adında bir nesne üret
            Console.WriteLine("Hangi alanda eğitim almak istersiniz?"); // ekrandan girilecek değeri oku
            var bolumAdi = Console.ReadLine(); // ekrandan girilecek değeri oku
            bolum.SetBolumAdi(bolumAdi); // girilen değeri bolum nesnesindeki set metodunda gönder
            Console.WriteLine("Bölüm: " + bolum.GetBolumAdi()); // bolum nesnesindeki metota private değişkennin değerini oku

            Console.WriteLine();

            // property ile kapsülleme
            Console.WriteLine("property ile kapsülleme");
            Fakulte fakulteNesnesi = new Fakulte(); // burada nesneyi oluşturuyoruz
            fakulteNesnesi.Bolum = bolumAdi; // veri atama: set bloğunu çalıştırır
            Console.WriteLine("Fakulte Bölüm: " + fakulteNesnesi.Bolum); // veri okuma : get bloğunu çalıştırır

        }
    }
    public class Fakulte
    {
        private string bolum;
        public string Bolum
        {
            get { return bolum; }
            set
            {
                if (value == "Yazılım Eğitimi") // eğer gönderilen değer Yazılım eğitimi ise
                {
                    bolum = value; // prperty e değer atamasına izin ver
                }
                else
                {
                    Console.WriteLine("Kurumumuzda bu eğitim verilmemektedir!");
                }
            }
        }
    }
}
