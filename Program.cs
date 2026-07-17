namespace Task2;

// ============================================================
//   HOUSEHOLD SHOPPING REGISTER (rudimentary version)
//   Data kept in memory using lists and a dictionary.
//   No external classes: everything is handled with methods.
// ============================================================
public class Program
{
    // --- Product data: individual (parallel) lists ---
    // Position 0 of every list belongs to the same product,
    // position 1 to the next one, and so on.
    private static List<string> names = new List<string>();
    private static List<string> categories = new List<string>();
    private static List<int> quantities = new List<int>();
    private static List<double> prices = new List<double>();
    private static List<bool> bought = new List<bool>();

    // --- Category catalog: dictionary (name -> description) ---
    private static Dictionary<string, string> categoryCatalog = new Dictionary<string, string>();

    public static void Main(string[] args)
    {
        LoadSampleData();

        bool keepRunning = true;
        while (keepRunning)
        {
            // General safety net: if any unexpected error happens inside an
            // operation, the program shows a message and keeps running.
            try
            {
                ShowMenu();
                string option = ReadText();

                if (option == "1")
                {
                    AddProduct();
                }
                else if (option == "2")
                {
                    ListProducts();
                    Pause();
                }
                else if (option == "3")
                {
                    SearchProduct();
                }
                else if (option == "4")
                {
                    EditProduct();
                }
                else if (option == "5")
                {
                    DeleteProduct();
                }
                else if (option == "6")
                {
                    ManageCategories();
                }
                else if (option == "7")
                {
                    keepRunning = false;
                    Console.WriteLine("\nThank you for using the Shopping Register. Goodbye!");
                }
                else
                {
                    Console.WriteLine("\n[Error] Invalid option. Please choose an option from 1 to 7.");
                    Pause();
                }
            }
            catch (Exception error)
            {
                Console.WriteLine("\n[Unexpected error] " + error.Message);
                Pause();
            }
        }
    }

    // ------------------------------------------------------------
    //   MENU
    // ------------------------------------------------------------
    private static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===========================================");
        Console.WriteLine("       HOUSEHOLD SHOPPING REGISTER");
        Console.WriteLine("===========================================");
        Console.WriteLine("1. Add product");
        Console.WriteLine("2. List products");
        Console.WriteLine("3. Search product");
        Console.WriteLine("4. Edit product");
        Console.WriteLine("5. Delete product");
        Console.WriteLine("6. Manage categories");
        Console.WriteLine("7. Exit");
        Console.WriteLine("-------------------------------------------");
        Console.Write("Select an option (1-7): ");
    }

    // ------------------------------------------------------------
    //   ADD
    // ------------------------------------------------------------
    private static void AddProduct()
    {
        Console.WriteLine("\n--- Add product ---");

        string name = ReadRequiredText("Product name: ");
        int quantity = ReadInt("Quantity: ", 1, 1000000);
        double price = ReadDouble("Unit price: ", 0);
        string category = SelectCategory();

        // A value is added at the SAME position in every list.
        names.Add(name);
        quantities.Add(quantity);
        prices.Add(price);
        categories.Add(category);
        bought.Add(false);

        Console.WriteLine("\nProduct '" + name + "' added successfully.");
        Pause();
    }

    // ------------------------------------------------------------
    //   LIST
    // ------------------------------------------------------------
    private static void ListProducts()
    {
        Console.WriteLine("\n=== Product list ===");
        if (names.Count == 0)
        {
            Console.WriteLine("(There are no registered products.)");
            return;
        }

        double total = 0;
        for (int i = 0; i < names.Count; i++)
        {
            ShowProduct(i);
            total = total + (prices[i] * quantities[i]);
        }
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine("Grand total: " + total);
    }

    // Shows a single product using its index in the lists.
    private static void ShowProduct(int i)
    {
        string status;
        if (bought[i])
        {
            status = "[X]";
        }
        else
        {
            status = "[ ]";
        }

        double subtotal = prices[i] * quantities[i];

        Console.WriteLine((i + 1) + ". " + status + " " + names[i] +
                          " | Qty: " + quantities[i] +
                          " | Price: " + prices[i] +
                          " | Subtotal: " + subtotal +
                          " | Category: " + categories[i]);
    }

    // ------------------------------------------------------------
    //   SEARCH (by several criteria)
    // ------------------------------------------------------------
    private static void SearchProduct()
    {
        if (names.Count == 0)
        {
            Console.WriteLine("\n(There are no registered products to search.)");
            Pause();
            return;
        }

        Console.WriteLine("\n--- Search product ---");
        Console.WriteLine("1. By name");
        Console.WriteLine("2. By category");
        Console.WriteLine("3. Only bought");
        Console.WriteLine("4. Only pending");
        Console.Write("Select a criterion (1-4): ");
        string criterion = ReadText();

        int found = 0;

        if (criterion == "1")
        {
            string text = ReadRequiredText("Type part of the name: ").ToLower();
            for (int i = 0; i < names.Count; i++)
            {
                if (names[i].ToLower().Contains(text))
                {
                    ShowProduct(i);
                    found++;
                }
            }
        }
        else if (criterion == "2")
        {
            string text = ReadRequiredText("Type the category: ").ToLower();
            for (int i = 0; i < names.Count; i++)
            {
                if (categories[i].ToLower().Contains(text))
                {
                    ShowProduct(i);
                    found++;
                }
            }
        }
        else if (criterion == "3")
        {
            for (int i = 0; i < names.Count; i++)
            {
                if (bought[i])
                {
                    ShowProduct(i);
                    found++;
                }
            }
        }
        else if (criterion == "4")
        {
            for (int i = 0; i < names.Count; i++)
            {
                if (!bought[i])
                {
                    ShowProduct(i);
                    found++;
                }
            }
        }
        else
        {
            Console.WriteLine("\n[Error] Invalid criterion.");
            Pause();
            return;
        }

        if (found == 0)
        {
            Console.WriteLine("\nNo products were found with that criterion.");
        }
        else
        {
            Console.WriteLine("\n" + found + " product(s) found.");
        }
        Pause();
    }

    // ------------------------------------------------------------
    //   EDIT
    // ------------------------------------------------------------
    private static void EditProduct()
    {
        Console.WriteLine();
        ListProducts();
        if (names.Count == 0)
        {
            Pause();
            return;
        }

        int number = ReadInt("\nNumber of the product to edit (0 to cancel): ", 0, names.Count);
        if (number == 0)
        {
            Console.WriteLine("Operation cancelled.");
            Pause();
            return;
        }

        int i = number - 1; // the real index inside the lists

        Console.WriteLine("\nLeave a field empty and press ENTER to keep the current value.");
        names[i] = ReadTextOrKeep("Name [" + names[i] + "]: ", names[i]);
        quantities[i] = ReadIntOrKeep("Quantity [" + quantities[i] + "]: ", quantities[i], 1);
        prices[i] = ReadDoubleOrKeep("Price [" + prices[i] + "]: ", prices[i], 0);

        Console.Write("Change category (current: " + categories[i] + ")? (y/n): ");
        string answer = ReadText().ToLower();
        if (answer == "y")
        {
            categories[i] = SelectCategory();
        }

        Console.Write("Mark as bought? (y/n): ");
        string markBought = ReadText().ToLower();
        if (markBought == "y")
        {
            bought[i] = true;
        }

        Console.WriteLine("\nProduct updated:");
        ShowProduct(i);
        Pause();
    }

    // ------------------------------------------------------------
    //   DELETE
    // ------------------------------------------------------------
    private static void DeleteProduct()
    {
        Console.WriteLine();
        ListProducts();
        if (names.Count == 0)
        {
            Pause();
            return;
        }

        int number = ReadInt("\nNumber of the product to delete (0 to cancel): ", 0, names.Count);
        if (number == 0)
        {
            Console.WriteLine("Operation cancelled.");
            Pause();
            return;
        }

        int i = number - 1;
        string name = names[i];

        // The SAME position is removed from every list so they stay aligned.
        names.RemoveAt(i);
        quantities.RemoveAt(i);
        prices.RemoveAt(i);
        categories.RemoveAt(i);
        bought.RemoveAt(i);

        Console.WriteLine("\nProduct '" + name + "' deleted.");
        Pause();
    }

    // ------------------------------------------------------------
    //   CATEGORIES (Dictionary) - management submenu
    // ------------------------------------------------------------
    private static void ManageCategories()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine();
            Console.WriteLine("----------- CATEGORY MANAGEMENT -----------");
            Console.WriteLine("1. Add category");
            Console.WriteLine("2. List categories");
            Console.WriteLine("3. Edit category");
            Console.WriteLine("4. Delete category");
            Console.WriteLine("5. Back to main menu");
            Console.Write("Select an option (1-5): ");

            string option = ReadText();

            if (option == "1")
            {
                AddCategory();
            }
            else if (option == "2")
            {
                ShowCategories();
                Pause();
            }
            else if (option == "3")
            {
                EditCategory();
            }
            else if (option == "4")
            {
                DeleteCategory();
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

    private static void ShowCategories()
    {
        Console.WriteLine("\n=== Available categories ===");
        if (categoryCatalog.Count == 0)
        {
            Console.WriteLine("(There are no registered categories.)");
            return;
        }

        int number = 1;
        foreach (KeyValuePair<string, string> category in categoryCatalog)
        {
            Console.WriteLine(number + ". " + category.Key + ": " + category.Value);
            number++;
        }
    }

    private static void AddCategory()
    {
        Console.WriteLine("\n--- Add category ---");
        string name = ReadRequiredText("Category name: ");

        // A dictionary cannot have two keys with the same name.
        if (categoryCatalog.ContainsKey(name))
        {
            Console.WriteLine("\n[Error] A category named '" + name + "' already exists.");
            Pause();
            return;
        }

        Console.Write("Description (optional): ");
        string description = ReadText();

        categoryCatalog.Add(name, description);
        Console.WriteLine("\nCategory '" + name + "' added successfully.");
        Pause();
    }

    private static void EditCategory()
    {
        Console.WriteLine();
        ShowCategories();
        if (categoryCatalog.Count == 0)
        {
            Pause();
            return;
        }

        // Build a numbered list of the keys so the user can pick one.
        List<string> keys = GetCategoryKeys();
        int number = ReadInt("\nNumber of the category to edit (0 to cancel): ", 0, keys.Count);
        if (number == 0)
        {
            Console.WriteLine("Operation cancelled.");
            Pause();
            return;
        }

        string oldName = keys[number - 1];
        string oldDescription = categoryCatalog[oldName];

        Console.WriteLine("\nLeave a field empty and press ENTER to keep the current value.");
        string newName = ReadTextOrKeep("Name [" + oldName + "]: ", oldName);
        string newDescription = ReadTextOrKeep("Description [" + oldDescription + "]: ", oldDescription);

        // If the name changed, make sure the new name is not already used.
        if (newName != oldName && categoryCatalog.ContainsKey(newName))
        {
            Console.WriteLine("\n[Error] A category named '" + newName + "' already exists. No changes were made.");
            Pause();
            return;
        }

        // Replace the entry in the dictionary (remove old key, add new one).
        categoryCatalog.Remove(oldName);
        categoryCatalog.Add(newName, newDescription);

        // Update every product that used the old category name.
        if (newName != oldName)
        {
            for (int i = 0; i < categories.Count; i++)
            {
                if (categories[i] == oldName)
                {
                    categories[i] = newName;
                }
            }
        }

        Console.WriteLine("\nCategory updated: " + newName + ": " + newDescription);
        Pause();
    }

    private static void DeleteCategory()
    {
        Console.WriteLine();
        ShowCategories();
        if (categoryCatalog.Count == 0)
        {
            Pause();
            return;
        }

        List<string> keys = GetCategoryKeys();
        int number = ReadInt("\nNumber of the category to delete (0 to cancel): ", 0, keys.Count);
        if (number == 0)
        {
            Console.WriteLine("Operation cancelled.");
            Pause();
            return;
        }

        string name = keys[number - 1];
        categoryCatalog.Remove(name);

        // Any product that used this category is set to "No category".
        for (int i = 0; i < categories.Count; i++)
        {
            if (categories[i] == name)
            {
                categories[i] = "No category";
            }
        }

        Console.WriteLine("\nCategory '" + name + "' deleted. Products that used it now show 'No category'.");
        Pause();
    }

    // Returns the category names as a numbered list (same order shown on screen).
    private static List<string> GetCategoryKeys()
    {
        List<string> keys = new List<string>();
        foreach (KeyValuePair<string, string> category in categoryCatalog)
        {
            keys.Add(category.Key);
        }
        return keys;
    }

    // Lets the user pick a category from the dictionary or use "No category".
    private static string SelectCategory()
    {
        if (categoryCatalog.Count == 0)
        {
            return "No category";
        }

        Console.WriteLine("\nAvailable categories:");
        List<string> keys = GetCategoryKeys();
        for (int i = 0; i < keys.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + keys[i]);
        }

        int index = ReadInt("Select the category (0 = No category): ", 0, keys.Count);
        if (index == 0)
        {
            return "No category";
        }
        return keys[index - 1];
    }

    // ------------------------------------------------------------
    //   SAMPLE DATA
    // ------------------------------------------------------------
    private static void LoadSampleData()
    {
        categoryCatalog.Add("Food", "Food and drinks");
        categoryCatalog.Add("Cleaning", "Household cleaning products");
        categoryCatalog.Add("Hygiene", "Personal care");

        names.Add("Rice");
        quantities.Add(2);
        prices.Add(1.5);
        categories.Add("Food");
        bought.Add(false);

        names.Add("Soap");
        quantities.Add(3);
        prices.Add(0.75);
        categories.Add("Hygiene");
        bought.Add(true);
    }

    // ------------------------------------------------------------
    //   HELPER METHODS (reading and validation)
    // ------------------------------------------------------------
    private static string ReadText()
    {
        string input = Console.ReadLine();
        if (input == null)
        {
            return "";
        }
        return input.Trim();
    }

    private static string ReadRequiredText(string message)
    {
        while (true)
        {
            Console.Write(message);
            string text = ReadText();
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
            try
            {
                int value = int.Parse(Console.ReadLine());
                if (value < minimum)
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
            catch (FormatException)
            {
                Console.WriteLine("[Error] Invalid input. You must type a whole number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("[Error] The number is too large.");
            }
        }
    }

    private static double ReadDouble(string message, double minimum)
    {
        while (true)
        {
            Console.Write(message);
            try
            {
                double value = double.Parse(Console.ReadLine());
                if (value < minimum)
                {
                    Console.WriteLine("[Error] The value cannot be less than " + minimum + ".");
                }
                else
                {
                    return value;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("[Error] Invalid input. You must type a number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("[Error] The number is too large.");
            }
        }
    }

    private static string ReadTextOrKeep(string message, string currentValue)
    {
        Console.Write(message);
        string text = ReadText();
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
            string input = ReadText();
            if (input == "")
            {
                return currentValue;
            }
            try
            {
                int value = int.Parse(input);
                if (value < minimum)
                {
                    Console.WriteLine("[Error] The value cannot be less than " + minimum + ".");
                }
                else
                {
                    return value;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("[Error] Invalid input. You must type a whole number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("[Error] The number is too large.");
            }
        }
    }

    private static double ReadDoubleOrKeep(string message, double currentValue, double minimum)
    {
        while (true)
        {
            Console.Write(message);
            string input = ReadText();
            if (input == "")
            {
                return currentValue;
            }
            try
            {
                double value = double.Parse(input);
                if (value < minimum)
                {
                    Console.WriteLine("[Error] The value cannot be less than " + minimum + ".");
                }
                else
                {
                    return value;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("[Error] Invalid input. You must type a number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("[Error] The number is too large.");
            }
        }
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress ENTER to continue...");
        Console.ReadLine();
    }
}
