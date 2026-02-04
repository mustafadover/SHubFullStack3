namespace Konu12KalitimInheritance
{
    class Arac
    {
        public int Id { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        
        public string AracTuru;
        public void KornaCal()
        {
            Console.WriteLine("Kornaya Basıldı");
        }
    }
    class Otomobil : Arac // iki nokta üst üste araç dediğimizde araç sınıfındaki içerikler otomabil sınıfında kullanılabilir.
    {
        public string KasaTipi { get; set; }
        public string YakıtTuru { get; set; }
    }
    class Test : Otomobil
    {
        public int MyProperty { get; set; }
    }
    class Tren : Arac
    {
        public int VagonSayisi { get; set; }
    }
    class Otobus : Arac
    {
        public int KoltukSayisi { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Konu12 Kalitim Inheritance");
            Arac arac = new Arac();
            arac.AracTuru = "Otomobil";
            arac.KornaCal();

            Otomobil otomobil = new Otomobil();
            otomobil.Id = 1;
            otomobil.AracTuru = "Otomobil"; // bu değişken araç sınıfından geliyor
            otomobil.KornaCal() ; // bu metot arac sınıfından geliyor
            otomobil.Marka = "Toog";
            otomobil.Model = "T10x";

            Console.WriteLine();

            Console.WriteLine("otomobil.AracTuru: " + otomobil.AracTuru);

            Console.WriteLine();

            Kategori kategori = new()
            {
                Id = 1,
                Name = "Elektronik",
                UstMenudeGoster = true,
            };
            if (kategori.UstMenudeGoster == true)
            {
                Console.WriteLine("Kategori Adı: " + kategori.Name);
            }

            Console.WriteLine();

            Urun urun = new()
            {
                Id = 1,
                Name = "Klavye",
                Fiyat = 999,
                Kdv = 20
                               
            };

            Console.WriteLine("Ürün Bilgileri");
            Console.WriteLine("Ürün Adı: " + urun.Name);
            Console.WriteLine("Ürün Fiyatı: " + urun.Fiyat);
            Console.WriteLine("Ürün Kdv: %" + urun.Kdv);
            decimal kdvOrani = 0.20m;
            decimal kdvTutari = urun.Fiyat * kdvOrani;
            decimal toplamFiyat = urun.Fiyat + kdvTutari;
            Console.WriteLine("Kdv Tutari: " + kdvTutari + " TL");
            Console.WriteLine("Topalm Tutar: " + toplamFiyat + " TL");

            Console.WriteLine();

            Cizici[] birCizici = new Cizici[4];
            birCizici[0] = new DogruCiz();
            birCizici[1] = new DaireCiz();
            birCizici[2] = new KareCiz();
            birCizici[3] = new Cizici();

            foreach (var item in birCizici)
            {
                item.Ciz();
            }
        }
    }
    // Polmorfizm  - Çok Biçimlilik
    public class Cizici
    {
        public virtual void Ciz() // virtual keywordü ille bu metodu override-ezilebilir hale getiriyoruz
        {
            Console.WriteLine("Cizici");
        }
        
    }
    public class DogruCiz : Cizici
    {
        public override void Ciz()
        {
            Console.WriteLine("Düz Çizgi");
        }
    }
    public class DaireCiz : Cizici
    {
        public override void Ciz()
        {
            Console.WriteLine("Daire Çizgi");
        }
    }
    public class KareCiz : Cizici
    {
        public override void Ciz()
        {
            Console.WriteLine("Kare Çizgi");
        }
    }
}
