// See https://aka.ms/new-console-template for more information
using Mission3Assignment;

//Create inventory list of type FootItem
List<FoodItem> inventory = new List<FoodItem>();

Console.WriteLine("Food Bank Inventory System");

//Loop through menu until exited
bool continueCheck = true;
while (continueCheck)
{
    //Menu
    Console.WriteLine("1. Add Food Item");
    Console.WriteLine("2. Delete Food Item");
    Console.WriteLine("3. Print Food Items");
    Console.WriteLine("4. Exit");
    Console.Write("Select an option: \n");
    
    string? input = Console.ReadLine();
    int selection;

    //parse input as int for selection
    if (!int.TryParse(input, out selection))
    {
        Console.WriteLine("Please enter a valid number.");
        continue;
    }
    
    //Add food items
    if (selection == 1)
    {
        Console.WriteLine("\nAdding Food Item");
        
        //Enter Name
        Console.WriteLine("Food Name: ");
        string name = Console.ReadLine();
        
        //Enter Category
        Console.WriteLine("Food Category: ");
        string category = Console.ReadLine();
        
        //Enter Quantitu
        Console.WriteLine("Food Quantity: ");
        string quantity = Console.ReadLine();
        //Convert to Int
        int quantityInt;
        while (!int.TryParse(quantity, out quantityInt) || quantityInt < 0)
        {
            Console.WriteLine("Invalid quantity. Enter a non-negative number:");
            quantity = Console.ReadLine();
        }
        
        //Enter Expiration Date
        Console.WriteLine("Expiration Date: ");
        string expiration = Console.ReadLine();
        
        //Convert to DateTime
        DateTime expirationDate;
        while (!DateTime.TryParse(expiration, out expirationDate))
        {
            Console.WriteLine("Invalid date. Enter date as MM/DD/YYYY:");
            expiration = Console.ReadLine();
        }
        
        FoodItem fi = new FoodItem(name, category, quantityInt, expirationDate);
        
        inventory.Add(fi);
        
        Console.WriteLine("Food Item Added Successfully!");
        
        Console.Write("\nDo you want to continue? (y/n): ");
        if (Console.ReadLine() == "n")
        {
            continueCheck = false;
        }
    }
    
    //Delete food items
    else if (selection == 2)
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("\nNo food items to delete.");
            continue;
        }

        Console.WriteLine("\nSelect an Item to Delete:");

        // Print items with index numbers
        for (int i = 0; i < inventory.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {inventory[i].Name}");
        }

        Console.Write("Enter the number of the item to delete: ");
        string? input1 = Console.ReadLine();
        int index;

        if (!int.TryParse(input1, out index) || index < 1 || index > inventory.Count)
        {
            Console.WriteLine("Invalid selection.\n");
            continue;
        }

        // Remove item (subtract 1 because list is 0-based)
        inventory.RemoveAt(index - 1);

        Console.WriteLine("Item Deleted Successfully!");
        
        Console.Write("\nDo you want to continue? (y/n): ");
        if (Console.ReadLine() == "n")
        {
            continueCheck = false;
        }
        
    }
    
    //Display List of Food Items
    else if (selection == 3)
    {
        //check for empty list
        if (inventory.Count == 0)
        {
            Console.WriteLine("\nNo items to display.");
        }
        else
        {
            Console.WriteLine("Inventory List: ");
            int num = 1;
            foreach (FoodItem fi in inventory)
            {
                Console.WriteLine(num + ": " + 
                                  fi.Name + ", " + 
                                  fi.Category + ", " + 
                                  fi.Quantity + ", " + 
                                  fi.ExpirationDate);
            
                num++;
            }
        }
        
        Console.Write("\nDo you want to continue? (y/n): ");
        if (Console.ReadLine() == "n")
        {
            continueCheck = false;
        }
    }
    
    //Exit Program
    else if (selection == 4)
    {
        Console.WriteLine("Goodbye!");
        
        continueCheck = false;
    }
    
    //Check for valiid 1,2,3,4 input to meny
    else
    {
        Console.WriteLine("\nPlease select a valid option (1,2,3,4).");
    }
}

