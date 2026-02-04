using System;
using System.Collections.Generic;
using System.Text;

namespace Konu08SiniflarClasses
{
    internal class Urun
    {
        // class içinde değişken - field kullanımı
        internal int Id;
        internal string Adi;
        internal decimal Fiyati;
        // class içinde property kullanımı
        public string UrunAciklamasi { get; set; }
        public string Markasi { get; set; }
        public bool Durum { get; set; }
        public int KategoriId { get; set; } // ürününün hangi kategoriye ait olduğu bilgisinin tutar
        public Kategori? Kategori { get; set; } // navigation property ürün ve kategori arasında ilişki kurar.
    }
}
