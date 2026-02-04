// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!"); // cd porjeeadi enter ile > dotnet run
Console.WriteLine();
Console.WriteLine("Merhaba, Dünya");
Console.Write("Console");
Console.Write("Write");
Console.WriteLine("Merhaba");
Console.WriteLine("Dünya");

//Console.Read(); //Enter tuşuna basılmasını bekler 1 karakter için
//Console.ReadLine();// Enter tuşuna basılmasını bekler tüm satır için

//değişkenler
//Tam Sayı veri tipleri
byte plaka_kodu; //0-255 arası değer alır, 1 byte yer kaplar
plaka_kodu = 50 ; //değişkene değer atama.
Console.WriteLine(plaka_kodu);// değişkeninin değerini ekrana yazdırma

byte birSayi, birSayiDaha; //bir tiple birden fazla değişken tanımlama
birSayi = 0;
birSayiDaha = 255;
Console.WriteLine(birSayi);
Console.WriteLine(birSayiDaha);

sbyte sbyteTuru = 127; //+127 ile -128 arası değer alır
short kisa = 32767; // +32767 ile -32768 arası değer alır
ushort birazUzun = 65535; //0-65535 arası değer alır
int tamsayi = 1234567890; // 32 bitlik 4 byte
uint pozitifTamsayi = 4294967295; //0-4294967295 arası değer alır
long dahaUzunTamsayi = 1234567890000;
ulong enuzuntamsayi = 1234567890000000000;

// Kesirli Sayı Değişken Tipleri
float kesirliSayi = 4.5f; // 4byte yer kaplar 6-7 basamak
double kesirlisayi = 4.5; // 8byte yer kaplar 15-16 basamak

// Decimal Veri Tipi
decimal UrunFiyati = 9999; //12byte, duyarlı basamak 28 - 29

//Char veri tipi
char karakter = 'a'; // klavyeden girilen her bir karakter için kullanabilir, tek karakter tutar 2 byte yer kaplar 

//String veri tipi
string degisken; // klavyeden girilecek karakterlerden oluşan yapı
string degisken1, degisken2;
string metin = "string veri tipinde tüm karakterleri kullanabiliyoruz.";
Console.WriteLine(metin);

//Boolean veri tipi
bool islemSonuc = false; // Geriye true veya false değerlerini alır, 1 byte yer kaplar
// işlem başarılıysa
islemSonuc = true;

byte? kilo = null; //eğer bir değişkene başlangıç değeri olarak null vermek istersek veri tipinin yanına ? koyarız
kilo = 66;

//bir ürünün satışta olup olmadığını tutan değişken
bool? isSatistami = null;
// ürün satışta ise eğer    
isSatistami = true; // true ayarla  

// var ile değişken oluşturma
var birdegisken = "18";  //var ile oluşturulan değişkenlerde değişkenlerin veri tip c# tarafından değişkene atanan değere göre otomatik algılanır
var birsayi = 18;
var strmetin = "var kullanırsak değişkene değer atamak zorundayız";
var sonuc = false;

Console.WriteLine(birdegisken.GetType()); //ctrl+d kopyalama
Console.WriteLine(birdegisken); 
Console.WriteLine(birsayi.GetType());
Console.WriteLine(birsayi);
Console.WriteLine(strmetin.GetType());
Console.WriteLine(strmetin);
Console.WriteLine(sonuc.GetType());
Console.WriteLine(sonuc);

sonuc = true;
//sonuc = 1; var ile atanan bir değişkenin türü sonradan değiştirilemez ama atanan değer değiştirlebilir.

Console.WriteLine();
Console.WriteLine("Object Veri Tipi");
object nesne = "bu bir nesnedir"; // bu değişken türüne her türden veri atanabilir
Console.WriteLine(nesne);
Console.WriteLine(nesne.GetType());

nesne = 18;// object ile atanan değer değiştiriebilir.
Console.WriteLine(nesne);
Console.WriteLine(nesne.GetType());

object a = 10; // tam sayı 
object b = 'k'; // karakter 
object c = "metin"; // string 
object d = 12.9f; // float 

Console.WriteLine(a);
// C# ta sabit tanımlama
Console.WriteLine("C# ta sabit tanımlama");
int kdvOrani = 18; //sabitleri const olarak tanımlayıp program içersinde kullanabiliriz. sabitlerin değeri tanımlandığı yerde verilir sonradan değişmez
//kdvOrani = 20
const int iskonto = 25;
Console.WriteLine("kdvOrani");
Console.WriteLine(kdvOrani);

//ekrandan değer alma
Console.WriteLine("Ekrandan Değer Alma");
var deger = Console.ReadLine();
Console.WriteLine("Girdiğiniz değer");
Console.WriteLine(deger);