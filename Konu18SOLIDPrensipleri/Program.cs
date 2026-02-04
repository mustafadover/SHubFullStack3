namespace Konu18SOLIDPrensipleri
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Konu18 SOLID Prensipleri");
            Console.WriteLine("Robert Cecil Martin tarafından öne sürülen geliştirilecek yazılımın esnek, yeniden kullanılabilir, sürdürülebilir ve anlaşılır olmasını hedefleyen, kod tekrarını önleyen prensipler bölümüdür.");
            Console.WriteLine();

            Console.WriteLine("S - Single Responsibility(Tek Sorumluluk Prensibi");
            Console.WriteLine(" \t 1 sınıf veya metodun sadece 1 sorumluluğunun olması gerekir!");

            Console.WriteLine();

            Console.WriteLine("O  - Open-Closed Principle");
            Console.WriteLine("\t Bir sınıf veya metot var olan özelliklerini korumalı değişikliğe izin vermemelidir");

            Console.WriteLine();

            Console.WriteLine("L  - Liskov Subtitution");
            Console.WriteLine("\t Kodlarımızda her hangi bir değişiklik yapmaya gerek duymadan alt sınıfları türedikleri üst sınıfların yerine kullanabilmeliyiz");

            Console.WriteLine();

            Console.WriteLine("I Interface sergeregation");
            Console.WriteLine("\t Sorumlulukların hepsini tek bir arayüzde toplama yerine özelliştirilmiş birden fazla arayüz kullanmalıyız.");

            Console.WriteLine();

            Console.WriteLine("D - Dependency Inversion");
            Console.WriteLine("\t Sınıflararası bağımlılıklar olabildiğince az olmalıdır. Özellikle üst seviye sınıflar alt seviye sınıflara bağımlı olmamalıdır.");

        }
    }
}
