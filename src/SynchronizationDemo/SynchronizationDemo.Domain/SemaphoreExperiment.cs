namespace SynchronizationDemo.Domain;

public class SemaphoreExperiment
{
    public SemaphoreExperiment() { }

    public void Run()
    {
        var printer = new SemaphoreSlim(2, 2);

        Thread[] students = new Thread[6];

        for(int i = 0; i < students.Length; i++) 
        {
            //ogni studente avrà un id partendo da 1
            int id = i + 1;
            //Funzione anonima
            students[i] = new Thread(() =>
            {
                Console.WriteLine($"Thread {id}: wanna print");
                Console.WriteLine($"Thread {id}: calling wait on printer");
                
                //se due thread hanno già chiamato await, il 3° rimarrà fuori e aspetterà
                //dunque è un'azione bloccante

                printer.Wait();

                try
                {
                    Console.WriteLine($"Thread {id}: entering critical section");
                    Thread.Sleep(1000); //simulating printing...
                    Console.WriteLine($"Thread {id}: ended printing");
                }

                finally
                {
                    printer.Release();

                    Console.WriteLine($"Thread {id}: caling realease");
                }
            });
        }

        foreach(var s in students)
        {
            s.Start();
        }

        foreach(var s in students)
        {
            s.Join();
        }

        Console.WriteLine("All students have printed...");
    }
}
