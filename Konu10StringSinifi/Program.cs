namespace Konu10StringSinifi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Konu10 String Sinifi");
            string degisken;
            char karakter = 'a';
            string metinlericin = "yanyana karekterlerden oluşan metin";
            //Ornek1();
            //StringMetotları();
            SplitMetodu();
        }
        static void Ornek1()
        {
            string birMetin = "Ankara başkanettir";
            String birsayi = "123456789";
            System.String birTarih = "21.06.2026";
            string kod = "//5456dfgd\n"; //buradaki \n kodu enter görevi görür ve kendinden sonra gelecek olan metni bir alt satıra kaydırır
            Console.WriteLine(birMetin.GetType());
            Console.WriteLine(birsayi.GetType());
            Console.WriteLine(birTarih.GetType());
            Console.WriteLine(kod);

            string s = "Barış Manço";
            Console.WriteLine(s);

            Console.WriteLine("For Döngüsü");
            for (int i = 0; i < s.Length; i++) // s değişkeninin uzunluğu kadar dön
            {
                Console.WriteLine(s[i]); // s değişkeninin i. indexindeki değeri yazdır
            }
            Console.WriteLine();
            Console.WriteLine("Foreach Döngüsü");
            foreach (var item in s)
            {
                Console.WriteLine(item);
            }
        }
        static void StringMetotları()
        {
            string metin = "Stringin Birçok Metodu Vardır";
            Console.WriteLine(metin);
            Console.WriteLine("metin in karekter sayısı metin.Length " + metin.Length);
            Console.WriteLine();

            var klon = metin.Clone(); // clone metedu metin değişkenin klonlayıp klon değişkenine atar
            Console.WriteLine("metin klonu: " + klon);

            Console.WriteLine();

            metin = "My Name is Ali";
            Console.WriteLine(metin + " EndsWith i: " + metin.EndsWith("i"));
            Console.WriteLine(metin + " EndsWith r: " + metin.EndsWith("r"));

            Console.WriteLine();

            Console.WriteLine(metin + " StartsWith S: " + metin.StartsWith("S"));
            Console.WriteLine(metin + " StartsWith m: " + metin.StartsWith("m"));
            Console.WriteLine(metin + " StartsWith M: " + metin.StartsWith("M"));

            Console.WriteLine();

            Console.WriteLine(metin + " IndexOf name: " + metin.IndexOf("name"));
            Console.WriteLine(metin + " IndexOf name: " + metin.IndexOf("Name"));
            Console.WriteLine(metin + " LastIndexOf i: " + metin.LastIndexOf("i"));

            Console.WriteLine();

            Console.WriteLine(metin + " Insert Merhaba: " + metin.Insert(0,"Merhaba : "));
            Console.WriteLine(metin);

            Console.WriteLine();

            Console.WriteLine("Substring 2: " + metin.Substring(2));
            Console.WriteLine("Substring 2, 5: " + metin.Substring(2, 5)); // 2.indexten başlıyarak 5 karekter

            Console.WriteLine();

            Console.WriteLine("metin.ToLower: " + metin.ToLower()); // metni küçük harfe çevirir
            Console.WriteLine("metin.ToUpper: " + metin.ToUpper()); // metni büyük harfe çevirir
            Console.WriteLine("metin.ToLower: " + metin.ToLower().Replace(" ","-")); // metni küçük harfe çevirir ve içindeli boşlukları - ile değiştirir
            Console.WriteLine("metin.Remove 2: " + metin.Remove(2)); 
            Console.WriteLine("metin.Remove 2, 5: " + metin.Remove(2, 5)); 
        }
        static void SplitMetodu()
        {
            string sehirler = "İstanbul,Ankara,İzmir,Sivas,Çankırı";
            Console.WriteLine(sehirler);
            string[] sehirlerArray = sehirler.Split(','); //split verilen karektere göre metni parçalar
            Console.WriteLine();

            Console.WriteLine("4. şehir: " + sehirlerArray[3]);
            Console.WriteLine();

            foreach (var item in sehirlerArray)
            {
                Console.WriteLine("Şehir: " + item);
            }
        }
    }
}
