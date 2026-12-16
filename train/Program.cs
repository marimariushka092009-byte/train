
using train.Data;
using train.Models;

using var db = new AppDbContext();

while (true)
{
    Console.ForegroundColor = ConsoleColor.DarkMagenta;
    Console.WriteLine("\n===== TRAIN MANAGEMENT =====");
    Console.WriteLine("1. Add Train");
    Console.WriteLine("2. View Trains");
    Console.WriteLine("3. Update Train");
    Console.WriteLine("4. Delete Train");
    Console.WriteLine("5. Exit");
    Console.WriteLine("6. Search Train");

    Console.Write("\nChoose option: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            AddTrain();
            break;

        case "2":
            ViewTrains();
            break;

        case "3":
            UpdateTrain();
            break;

        case "4":
            DeleteTrain();
            break;

        case "5":
            Console.WriteLine("Goodbye!");
            return;

        case "6":
            SearchTrain();
            break;

        default:
            Console.WriteLine("Invalid choice!");
            break;
    }
}

void AddTrain()
{
    Train train = new Train();

    Console.Write("Enter train name: ");
    train.Name = Console.ReadLine() ?? "";

    Console.Write("Enter departure station: ");
    train.From = Console.ReadLine() ?? "";

    Console.Write("Enter destination station: ");
    train.To = Console.ReadLine() ?? "";

    Console.Write("Enter departure time: ");
    train.Time = Console.ReadLine() ?? "";

    db.Trains.Add(train);
    db.SaveChanges();

    Console.WriteLine("Train added successfully!");
}

void ViewTrains()
{
    var trains = db.Trains.ToList();

    if (trains.Count == 0)
    {
        Console.WriteLine("No trains found!");
        return;
    }

    foreach (var train in trains)
    {
        Console.WriteLine("\n--------------------");
        Console.WriteLine($"ID: {train.Id}");
        Console.WriteLine($"Name: {train.Name}");
        Console.WriteLine($"From: {train.From}");
        Console.WriteLine($"To: {train.To}");
        Console.WriteLine($"Time: {train.Time}");
    }
}

void UpdateTrain()
{
    Console.Write("Enter Train ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID!");
        return;
    }

    var train = db.Trains.Find(id);

    if (train == null)
    {
        Console.WriteLine("Train not found!");
        return;
    }

    Console.Write("New name: ");
    train.Name = Console.ReadLine() ?? "";

    Console.Write("New departure station: ");
    train.From = Console.ReadLine() ?? "";

    Console.Write("New destination station: ");
    train.To = Console.ReadLine() ?? "";

    Console.Write("New departure time: ");
    train.Time = Console.ReadLine() ?? "";

    db.SaveChanges();

    Console.WriteLine("Train updated successfully!");
}

void DeleteTrain()
{
    Console.Write("Enter Train ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID!");
        return;
    }

    var train = db.Trains.Find(id);

    if (train == null)
    {
        Console.WriteLine("Train not found!");
        return;
    }

    db.Trains.Remove(train);
    db.SaveChanges();

    Console.WriteLine("Train deleted successfully!");
}

void SearchTrain()
{
    Console.Write("Enter Train ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID!");
        return;
    }

    var train = db.Trains.Find(id);

    if (train == null)
    {
        Console.WriteLine("Train not found!");
        return;
    }
    Console.ForegroundColor = ConsoleColor.DarkMagenta;
    Console.WriteLine("\n--------------------");
    Console.WriteLine($"ID: {train.Id}");
    Console.WriteLine($"Name: {train.Name}");
    Console.WriteLine($"From: {train.From}");
    Console.WriteLine($"To: {train.To}");
    Console.WriteLine($"Time: {train.Time}");
}
