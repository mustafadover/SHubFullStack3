namespace Konu14InterfacesArayuzler
{
    internal class Kategori : ISinifGereksinimleri
    {
        public int Id { get; set; } 
        public DateTime CreateDate { get; set; } 
        public DateTime UpdateDate { get; set; } 
        public bool IsActive { get; set; } 
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }
    }
}
