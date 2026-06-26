namespace Task2;

public class Product
{
    public string Name { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }
    public Category Category { get; set; }
    public bool Bought { get; set; }

    public Product(string name, int quantity, double price, Category category)
    {
        Name = name;
        Quantity = quantity;
        Price = price;
        Category = category;
        Bought = false;
    }

    public double Subtotal()
    {
        return Price * Quantity;
    }

    public override string ToString()
    {
        string status;
        if (Bought)
        {
            status = "[X]";
        }
        else
        {
            status = "[ ]";
        }

        string categoryName;
        if (Category == null)
        {
            categoryName = "No category";
        }
        else
        {
            categoryName = Category.Name;
        }

        return status + " " + Name + " | Qty: " + Quantity + " | Price: " + Price +
               " | Subtotal: " + Subtotal() + " | Category: " + categoryName;
    }
}
