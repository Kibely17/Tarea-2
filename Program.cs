namespace Task2;

public class Program
{
    private static List<Category> categories = new List<Category>();
    private static List<ShoppingList> shoppingLists = new List<ShoppingList>();

    public static void Main(string[] args)
    {
        LoadSampleData();

        bool keepRunning = true;
        while (keepRunning)
        {
            ShowMainMenu();
            string option = ReadOption();

            if (option == "1")
            {
                ManageCategories();
            }
            else if (option == "2")
            {
                ManageShoppingLists();
            }
            else if (option == "3")
            {
                keepRunning = false;
                Console.WriteLine("\nThank you for using the Household Shopping Register! Goodbye.");
            }
            else
            {
                Console.WriteLine("\n[Error] Invalid option. Please choose an option from 1 to 3.");
                Pause();
            }
        }
    }

    private static void ShowMainMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===========================================");
        Console.WriteLine("       HOUSEHOLD SHOPPING REGISTER");
        Console.WriteLine("===========================================");
        Console.WriteLine("1. Manage categories");
        Console.WriteLine("2. Manage shopping lists");
        Console.WriteLine("3. Exit");
        Console.WriteLine("-------------------------------------------");
        Console.Write("Select an option (1-3): ");
    }

    private static void ManageCategories()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine();
            Console.WriteLine("----------- CATEGORY MANAGEMENT -----------");
            Console.WriteLine("1. Create category");
            Console.WriteLine("2. View categories");
            Console.WriteLine("3. Delete category");
            Console.WriteLine("4. Back to main menu");
            Console.Write("Select an option (1-4): ");

            string option = ReadOption();

            if (option == "1")
            {
                CreateCategory();
            }
            else if (option == "2")
            {
                ShowCategories();
                Pause();
            }
            else if (option == "3")
            {
                DeleteCategory();
            }
            else if (option == "4")
            {
                back = true;
            }
            else
            {
                Console.WriteLine("\n[Error] Invalid option.");
                Pause();
            }
        }
    }

    private static void CreateCategory()
    {
        Console.WriteLine();
        string name = ReadText("Category name: ");
        Console.Write("Description (optional): ");
        string description = ReadOption();

        categories.Add(new Category(name, description));
        Console.WriteLine("\nCategory '" + name + "' created successfully.");
        Pause();
    }

    private static void ShowCategories()
    {
        Console.WriteLine("\n=== Registered categories ===");
        if (categories.Count == 0)
        {
            Console.WriteLine("(There are no registered categories.)");
            return;
        }

        for (int i = 0; i < categories.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + categories[i]);
        }
    }

    private static void DeleteCategory()
    {
        Console.WriteLine();
        ShowCategories();
        if (categories.Count == 0)
        {
            Pause();
            return;
        }

        int index = ReadInt("\nNumber of the category to delete (0 to cancel): ", 0, categories.Count);
        if (index == 0)
        {
            Console.WriteLine("Operation cancelled.");
            Pause();
            return;
        }

        Category category = categories[index - 1];
        categories.RemoveAt(index - 1);
        Console.WriteLine("\nCategory '" + category.Name + "' deleted.");
        Pause();
    }

    private static void ManageShoppingLists()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine();
            Console.WriteLine("--------- SHOPPING LIST MANAGEMENT ---------");
            Console.WriteLine("1. Create shopping list");
            Console.WriteLine("2. View shopping lists");
            Console.WriteLine("3. Open a list (add/mark/remove products)");
            Console.WriteLine("4. Delete shopping list");
            Console.WriteLine("5. Back to main menu");
            Console.Write("Select an option (1-5): ");

            string option = ReadOption();

            if (option == "1")
            {
                CreateShoppingList();
            }
            else if (option == "2")
            {
                ShowShoppingLists();
                Pause();
            }
            else if (option == "3")
            {
                OpenShoppingList();
            }
            else if (option == "4")
            {
                DeleteShoppingList();
            }
            else if (option == "5")
            {
                back = true;
            }
            else
            {
                Console.WriteLine("\n[Error] Invalid option.");
                Pause();
            }
        }
    }

    private static void CreateShoppingList()
    {
        Console.WriteLine();
        string name = ReadText("Shopping list name: ");
        shoppingLists.Add(new ShoppingList(name));
        Console.WriteLine("\nList '" + name + "' created successfully.");
        Pause();
    }

    private static void ShowShoppingLists()
    {
        Console.WriteLine("\n=== Shopping lists ===");
        if (shoppingLists.Count == 0)
        {
            Console.WriteLine("(There are no registered shopping lists.)");
            return;
        }

        for (int i = 0; i < shoppingLists.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + shoppingLists[i]);
        }
    }

    private static void DeleteShoppingList()
    {
        Console.WriteLine();
        ShowShoppingLists();
        if (shoppingLists.Count == 0)
        {
            Pause();
            return;
        }

        int index = ReadInt("\nNumber of the list to delete (0 to cancel): ", 0, shoppingLists.Count);
        if (index == 0)
        {
            Console.WriteLine("Operation cancelled.");
            Pause();
            return;
        }

        ShoppingList list = shoppingLists[index - 1];
        shoppingLists.RemoveAt(index - 1);
        Console.WriteLine("\nList '" + list.Name + "' deleted.");
        Pause();
    }

    private static void OpenShoppingList()
    {
        Console.WriteLine();
        ShowShoppingLists();
        if (shoppingLists.Count == 0)
        {
            Pause();
            return;
        }

        int index = ReadInt("\nNumber of the list to open (0 to cancel): ", 0, shoppingLists.Count);
        if (index == 0)
        {
            return;
        }

        ShoppingList list = shoppingLists[index - 1];
        ManageProducts(list);
    }

    private static void ManageProducts(ShoppingList list)
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine();
            Console.WriteLine("=== List: " + list.Name + " ===");
            Console.WriteLine("1. Add product");
            Console.WriteLine("2. Edit product");
            Console.WriteLine("3. Mark product as bought");
            Console.WriteLine("4. Remove product");
            Console.WriteLine("5. View products");
            Console.WriteLine("6. Back");
            Console.Write("Select an option (1-6): ");

            string option = ReadOption();

            if (option == "1")
            {
                AddProduct(list);
            }
            else if (option == "2")
            {
                EditProduct(list);
            }
            else if (option == "3")
            {
                MarkProductAsBought(list);
            }
            else if (option == "4")
            {
                RemoveProduct(list);
            }
            else if (option == "5")
            {
                ShowProducts(list);
                Pause();
            }
            else if (option == "6")
            {
                back = true;
            }
            else
            {
                Console.WriteLine("\n[Error] Invalid option.");
                Pause();
            }
        }
    }

    private static void AddProduct(ShoppingList list)
    {
        Console.WriteLine();
        string name = ReadText("Product name: ");
        int quantity = ReadInt("Quantity: ", 1, 1000000);
        double price = ReadDouble("Unit price: ", 0);
        Category category = SelectCategory();

        list.AddProduct(new Product(name, quantity, price, category));
        Console.WriteLine("\nProduct '" + name + "' added to list '" + list.Name + "'.");
        Pause();
    }

    private static void EditProduct(ShoppingList list)
    {
        Console.WriteLine();
        ShowProducts(list);
        if (list.Products.Count == 0)
        {
            Pause();
            return;
        }

        int index = ReadInt("\nNumber of the product to edit (0 to cancel): ", 0, list.Products.Count);
        if (index == 0)
        {
            Pause();
            return;
        }

        Product product = list.Products[index - 1];

        Console.WriteLine("\nLeave a field empty and press ENTER to keep the current value.");
        product.Name = ReadTextOrKeep("Name [" + product.Name + "]: ", product.Name);
        product.Quantity = ReadIntOrKeep("Quantity [" + product.Quantity + "]: ", product.Quantity, 1);
        product.Price = ReadDoubleOrKeep("Unit price [" + product.Price + "]: ", product.Price, 0);

        string currentCategory;
        if (product.Category == null)
        {
            currentCategory = "No category";
        }
        else
        {
            currentCategory = product.Category.Name;
        }

        Console.Write("Change category (current: " + currentCategory + ")? (y/n): ");
        string answer = ReadOption().ToLower();
        if (answer == "y")
        {
            product.Category = SelectCategory();
        }

        Console.WriteLine("\nProduct updated: " + product);
        Pause();
    }

    private static void MarkProductAsBought(ShoppingList list)
    {
        Console.WriteLine();
        ShowProducts(list);
        if (list.Products.Count == 0)
        {
            Pause();
            return;
        }

        int index = ReadInt("\nNumber of the product to mark as bought (0 to cancel): ", 0, list.Products.Count);
        if (index == 0)
        {
            Pause();
            return;
        }

        Product product = list.Products[index - 1];
        product.Bought = true;
        Console.WriteLine("\nProduct '" + product.Name + "' marked as bought.");
        Pause();
    }

    private static void RemoveProduct(ShoppingList list)
    {
        Console.WriteLine();
        ShowProducts(list);
        if (list.Products.Count == 0)
        {
            Pause();
            return;
        }

        int index = ReadInt("\nNumber of the product to remove (0 to cancel): ", 0, list.Products.Count);
        if (index == 0)
        {
            Pause();
            return;
        }

        Product product = list.Products[index - 1];
        list.RemoveProduct(index - 1);
        Console.WriteLine("\nProduct '" + product.Name + "' removed.");
        Pause();
    }

    private static void ShowProducts(ShoppingList list)
    {
        Console.WriteLine("\n=== Products of '" + list.Name + "' ===");
        if (list.Products.Count == 0)
        {
            Console.WriteLine("(The list has no products.)");
            return;
        }

        for (int i = 0; i < list.Products.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + list.Products[i]);
        }

        Console.WriteLine("-------------------------------------------");
        Console.WriteLine("List total    : " + list.Total());
        Console.WriteLine("Already bought: " + list.BoughtTotal());
    }

    private static Category SelectCategory()
    {
        if (categories.Count == 0)
        {
            Console.WriteLine("(There are no categories; the product will have no category.)");
            return null;
        }

        Console.WriteLine("\nAvailable categories:");
        for (int i = 0; i < categories.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + categories[i].Name);
        }

        int index = ReadInt("Select the category (0 = no category): ", 0, categories.Count);
        if (index == 0)
        {
            return null;
        }
        return categories[index - 1];
    }

    private static void LoadSampleData()
    {
        categories.Add(new Category("Food", "Food and drinks"));
        categories.Add(new Category("Cleaning", "Household cleaning products"));
        categories.Add(new Category("Hygiene", "Personal care"));
    }

    private static string ReadOption()
    {
        string input = Console.ReadLine();
        if (input == null)
        {
            return "";
        }
        return input.Trim();
    }

    private static string ReadText(string message)
    {
        while (true)
        {
            Console.Write(message);
            string text = ReadOption();
            if (text != "")
            {
                return text;
            }
            Console.WriteLine("[Error] This field is required. Please try again.");
        }
    }

    private static int ReadInt(string message, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            int value;
            if (!int.TryParse(input, out value))
            {
                Console.WriteLine("[Error] Invalid input. You must enter a whole number.");
            }
            else if (value < minimum)
            {
                Console.WriteLine("[Error] The value cannot be less than " + minimum + ".");
            }
            else if (value > maximum)
            {
                Console.WriteLine("[Error] The value cannot be greater than " + maximum + ".");
            }
            else
            {
                return value;
            }
        }
    }

    private static double ReadDouble(string message, double minimum)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            double value;
            if (!double.TryParse(input, out value))
            {
                Console.WriteLine("[Error] Invalid input. You must enter a number.");
            }
            else if (value < minimum)
            {
                Console.WriteLine("[Error] The value cannot be less than " + minimum + ".");
            }
            else
            {
                return value;
            }
        }
    }

    private static string ReadTextOrKeep(string message, string currentValue)
    {
        Console.Write(message);
        string text = ReadOption();
        if (text == "")
        {
            return currentValue;
        }
        return text;
    }

    private static int ReadIntOrKeep(string message, int currentValue, int minimum)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            if (input == null || input.Trim() == "")
            {
                return currentValue;
            }
            int value;
            if (!int.TryParse(input, out value))
            {
                Console.WriteLine("[Error] Invalid input. You must enter a whole number.");
            }
            else if (value < minimum)
            {
                Console.WriteLine("[Error] The value cannot be less than " + minimum + ".");
            }
            else
            {
                return value;
            }
        }
    }

    private static double ReadDoubleOrKeep(string message, double currentValue, double minimum)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            if (input == null || input.Trim() == "")
            {
                return currentValue;
            }
            double value;
            if (!double.TryParse(input, out value))
            {
                Console.WriteLine("[Error] Invalid input. You must enter a number.");
            }
            else if (value < minimum)
            {
                Console.WriteLine("[Error] The value cannot be less than " + minimum + ".");
            }
            else
            {
                return value;
            }
        }
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress ENTER to continue...");
        Console.ReadLine();
    }
}
