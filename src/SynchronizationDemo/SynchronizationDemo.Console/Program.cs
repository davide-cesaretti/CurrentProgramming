using SynchronizationDemo.Domain;

SemaphoreExperiment semaphore = new();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("SYNCRONIZATON DEMO");
    Console.WriteLine("0. Esci");
    Console.Write("Scelta: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            semaphore.Run();
            break;

        case "2":
            break;

        case "3":
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Scelta non valida.");
            break;
    }

    Console.WriteLine("Premi INVIO per continuare...");
    Console.ReadLine();
}