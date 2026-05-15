namespace Ecommerce.Domain.Entities
{
    public class ProductEntity
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        protected ProductEntity() { }

        public ProductEntity(string name, string description, decimal price, int stock)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;

            Validate();
        }

        public void Update(string name, string description, decimal price)
        {
            Name = name;
            Description = description;
            Price = price;

            Validate();
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void DecreaseStock(int quantity)
        {
            if (Stock < quantity)
                throw new Exception("Insufficient stock");

            Stock -= quantity;
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new Exception("Name is required");

            if (Price <= 0)
                throw new Exception("Invalid price");
        }
    }
}
