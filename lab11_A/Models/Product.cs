namespace lab11_A.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public float Price { get; set; }
        public bool IsActive { get; set; } = true;
    }
}