namespace Day4Assignment
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Product()
        {
            Name = "";
        }

        public Product(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}