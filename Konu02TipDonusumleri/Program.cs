namespace Konu02TipDonusumleri
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Konu 02 Tip Donusumleri!");
            // Implicit casting - Otomatik Dönüşüm
            // Explicit casting - Manuel Dönüşüm
            Console.WriteLine("Implicit Casting - Otomatik Dönüşüm");
            Console.WriteLine("Implicit Casting de daha küçük boyutlu bir türü daha büyük bir boyut türüne geçiş dönüşüm otomatik olarak yapılır");
            int sayi = 18;
            double kesirliSayi = sayi; // int değerindeki double taşıyabilir.
            Console.WriteLine("sayi degeri");
            Console.WriteLine(sayi);
            Console.WriteLine("kesirlisayi degeri");
            Console.WriteLine(kesirliSayi);

            Console.WriteLine();
            Console.WriteLine("Explicit casting - Manuel Dönüşüm");
            double kesirliSayi2 = 18;
            int tamsayi = (int)kesirliSayi2;
            Console.WriteLine("kesirliSayi2");
            Console.WriteLine(kesirliSayi2);
            Console.WriteLine("tamsayi");
            Console.WriteLine(tamsayi);
            Console.WriteLine();

            Console.WriteLine("Diğer tür dönüştürme yöntemleri");
            int tamSayi2 = 10;
            double kesirliSayi3 = 5.25;
            bool islemSonuc = true;

            Console.WriteLine("Lütfewn Bir Sayı Giriniz");
            var girilenDeger = Console.ReadLine();
            Console.WriteLine("girilen değerin veri tipi");
            Console.WriteLine(girilenDeger.GetType());

            var parsayi = int.Parse(girilenDeger); // int.parse metodu kendisine verilen string değeri tırnaklarını kaldırarak int tipine değiştirir 

            Console.WriteLine(parsayi + tamsayi);
            Console.WriteLine(double.Parse(girilenDeger)+kesirliSayi3);
            Console.WriteLine(decimal.Parse(girilenDeger)+tamSayi2);
            Console.WriteLine();

            Console.WriteLine("Convert Sınıfı metotlarıyla tip dönüştürme");
            Console.WriteLine(tamSayi2.GetType()); // tamSayi2 nin veri tipini yazdır 
            Console.WriteLine(Convert.ToString(tamSayi2).GetType());//tamSayi2 yi string e çevir ve tipini doğrulamak için ekrana yazdır
            Console.WriteLine(Convert.ToDouble(tamSayi2).GetType());
            Console.WriteLine(Convert.ToInt32(kesirliSayi3).GetType());
            Console.WriteLine(Convert.ToString(islemSonuc).GetType());

            Console.WriteLine();

            object nesne = "123456";
            Console.WriteLine("nesnenin veri tipi : "+ nesne.GetType());
            nesne = Convert.ToDecimal(nesne);   // nesne decimale çevirildi
            Console.WriteLine("nesnenin veri tipi : " + nesne.GetType());
            Console.WriteLine("nesnenin değeri : " + nesne);








        }
    }
}
