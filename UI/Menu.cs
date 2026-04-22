using historia_usuario_4.Services;

namespace historia_usuario_4.UI;

public class Menu
{
    private readonly PetService _service;

    public Menu(PetService service)
    {
        _service = service;
    }
    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== MAIN MENU =====");
            Console.WriteLine("1. Add Module");
            Console.WriteLine("2. Attend Module");
            Console.WriteLine("3. Exit");
            Console.Write("Select an option: ");

            var option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    AddModule();
                    break;

                case "2":
                    AttendModule();
                    break;

                case "3":
                    Console.WriteLine("Exiting...");
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

        }
    }

    private void AddModule()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== Add Module =====");
            Console.WriteLine("1. Get");
            Console.WriteLine("2. Attend Module");
            Console.WriteLine("3. Exit");
            Console.Write("Select an option: ");

            var option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Console.WriteLine("Add Module selected.");
                    var all = _service.GetAll();
                    foreach (var a in all)
                    {
                        Console.WriteLine(a.Name);
                    }

                    Console.ReadKey();
                    break;
                case "2":
                    AttendModule();
                    break;

                case "3":
                    Console.WriteLine("Exiting...");
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private void AttendModule()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== Attend Module =====");
            Console.WriteLine("1. Attend Module");
            Console.WriteLine("2. Exit");
            Console.Write("Select an option: ");

            var option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Console.WriteLine("Attend Module selected.");
                    Console.WriteLine("Pet id");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Visit reason");
                    string reason = Console.ReadLine();
                    Console.WriteLine("Treatment");
                    string treatment = Console.ReadLine();

                    var found = _service.GetOne(id);

                    Console.WriteLine(found.Name);

                    var all = _service.Attend(id, reason, treatment);
                    
                    Console.ReadKey();
                    break;
                case "2":
                    Console.WriteLine("Exiting...");
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}