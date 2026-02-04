namespace Konu14InterfacesArayuzler
{
    public interface OrnekArayuz // class yerine interface kelimesini kullanarak tanımlıyoruz
    {
        public int Id { get; set; }
    }
    interface IDemo
    {
        void Goster(); // metot imzası
    }
    interface icerebilecekleri : IDemo // interface ler başka interfacelerden miras alabilir.
    {
        // bu interface i kullanacak olan classlar aşağıdaki varlıkları kullanmak zorundadır
        public int sayi { get; set; }
        public static int sayi2 { get; set; }
        // interface lerde metotlar değil sadece imzalar yer alır
        void Topla(); // geri döndürmeyen metot imzası
        int ToplamaYAp(); // geri int değer döndürmesi gereken metot imzası
    }
    class AraYuzKullanimi : icerebilecekleri // bu şekilde miras aldığımızda interface ler içerisindeki varlıklar classta kullanılmak zorundadır. 
    {
        public int sayi { get; set; }
        public int Id { get; set; } // class içerisinde interface de olmayan ama class ta olması gereken property veya metotlar bulunabilir.
        public void Goster() // interface de imzası bulunan metot class içinde kullanılmak zorundadır.
        {
            Console.WriteLine("void Goster metodu");
        }

        public void Topla()
        {
            Console.WriteLine("void Topla metodu");
        }

        public int ToplamaYAp()
        {
            return sayi + 1;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Konu14 Interfaces Arayuzler");
            AraYuzKullanimi arayuz = new AraYuzKullanimi();
            arayuz.sayi = 1;
            arayuz.Topla();
            arayuz.Goster();
            Console.WriteLine("Toplama Sonucu: " + arayuz.ToplamaYAp());

            Console.WriteLine();

            Kategori kategori = new Kategori()
            {
                Id = 1, Name = "Elektronik", IsActive = true
            };

            Console.WriteLine("Kategori");
            Console.WriteLine(kategori.Name);

            Console.WriteLine();

            Urun urun = new Urun()
            {
                Id = 1,
                Name = "Ayfon Çift Sim Telefonu",
                IsActive = true,
                Price = 18000
            };
            Console.WriteLine("Ürün Bilgileri");
            Console.WriteLine(urun.Name);
            Console.WriteLine(urun.Price + " TL");
        }
    }
}
