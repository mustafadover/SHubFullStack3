namespace Konu09StructYapilar
{
    public struct Yapi
    {
        // public struct ad = "ali"; // struct kullanımında classdan farklı olarak öğelere başlangıç değeri atanmaz
        public int sayi;
        public string metin;

        public int MyProperty { get; set; }
        public void Metot ()
        {
            Console.WriteLine("yapı içindeki metot çalıştı");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Konu09 Struct Yapilar");
            Yapi yapi = new Yapi();
            yapi.metin = "yapi metni";
            yapi.sayi = 1;
            yapi.Metot ();
            Console.WriteLine(yapi.metin);
        }
    }
}
