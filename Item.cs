public class Item 
{
    public string Name { get; set; }
    public int Id { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }

    public static int ItemCount = 0;

    public Item(int id, string name, int quantity, double price)
    {
        Name = name;
        Id = id;
        Quantity = quantity;
        Price = price;
    }

    public void PrintItem() 
    {
        Console.WriteLine("Item: id = " + Id + " | name = " + Name + " | quantity = " + Quantity + " | price = " + Price);
    }
}