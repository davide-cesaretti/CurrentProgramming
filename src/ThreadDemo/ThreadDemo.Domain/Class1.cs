namespace ThreadDemo.Domain;

public sealed class ThreadExperiments
{
    public void RunSequential()
    {
        Work("A");
        Work("B");
    }

    private static void Work(string name)
    {
        for (int i = 0; i < 5; i++) {

            // La classe Thread è builtin in C# e permette di gestire i threads
            Console.WriteLine($"Name: {name} - Thread: {Thread.CurrentThread.ManagedThreadId}");
            Thread.Sleep(500);
        }
    }
}
