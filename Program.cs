using MiniProjectWeek21;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

Console.WriteLine("Welcome to Asset Tracker\n");
Console.WriteLine("Please read introduction carefully.");
Console.WriteLine("This application enables the user to see, search for and sort assets belonging to the company as well as adding new ones.\n");
Console.WriteLine("The company has three offices:");
Console.WriteLine("Austin, USA");
Console.WriteLine("Görlitz, Germany");
Console.WriteLine("Sundsvall, Sweden\n");
Console.WriteLine("When adding or sorting assets, enter the options provided in the instructions.");
Console.WriteLine("If no options are given, the user can enter any text.");
Console.WriteLine("Remember that the system is case sensitive! \n");

string usa = "Austin";
string sweden = "Sundsvall";
string germany = "Görlitz";

ImportHandler tracker = new ImportHandler();

tracker.AddAsset(new Smartphone(new Price(200, Currency.USD), DateTime.Now.AddMonths(-36 + 4), "Motorola", "X3", usa));
tracker.AddAsset(new Smartphone(new Price(400, Currency.USD), DateTime.Now.AddMonths(-36 + 5), "Motorola", "X3", usa));
tracker.AddAsset(new Smartphone(new Price(400, Currency.USD), DateTime.Now.AddMonths(-36 + 10), "Motorola", "X2", usa));
tracker.AddAsset(new Smartphone(new Price(4500, Currency.SEK), DateTime.Now.AddMonths(-36 + 6), "Samsung", "Galaxy 10", sweden));
tracker.AddAsset(new Smartphone(new Price(4500, Currency.SEK), DateTime.Now.AddMonths(-36 + 7), "Samsung", "Galaxy 10", sweden));
tracker.AddAsset(new Smartphone(new Price(3000, Currency.SEK), DateTime.Now.AddMonths(-36 + 4), "Sony", "XPeria 7", sweden));
tracker.AddAsset(new Smartphone(new Price(3000, Currency.SEK), DateTime.Now.AddMonths(-36 + 5), "Sony", "XPeria 7", sweden));
tracker.AddAsset(new Smartphone(new Price(220, Currency.EUR), DateTime.Now.AddMonths(-36 + 12), "Siemens", "Brick", germany));
tracker.AddAsset(new Computer(new Price(100, Currency.USD), DateTime.Now.AddMonths(-38), "Dell", "Desktop 900", usa));
tracker.AddAsset(new Computer(new Price(100, Currency.USD), DateTime.Now.AddMonths(-37), "Dell", "Desktop 900", usa));
tracker.AddAsset(new Computer(new Price(300, Currency.USD), DateTime.Now.AddMonths(-36 + 1), "Lenovo", "X100", usa));
tracker.AddAsset(new Computer(new Price(300, Currency.USD), DateTime.Now.AddMonths(-36 + 4), "Lenovo", "X200", usa));
tracker.AddAsset(new Computer(new Price(500, Currency.USD), DateTime.Now.AddMonths(-36 + 9), "Lenovo", "X300", usa));
tracker.AddAsset(new Computer(new Price(1500, Currency.SEK), DateTime.Now.AddMonths(-36 + 7), "Dell", "Optiplex 100", sweden));
tracker.AddAsset(new Computer(new Price(1400, Currency.SEK), DateTime.Now.AddMonths(-36 + 8), "Dell", "Optiplex 200", sweden));
tracker.AddAsset(new Computer(new Price(1300, Currency.SEK), DateTime.Now.AddMonths(-36 + 9), "Dell", "Optiplex 300", sweden));
tracker.AddAsset(new Computer(new Price(1600, Currency.EUR), DateTime.Now.AddMonths(-36 + 14), "Asus", "ROG 600", germany));
tracker.AddAsset(new Computer(new Price(1200, Currency.EUR), DateTime.Now.AddMonths(-36 + 4), "Asus", "ROG 500", germany));
tracker.AddAsset(new Computer(new Price(1200, Currency.EUR), DateTime.Now.AddMonths(-36 + 3), "Asus", "ROG 500", germany));
tracker.AddAsset(new Computer(new Price(1300, Currency.EUR), DateTime.Now.AddMonths(-36 + 2), "Asus", "ROG 500", germany));


while (true)
{
    Console.WriteLine("\n0 - Exit \n1 - Show all products \n2 - Search for products \n3 - Sort porducts \n4 - Add Product \n\n");
    Console.Write("Choose option: ");
    string userInput = Console.ReadLine();

    if (userInput == "0")
    {
        Console.WriteLine("Thank you for using Asset tracker");
        break;
    }
    
    switch (userInput)
    {
        case "1":
            Menu.PrintAll(tracker);
            break;
        case "2":
            Menu.Search(tracker);
            break;
        case "3":
            Menu.Sort(tracker);
            break;
        case "4":
            Menu.AddToList(tracker);
            break;
        default:
            Console.WriteLine("\u001b[31mInvalid input\u001b[0m \n");
            break;
    }
}