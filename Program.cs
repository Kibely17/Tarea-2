Dictionary<int, string> productNames = new Dictionary<int, string>();
Dictionary<int, int> productQuantities = new Dictionary<int, int>();
Dictionary<int, double> productPrices = new Dictionary<int, double>();
Dictionary<int, int> productCategoryId = new Dictionary<int, int>();
Dictionary<int, bool> productBought = new Dictionary<int, bool>();
List<int> productIds = new List<int>();
int nextProductId = 1;

Dictionary<int, string> categoryNames = new Dictionary<int, string>();
Dictionary<int, string> categoryDescriptions = new Dictionary<int, string>();
List<int> categoryIds = new List<int>();
int nextCategoryId = 1;

categoryIds.Add(1); categoryNames[1] = "Food"; categoryDescriptions[1] = "Food and drinks";
categoryIds.Add(2); categoryNames[2] = "Cleaning"; categoryDescriptions[2] = "Household cleaning products";
categoryIds.Add(3); categoryNames[3] = "Hygiene"; categoryDescriptions[3] = "Personal care";
nextCategoryId = 4;

productIds.Add(1); productNames[1] = "Rice"; productQuantities[1] = 2; productPrices[1] = 1.5; productCategoryId[1] = 1; productBought[1] = false;
productIds.Add(2); productNames[2] = "Soap"; productQuantities[2] = 3; productPrices[2] = 0.75; productCategoryId[2] = 3; productBought[2] = true;
nextProductId = 3;

Console.WriteLine("Welcome to the Household Shopping Register!");

bool running = true;
while (running)
{
    try
    {
        ShowMenu();

        Console.Write("Select an option (0-9): ");
        var option = Convert.ToInt32(Console.ReadLine());

        switch (option)
        {
            case 1:
                AddProduct();
                break;
            case 2:
                ListProducts();
                Pause();
                break;
            case 3:
                SearchProduct();
                break;
            case 4:
                EditProduct();
                break;
            case 5:
                DeleteProduct();
                break;
            case 6:
                AddCategory();
                break;
            case 7:
                ListCategories();
                Pause();
                break;
            case 8:
                EditCategory();
                break;
            case 9:
                DeleteCategory();
                break;
            case 0:
                running = false;
                Console.WriteLine("\nThank you for using the Shopping Register. Goodbye!");
                break;
            default:
                Console.WriteLine("\n[Error] Invalid option. Please choose a number from 0 to 9.");
                Pause();
                break;
        }
    }
    catch (Exception error)
    {
        Console.WriteLine($"\n[Error] Something went wrong: {error.Message}");
        Pause();
    }
}

void ShowMenu()
{
    Console.WriteLine();
    Console.WriteLine("===========================================");
    Console.WriteLine("       HOUSEHOLD SHOPPING REGISTER");
    Console.WriteLine("===========================================");
    Console.WriteLine("--- Products ---");
    Console.WriteLine("1. Add product");
    Console.WriteLine("2. List products");
    Console.WriteLine("3. Search product");
    Console.WriteLine("4. Edit product");
    Console.WriteLine("5. Delete product");
    Console.WriteLine("--- Categories ---");
    Console.WriteLine("6. Add category");
    Console.WriteLine("7. List categories");
    Console.WriteLine("8. Edit category");
    Console.WriteLine("9. Delete category");
    Console.WriteLine("-------------------------------------------");
    Console.WriteLine("0. Exit");
}

void AddProduct()
{
    Console.WriteLine("\n--- Add product ---");

    var name = ReadRequiredText("Product name: ");
    var quantity = ReadInt("Quantity: ", 1, 1000000);
    var price = ReadDouble("Unit price: ", 0);
    var categoryId = SelectCategory();

    var id = nextProductId;
    nextProductId++;

    productIds.Add(id);
    productNames[id] = name;
    productQuantities[id] = quantity;
    productPrices[id] = price;
    productCategoryId[id] = categoryId;
    productBought[id] = false;

    Console.WriteLine($"\nProduct '{name}' added with id {id}.");
    Pause();
}

void ListProducts()
{
    Console.WriteLine("\n=== Product list ===");
    if (productIds.Count == 0)
    {
        Console.WriteLine("(There are no registered products.)");
        return;
    }

    double total = 0;
    for (var i = 0; i < productIds.Count; i++)
    {
        var id = productIds[i];
        ShowProduct(id);
        total = total + (productPrices[id] * productQuantities[id]);
    }
    Console.WriteLine("-------------------------------------------");
    Console.WriteLine($"Grand total: {total}");
}

void ShowProduct(int id)
{
    string status;
    if (productBought[id])
    {
        status = "[X]";
    }
    else
    {
        status = "[ ]";
    }

    var subtotal = productPrices[id] * productQuantities[id];

    Console.WriteLine($"[id {id}] {status} {productNames[id]} | Qty: {productQuantities[id]} | Price: {productPrices[id]} | Subtotal: {subtotal} | Category: {CategoryLabel(productCategoryId[id])}");
}

void SearchProduct()
{
    if (productIds.Count == 0)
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
    var criterion = ReadInt("Select a criterion (1-4): ", 1, 4);

    var found = 0;

    if (criterion == 1)
    {
        var text = ReadRequiredText("Type part of the name: ").ToLower();
        for (var i = 0; i < productIds.Count; i++)
        {
            var id = productIds[i];
            if (productNames[id].ToLower().Contains(text))
            {
                ShowProduct(id);
                found++;
            }
        }
    }
    else if (criterion == 2)
    {
        var text = ReadRequiredText("Type the category: ").ToLower();
        for (var i = 0; i < productIds.Count; i++)
        {
            var id = productIds[i];
            if (CategoryLabel(productCategoryId[id]).ToLower().Contains(text))
            {
                ShowProduct(id);
                found++;
            }
        }
    }
    else if (criterion == 3)
    {
        for (var i = 0; i < productIds.Count; i++)
        {
            var id = productIds[i];
            if (productBought[id])
            {
                ShowProduct(id);
                found++;
            }
        }
    }
    else if (criterion == 4)
    {
        for (var i = 0; i < productIds.Count; i++)
        {
            var id = productIds[i];
            if (!productBought[id])
            {
                ShowProduct(id);
                found++;
            }
        }
    }

    if (found == 0)
    {
        Console.WriteLine("\nNo products were found with that criterion.");
    }
    else
    {
        Console.WriteLine($"\n{found} product(s) found.");
    }
    Pause();
}

void EditProduct()
{
    Console.WriteLine();
    ListProducts();
    if (productIds.Count == 0)
    {
        Pause();
        return;
    }

    var id = ReadInt("\nEnter the product id to edit (0 to cancel): ", 0, int.MaxValue);
    if (id == 0)
    {
        Console.WriteLine("Operation cancelled.");
        Pause();
        return;
    }
    if (!productNames.ContainsKey(id))
    {
        Console.WriteLine($"[Error] There is no product with id {id}.");
        Pause();
        return;
    }

    Console.WriteLine("\nLeave a field empty and press ENTER to keep the current value.");
    productNames[id] = ReadTextOrKeep($"Name [{productNames[id]}]: ", productNames[id]);
    productQuantities[id] = ReadIntOrKeep($"Quantity [{productQuantities[id]}]: ", productQuantities[id], 1);
    productPrices[id] = ReadDoubleOrKeep($"Price [{productPrices[id]}]: ", productPrices[id], 0);

    Console.Write($"Change category (current: {CategoryLabel(productCategoryId[id])})? (y/n): ");
    var answer = ReadText().ToLower();
    if (answer == "y")
    {
        productCategoryId[id] = SelectCategory();
    }

    Console.Write("Mark as bought? (y/n): ");
    var markBought = ReadText().ToLower();
    if (markBought == "y")
    {
        productBought[id] = true;
    }

    Console.WriteLine("\nProduct updated:");
    ShowProduct(id);
    Pause();
}

void DeleteProduct()
{
    Console.WriteLine();
    ListProducts();
    if (productIds.Count == 0)
    {
        Pause();
        return;
    }

    var id = ReadInt("\nEnter the product id to delete (0 to cancel): ", 0, int.MaxValue);
    if (id == 0)
    {
        Console.WriteLine("Operation cancelled.");
        Pause();
        return;
    }
    if (!productNames.ContainsKey(id))
    {
        Console.WriteLine($"[Error] There is no product with id {id}.");
        Pause();
        return;
    }

    Console.Write($"Are you sure you want to delete '{productNames[id]}'? 1. Yes, 2. No: ");
    var confirm = Convert.ToInt32(Console.ReadLine());
    if (confirm != 1)
    {
        Console.WriteLine("Operation cancelled.");
        Pause();
        return;
    }

    var name = productNames[id];

    productNames.Remove(id);
    productQuantities.Remove(id);
    productPrices.Remove(id);
    productCategoryId.Remove(id);
    productBought.Remove(id);
    productIds.Remove(id);

    Console.WriteLine($"\nProduct '{name}' deleted.");
    Pause();
}

void AddCategory()
{
    Console.WriteLine("\n--- Add category ---");
    var name = ReadRequiredText("Category name: ");

    if (CategoryNameExists(name, 0))
    {
        Console.WriteLine($"\n[Error] A category named '{name}' already exists.");
        Pause();
        return;
    }

    Console.Write("Description (optional): ");
    var description = ReadText();

    var id = nextCategoryId;
    nextCategoryId++;

    categoryIds.Add(id);
    categoryNames[id] = name;
    categoryDescriptions[id] = description;

    Console.WriteLine($"\nCategory '{name}' added with id {id}.");
    Pause();
}

void ListCategories()
{
    Console.WriteLine("\n=== Category list ===");
    if (categoryIds.Count == 0)
    {
        Console.WriteLine("(There are no registered categories.)");
        return;
    }

    for (var i = 0; i < categoryIds.Count; i++)
    {
        var id = categoryIds[i];
        Console.WriteLine($"[id {id}] {categoryNames[id]}: {categoryDescriptions[id]}");
    }
}

void EditCategory()
{
    Console.WriteLine();
    ListCategories();
    if (categoryIds.Count == 0)
    {
        Pause();
        return;
    }

    var id = ReadInt("\nEnter the category id to edit (0 to cancel): ", 0, int.MaxValue);
    if (id == 0)
    {
        Console.WriteLine("Operation cancelled.");
        Pause();
        return;
    }
    if (!categoryNames.ContainsKey(id))
    {
        Console.WriteLine($"[Error] There is no category with id {id}.");
        Pause();
        return;
    }

    Console.WriteLine("\nLeave a field empty and press ENTER to keep the current value.");
    var newName = ReadTextOrKeep($"Name [{categoryNames[id]}]: ", categoryNames[id]);

    if (CategoryNameExists(newName, id))
    {
        Console.WriteLine($"\n[Error] A category named '{newName}' already exists. No changes were made.");
        Pause();
        return;
    }

    categoryNames[id] = newName;
    categoryDescriptions[id] = ReadTextOrKeep($"Description [{categoryDescriptions[id]}]: ", categoryDescriptions[id]);

    Console.WriteLine($"\nCategory updated: {categoryNames[id]}: {categoryDescriptions[id]}");
    Pause();
}

void DeleteCategory()
{
    Console.WriteLine();
    ListCategories();
    if (categoryIds.Count == 0)
    {
        Pause();
        return;
    }

    var id = ReadInt("\nEnter the category id to delete (0 to cancel): ", 0, int.MaxValue);
    if (id == 0)
    {
        Console.WriteLine("Operation cancelled.");
        Pause();
        return;
    }
    if (!categoryNames.ContainsKey(id))
    {
        Console.WriteLine($"[Error] There is no category with id {id}.");
        Pause();
        return;
    }

    var inUse = CountProductsUsingCategory(id);
    if (inUse > 0)
    {
        Console.WriteLine($"\n[Error] Cannot delete '{categoryNames[id]}': it is used by {inUse} product(s).");
        Pause();
        return;
    }

    Console.Write($"Are you sure you want to delete '{categoryNames[id]}'? 1. Yes, 2. No: ");
    var confirm = Convert.ToInt32(Console.ReadLine());
    if (confirm != 1)
    {
        Console.WriteLine("Operation cancelled.");
        Pause();
        return;
    }

    var name = categoryNames[id];
    categoryNames.Remove(id);
    categoryDescriptions.Remove(id);
    categoryIds.Remove(id);

    Console.WriteLine($"\nCategory '{name}' deleted.");
    Pause();
}

int SelectCategory()
{
    if (categoryIds.Count == 0)
    {
        Console.WriteLine("(There are no categories; the product will have no category.)");
        return 0;
    }

    Console.WriteLine("\nCategory:");
    for (var i = 0; i < categoryIds.Count; i++)
    {
        var id = categoryIds[i];
        Console.WriteLine($"{i + 1}. {categoryNames[id]}");
    }
    Console.WriteLine("0. None");

    var choice = ReadInt("Select: ", 0, categoryIds.Count);
    if (choice == 0)
    {
        return 0;
    }
    return categoryIds[choice - 1];
}

string CategoryLabel(int categoryId)
{
    if (categoryId == 0 || !categoryNames.ContainsKey(categoryId))
    {
        return "No category";
    }
    return categoryNames[categoryId];
}

int CountProductsUsingCategory(int categoryId)
{
    var count = 0;
    for (var i = 0; i < productIds.Count; i++)
    {
        var id = productIds[i];
        if (productCategoryId[id] == categoryId)
        {
            count++;
        }
    }
    return count;
}

bool CategoryNameExists(string name, int exceptId)
{
    for (var i = 0; i < categoryIds.Count; i++)
    {
        var id = categoryIds[i];
        if (id != exceptId && categoryNames[id].ToLower() == name.ToLower())
        {
            return true;
        }
    }
    return false;
}

string ReadText()
{
    var input = Console.ReadLine();
    if (input == null)
    {
        return "";
    }
    return input.Trim();
}

string ReadRequiredText(string message)
{
    while (true)
    {
        Console.Write(message);
        var text = ReadText();
        if (text != "")
        {
            return text;
        }
        Console.WriteLine("[Error] This field is required. Please try again.");
    }
}

int ReadInt(string message, int minimum, int maximum)
{
    while (true)
    {
        Console.Write(message);
        var input = ReadText();
        try
        {
            var value = Convert.ToInt32(input);
            if (value < minimum)
            {
                Console.WriteLine($"[Error] The value cannot be less than {minimum}.");
            }
            else if (value > maximum)
            {
                Console.WriteLine($"[Error] The value cannot be greater than {maximum}.");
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

double ReadDouble(string message, double minimum)
{
    while (true)
    {
        Console.Write(message);
        var input = ReadText();
        try
        {
            var value = Convert.ToDouble(input);
            if (value < minimum)
            {
                Console.WriteLine($"[Error] The value cannot be less than {minimum}.");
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

string ReadTextOrKeep(string message, string currentValue)
{
    Console.Write(message);
    var text = ReadText();
    if (text == "")
    {
        return currentValue;
    }
    return text;
}

int ReadIntOrKeep(string message, int currentValue, int minimum)
{
    while (true)
    {
        Console.Write(message);
        var input = ReadText();
        if (input == "")
        {
            return currentValue;
        }
        try
        {
            var value = Convert.ToInt32(input);
            if (value < minimum)
            {
                Console.WriteLine($"[Error] The value cannot be less than {minimum}.");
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

double ReadDoubleOrKeep(string message, double currentValue, double minimum)
{
    while (true)
    {
        Console.Write(message);
        var input = ReadText();
        if (input == "")
        {
            return currentValue;
        }
        try
        {
            var value = Convert.ToDouble(input);
            if (value < minimum)
            {
                Console.WriteLine($"[Error] The value cannot be less than {minimum}.");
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

void Pause()
{
    Console.WriteLine("\nPress ENTER to continue...");
    Console.ReadLine();
}
