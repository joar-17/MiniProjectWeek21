using NanoidDotNet;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace MiniProjectWeek21
{
    internal class Menu
    {
        public static void PrintAll(ImportHandler input)
        {
            List<Asset> listOfAssets = input.GetAssets();
            List<Asset> sorted = listOfAssets.OrderBy(properties => properties.Office).ThenBy(properties => properties.PurchaseDate).ToList();

            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine($" {"ID".PadRight(6)} | {"Office".PadRight(10)} | {"Type".PadRight(13)} | {"Brand".PadRight(10)} | {"Model".PadRight(12)} | {"Price USD".PadRight(9)} | {"Local Price".PadRight(10)} | {"Purchase date".PadRight(13)} | {"AssetAge".PadRight(10)} | Status");
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------");

            foreach (Asset asset in sorted)
            {
                asset.Display();
            }

            Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------");
        }

        public static void Print(List<Asset> sorted)
        {
            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine($" {"ID".PadRight(6)} | {"Office".PadRight(10)} | {"Type".PadRight(13)} | {"Brand".PadRight(10)} | {"Model".PadRight(12)} | {"Price USD".PadRight(9)} | {"Local Price".PadRight(10)} | {"Purchase date".PadRight(13)} | {"AssetAge".PadRight(10)} | Status");
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------");

            foreach (Asset asset in sorted)
            {
                asset.Display();
            }

            Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------");
        }

        public static void Sort(ImportHandler input)
        {
            List<Asset> listOfAssets = input.GetAssets();
            Console.Write("Sort after (Brand, Type, Model): ");
            string userInput = Console.ReadLine();

            switch (userInput)
            {
                case "Brand":
                    List<Asset> sorted = listOfAssets.OrderBy(properties => properties.Brand).ToList();
                    Print(sorted);
                    break;
                case "Type":
                    List<Asset> sorted2 = listOfAssets.OrderBy(properties => properties.AssetType).ToList();
                    Print(sorted2);
                    break;
                case "Model":
                    List<Asset> sorted3 = listOfAssets.OrderBy(properties => properties.Model).ToList();
                    Print(sorted3);
                    break;
                default:
                    Console.WriteLine("\u001b[31mInvalid input\u001b[0m");
                    break;
            }
        }

        public static void Search(ImportHandler input)
        {
            Console.WriteLine();
            Console.Write("Enter the project you want to search for: ");
            string productModel = Console.ReadLine();
            List<Asset> listOfAssets = input.GetAssets();
            List<Asset> sorted = listOfAssets.Where(product => product.Model == productModel).ToList();

            if (sorted.Count != 0)
            {
                Print(sorted);
            }
            else
            {
                Console.WriteLine("\u001b[31mNo products found\u001b[0m");
            }
        }

        public static void AddToList(ImportHandler input)
        {
            try
            {
                List<Asset> listOfAssets = input.GetAssets();

                Console.Write("Enter type (Mobile Phone, Laptop): ");
                string typeOfAsset = Console.ReadLine();

                if (typeOfAsset == "Mobile Phone")
                {
                    Smartphone newObject = new Smartphone();

                    newObject.AssetType = typeOfAsset;

                    Console.Write("Enter brand: ");
                    newObject.Brand = Console.ReadLine();

                    Console.Write("Enter model: ");
                    newObject.Model = Console.ReadLine();

                    Console.Write("Enter cost ($): ");
                    int cost = int.Parse(Console.ReadLine());

                    Console.Write("Enter office (Austin, Sundsvall, Görlitz): ");
                    newObject.Office = Console.ReadLine();

                    double conversionRate;
                    switch (newObject.Office)
                    {
                        case "Görlitz":
                            conversionRate = Currency.EUR;
                            break;
                        case "Sundsvall":
                            conversionRate = Currency.SEK;
                            break;
                        case "Austin":
                            conversionRate = Currency.USD;
                            break;
                        default:
                            Console.WriteLine($"\u001b[31mNo office in {newObject.Office}\u001b[0m");
                            return;
                    }

                    newObject.PriceOfProduct = new Price(cost, conversionRate);



                    Console.Write("Enter purcase year (yyyy): ");
                    int year = int.Parse(Console.ReadLine());

                    Console.Write("Enter purcase month (mm): ");
                    int month = int.Parse(Console.ReadLine());

                    Console.Write("Enter purcase day (dd): ");
                    int day = int.Parse(Console.ReadLine());

                    newObject.PurchaseDate = new DateTime(year, month, day);

                    newObject.AssetAge = DateTime.Now - newObject.PurchaseDate;

                    if (newObject.AssetAge.Days < 0)
                    {
                        Console.WriteLine("\u001b[31mCannot enter a future date\u001b[0m");
                        return;
                    }

                    switch (newObject.AssetAge.Days)
                    {
                        case > 1005:
                            newObject.Status = "\u001b[31mRED\u001b[0m";
                            break;
                        case > 915:
                            newObject.Status = "\u001b[33mYELLOW\u001b[0m";
                            break;
                        default:
                            newObject.Status = " ";
                            break;
                    }

                    newObject.Id = Nanoid.Generate(size: 4);

                    listOfAssets.Add(newObject);

                    Console.WriteLine("\u001b[32mProduct added\u001b[0m");
                }
                else if (typeOfAsset == "Laptop")
                {

                    Computer newObject = new Computer();

                    newObject.AssetType = typeOfAsset;

                    Console.Write("Enter brand: ");
                    newObject.Brand = Console.ReadLine();

                    Console.Write("Enter model: ");
                    newObject.Model = Console.ReadLine();

                    Console.Write("Enter cost ($): ");
                    int cost = int.Parse(Console.ReadLine());

                    Console.Write("Enter office (Austin, Sundsvall, Görlitz): ");
                    newObject.Office = Console.ReadLine();

                    double conversionRate;
                    switch (newObject.Office)
                    {
                        case "Görlitz":
                            conversionRate = Currency.EUR;
                            break;
                        case "Sundsvall":
                            conversionRate = Currency.SEK;
                            break;
                        case "Austin":
                            conversionRate = Currency.USD;
                            break;
                        default:
                            Console.WriteLine($"\u001b[31mNo office in {newObject.Office}\u001b[0m");
                            return;
                    }

                    newObject.PriceOfProduct = new Price(cost, conversionRate);

                    

                    Console.Write("Enter purcase year (yyyy): ");
                    int year = int.Parse(Console.ReadLine());

                    Console.Write("Enter purcase month (mm): ");
                    int month = int.Parse(Console.ReadLine());

                    Console.Write("Enter purcase day (dd): ");
                    int day = int.Parse(Console.ReadLine());

                    newObject.PurchaseDate = new DateTime(year, month, day);

                    newObject.AssetAge = DateTime.Now - newObject.PurchaseDate;

                    if (newObject.AssetAge.Days < 0)
                    {
                        Console.WriteLine("\u001b[31mCannot enter a future date\u001b[0m");
                        return;
                    }

                    switch (newObject.AssetAge.Days)
                    {
                        case > 1005:
                            newObject.Status = "\u001b[31mRED\u001b[0m";
                            break;
                        case > 915:
                            newObject.Status = "\u001b[33mYELLOW\u001b[0m";
                            break;
                        default:
                            newObject.Status = " ";
                            break;
                    }

                    newObject.Id = Nanoid.Generate(size: 4);

                    listOfAssets.Add(newObject);

                    Console.WriteLine("\u001b[32mProduct added\u001b[0m");
                }
                else
                {
                    Console.WriteLine("\u001b[31mInvalid input\u001b[0m \n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }
}
