namespace Interview.Models
{
    public class Fruits
    {
        public int F_id { get; set; }
        public required string Fruit_Name { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public required string Fruit_Type { get; set; }
    }
}
