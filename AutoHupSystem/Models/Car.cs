namespace AutoHupSystem.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public List<Category>? Categories { get; set; }
    }
}
