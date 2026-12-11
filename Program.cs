// Lern programming by creating a Shopping Store application in C#
// Created by: Oleksiy Havryliuk
// Date: 2026-11-12

using System.Text;

static class Program
{
    /// <summary>
    /// A dictionary that holds the available items in the store along with their prices.
    /// </summary>
    private static Dictionary<string, decimal> _items =
    new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
    {
        {
            "Apple", 1.99m
        },
        {
            "Banana", 0.99m
        },
        {
            "Orange", 1.49m
        },
        {
            "Grapes", 2.99m
        },
        {
            "Mango", 1.79m
        },
        {
            "Broat", 1.99m
        }
    };


    /// <summary>
    /// The user's current balance in the store, initialized to 10.00.
    /// </summary>
    private static decimal _userValue = 10m;

    private static void Main()
    {
        Console.Clear();
        Console.WriteLine("Welcome to Store! \nPlese enter the item you want to buy: ");
        DisplayItems();
        DisplayBalance();
        DisplayQuitOption();


        while (true)
        {
            string userWrite = String.Empty;
            userWrite = GetUserInput();

            if (userWrite == "quit")
            {
                Console.WriteLine("Exiting the store. Thank you for visiting!");
                break;
            }

            while (true)
            {
                if (String.IsNullOrEmpty(userWrite))
                {
                    userWrite = GetUserInput();
                }

                if (string.IsNullOrEmpty(userWrite))
                {
                    Console.WriteLine("Please enter a valid item name.");
                    userWrite = String.Empty;
                    continue;
                }
                else if (_items.ContainsKey(userWrite))
                {
                    BuyItem(userWrite);
                    break;
                }
                else
                {
                    Console.WriteLine("Item not found. Please enter a valid item name.");
                    userWrite = String.Empty;
                    continue;
                }
            }
        }
    }

    private static string GetUserInput()
    {
        return Console.ReadLine().Trim();
    }

    /// <summary>
    /// Displays the option for the user to quit the store.
    /// </summary>
    private static void DisplayQuitOption()
    {
        Console.WriteLine("Type 'quit' to exit the store.");
    }

    /// <summary>
    /// Buys an item from the store if the user can afford it.
    /// </summary>
    /// <param name="itemName">The name of the item to buy.</param>
    private static void BuyItem(string itemName)
    {
        if (_items.ContainsKey(itemName))
        {
            decimal itemPrice = _items[itemName];

            if (CanAffordItem(itemPrice))
            {
                _userValue -= itemPrice;
                Console.WriteLine($"You have purchased {itemName} for {FormatPrice(itemPrice)}.");
                DisplayBalance();
            }
            else
            {
                Console.WriteLine($"You cannot afford {itemName}.");
                DisplayBalance();
            }
        }
    }

    /// <summary>
    /// Checks if the user can afford an item based on their current balance.
    /// </summary>
    /// <param name="itemPrice">The price of the item to check.</param>
    /// <returns>True if the user can afford the item, false otherwise.</returns>
    private static bool CanAffordItem(decimal itemPrice)
    {
        return _userValue >= itemPrice;
    }


    /// <summary>
    /// Displays the user's current balance in a formatted manner.
    /// </summary>
    private static void DisplayBalance()
    {
        Console.WriteLine($"Your current balance is: {FormatPrice(_userValue)}");
    }

    /// <summary>
    /// Displays the available items in the store along with their prices in a formatted manner.
    /// </summary>
    private static void DisplayItems()
    {
        Console.WriteLine($"Available items: \n {GetItemsView()}");
    }


    /// <summary>
    /// Generates a formatted string representation of the available items in the store along with their prices.
    /// </summary>
    /// <returns>The formatted string of available items.</returns>
    private static string GetItemsView()
    {
        StringBuilder sb = new StringBuilder();
        foreach (var item in _items)
        {
            sb.AppendLine($"Item: {item.Key}, Price: {FormatPrice(item.Value)}");
        }
        return sb.ToString();
    }


    /// <summary>
    /// Formats a decimal price value to a string representation with two decimal places and a dollar sign.
    /// </summary>
    /// <param name="price">The price to format.</param>
    /// <returns>The formatted price string.</returns>
    private static string FormatPrice(decimal price)
    {
        return price.ToString("0.00") + "$";
    }
}