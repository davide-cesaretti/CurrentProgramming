using System;
using System.Collections.Generic;
using System.Threading;

namespace SynchronizationDemo.Domain
{
    public class ProducerConsumer
    {
        private const int Stop = -1;
        private const int BufferCapacity = 5;
        private const int NProducers = 2;
        private const int NConsumers = 2;
        private const int MaxRequests = 20;

        public ProducerConsumer() { }

        public void Run()
        {
            Queue<int> buffer = new Queue<int>();

            Thread[] producers = new Thread[NProducers];
            Thread[] consumers = new Thread[NConsumers];

            // Uso 'using' per garantire il rilascio delle risorse dei semafori
            using var tableAccess = new SemaphoreSlim(1, 1);
            using var availableElements = new SemaphoreSlim(0, BufferCapacity);
            using var availableSlots = new SemaphoreSlim(BufferCapacity, BufferCapacity);

            int nextElementId = 0;
            int nCreatedProduct = 0;
            int nConsumedProduct = 0;

            for (int i = 0; i < NConsumers; i++)
            {
                int id = i + 1;
                consumers[i] = new Thread(() => Consume(
                    id, buffer, availableSlots, availableElements, tableAccess, ref nConsumedProduct
                ));
                consumers[i].Start();
            }

            for (int i = 0; i < NProducers; i++)
            {
                int id = i + 1;
                producers[i] = new Thread(() => Produce(
                    id, buffer, availableSlots, availableElements, tableAccess, ref nextElementId, ref nCreatedProduct
                ));
                producers[i].Start();
            }

            // 1. Aspetto prima la fine di tutti i produttori
            for (int i = 0; i < NProducers; i++)
            {
                producers[i].Join();
            }

            // 2. Inserisco una sentinella per ogni consumatore
            for (int i = 0; i < NConsumers; i++)
            {
                availableSlots.Wait();
                tableAccess.Wait();
                try
                {
                    buffer.Enqueue(Stop);
                    Console.WriteLine("[MAIN] Inserita sentinella");
                }
                finally
                {
                    tableAccess.Release();
                }
                // Sveglio un consumatore per fargli leggere la sentinella
                availableElements.Release();
            }

            // 3. Ora posso aspettare la terminazione dei consumatori
            for (int i = 0; i < NConsumers; i++)
            {
                consumers[i].Join();
            }

            Console.WriteLine();
            Console.WriteLine($"Richieste prodotte: {nCreatedProduct}");
            Console.WriteLine($"Richieste completate: {nConsumedProduct}");
        }

        private void Produce(
            int id,
            Queue<int> buffer,
            SemaphoreSlim availableSlots,
            SemaphoreSlim availableElements,
            SemaphoreSlim tableAccess,
            ref int nextElementId,
            ref int nCreatedProduct)
        {
            while (true)
            {
                int item = Interlocked.Increment(ref nextElementId);

                // Corretto: esco solo quando supero il massimo consentito
                if (item > MaxRequests) break;

                availableSlots.Wait();
                try
                {
                    tableAccess.Wait();
                    try
                    {
                        buffer.Enqueue(item);
                        Interlocked.Increment(ref nCreatedProduct);
                        Console.WriteLine($"[P{id}] Inserita richiesta {item}. Elementi nel buffer: {buffer.Count}");
                    }
                    finally
                    {
                        tableAccess.Release();
                    }
                }
                catch
                {
                    availableSlots.Release();
                    throw; // Rilancio per evitare di chiamare availableElements.Release()
                }

                availableElements.Release();
                Thread.Sleep(Random.Shared.Next(50, 151));
            }
        }

        private void Consume(
            int id,
            Queue<int> buffer,
            SemaphoreSlim availableSlots,
            SemaphoreSlim availableElements,
            SemaphoreSlim tableAccess,
            ref int nConsumedProducts)
        {
            while (true)
            {
                availableElements.Wait();
                int item;

                tableAccess.Wait();
                try
                {
                    item = buffer.Dequeue();
                    Console.WriteLine($"[C{id}] Prelevata richiesta {item}. Elementi nel buffer: {buffer.Count}");
                }
                finally
                {
                    tableAccess.Release();
                }

                availableSlots.Release();

                if (item == Stop)
                {
                    Console.WriteLine($"[C{id}] Ricevuta la sentinella: termino");
                    return;
                }

                Thread.Sleep(Random.Shared.Next(100, 251));
                Interlocked.Increment(ref nConsumedProducts);
                Console.WriteLine($"[C{id}] Completata richiesta {item}");
            }
        }
    }
}