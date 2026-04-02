using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hafta3_Odev
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> bankaKuyrugu = new Queue<string>();
            bankaKuyrugu.Enqueue("Ali");
            bankaKuyrugu.Enqueue("Ayşe");
            bankaKuyrugu.Enqueue("Mehmet");
            bankaKuyrugu.Enqueue("Zeynep");

            Console.WriteLine($"Sıradaki: {bankaKuyrugu.Peek()}");

            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine($"Hizmet verildi: {bankaKuyrugu.Dequeue()}");
            }
            Console.WriteLine($"Kalan Kişi: {bankaKuyrugu.Count}\n");

            List<int> notlar = new List<int> { 85, 45, 90, 60, 75 };
            Console.WriteLine($"Not sayısı: {notlar.Count}");

            notlar.Sort();
            Console.WriteLine("Sıralı: " + string.Join(", ", notlar));

            notlar.Reverse();
            Console.WriteLine("Ters: " + string.Join(", ", notlar));
            Console.WriteLine($"İlk eleman: {notlar[0]}\n");

            var sonuc = Hesapla(10, 4);
            Console.WriteLine($"Toplam: {sonuc.toplam}, Bölüm: {sonuc.bolum}\n");

            HashSet<int> aEtkinligi = new HashSet<int> { 101, 102, 103, 104, 105 };
            HashSet<int> bEtkinligi = new HashSet<int> { 104, 105, 106, 107 };

            HashSet<int> union = new HashSet<int>(aEtkinligi);
            union.UnionWith(bEtkinligi);
            Console.WriteLine($"Birleşim: {string.Join(",", union)}");

            HashSet<int> intersect = new HashSet<int>(aEtkinligi);
            intersect.IntersectWith(bEtkinligi);
            Console.WriteLine($"Kesişim: {string.Join(",", intersect)}\n");
        }
        private static (int toplam, int fark, int carpim, double bolum) Hesapla(int a, int b)
        {
            return (a + b, a - b, a * b, (double)a / b);
        }
    }
}
