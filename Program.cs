while (true)
{
    Console.Clear();

    Console.WriteLine("=== Book Manager ===");
    Console.WriteLine("1 - Add Book");
    Console.WriteLine("2 - List Books");
    Console.WriteLine("3 - Exit");

    Console.Write("\nChoose an option: ");

    var option = Console.ReadLine();

    switch (option)
    {
        case "1":
            Console.WriteLine("Add Book selected");
            break;

        case "2":
            Console.WriteLine("List Books selected");
            break;

        case "3":
            return;

        default:
            Console.WriteLine("Invalid option");
            break;
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}