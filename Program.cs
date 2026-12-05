while (true)
{
    Console.Clear();

    Console.WriteLine("=== Book Manager ===");
    Console.WriteLine("1 - Add Book");
    Console.WriteLine("2 - List Books");
    Console.WriteLine("3 - Exit");

    Console.Write("Choose an option: ");

    var option = Console.ReadLine();

    switch (option)
    {
        case "1":
            Console.WriteLine("Add Book");
            break;

        case "2":
            Console.WriteLine("List Books");
            break;

        case "3":
            return;

        default:
            Console.WriteLine("Invalid option");
            break;
    }

    Console.ReadKey();
}