namespace DotnetInventory.Domain;

public sealed class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public Product(Guid id, string name, decimal price, int quantity)
    {
        Id = id;
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public Product UpdatePrice(decimal newPrice)
        => new Product(Id, Name, newPrice, Quantity);

    public Product UpdateQuantity(int newQuantity)
        => new Product(Id, Name, Price, newQuantity);

    public override string ToString()
    {
        return $"Product ID: {Id}, Name: {Name}, Price: {Price:C}";
    }
}