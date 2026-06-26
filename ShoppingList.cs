namespace Task2;

public class ShoppingList
{
    public string Name { get; set; }
    public List<Product> Products { get; set; }

    public ShoppingList(string name)
    {
        Name = name;
        Products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
        Products.Add(product);
    }

    public void RemoveProduct(int index)
    {
        Products.RemoveAt(index);
    }

    public double Total()
    {
        double total = 0;
        foreach (Product product in Products)
        {
            total = total + product.Subtotal();
        }
        return total;
    }

    public double BoughtTotal()
    {
        double total = 0;
        foreach (Product product in Products)
        {
            if (product.Bought)
            {
                total = total + product.Subtotal();
            }
        }
        return total;
    }

    public override string ToString()
    {
        return Name + " - " + Products.Count + " product(s) - Total: " + Total();
    }
}
