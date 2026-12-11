using System;
using System.Collections.Generic;
using System.Text;

namespace SynchronizationDemo.Domain
{
    public class ProducerConsumer
    {
        private const int BufferCapacity = 5;

        //non per forza devono essere simmetrici
        private const int NProducers = 2;
        private const int NConsumers = 2;
        //portaten massime, simula fine giornata
        private const int MaxRequests = 20; 
        public ProducerConsumer() { }

        public void Run()
        {
            
            // Buffer => struttura dati (liste, code(queue), pile(stack), matrici...)
            Queue<int> buffer = new Queue<int>(); //FIFO access(tavolo, tray)

            // Threads
            Thread[] produces = new Thread[NProducers];
            Thread[] consumers = new Thread[NConsumers];

            // 3 Semaphores

            //1° accesso alla tavola
            //garantisce che un solo thread alla volta modifichi o legga la queue
            //se utilizzo using: "autoclosable", garantisce il rilascio delle risorse allocate
            var tableAccess = new SemaphoreSlim(1);

            //tenere traccia degli elementi presenti e blocca un consumatore quando la tavola è vuota
            var availableElements= new SemaphoreSlim(1);
            //tenere traccia degli slot liberi e blocca un produttore quando la tavola è piena
            var availableSlots = new SemaphoreSlim(1);

            //variabili condivise
            int nextElementId = 0;
            int NCreatedProducts = 0;
            int nConsumedProducts = 0;
        }

        private static void Produce()
        {
        }

        private static void Consume()
        {

        }
    }
}
