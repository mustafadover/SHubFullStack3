using System.Data.Entity;
using WindowsFormsAppAdoNetCRUD; // entity freamwork kullanabilmek için gerekli

namespace WindowsFormsAppEntityFrameworkCRUD
{
    internal class DatabaseContext : DbContext // Dbcontext sınıfı entitiy freamwork paketiyle birlikte gelir.
    {
        public virtual DbSet<Category> Categories { get; set; } // dbset tanımlayarak veritabanındaki tabloları sembolize ediyoruz.
        public virtual DbSet<Product> Produtcs { get; set; }
        public virtual DbSet<User> Users { get; set; }
    }
}
