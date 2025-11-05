using System;
using System.Threading;

namespace MultiThreadingDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Main Thread Started\n");

            // Create threads for printing numbers and alphabets
            Thread thread1 = new Thread(PrintNumbers);
            Thread thread2 = new Thread(PrintAlphabets);

            // Start both threads
            thread1.Start();
            thread2.Start();

            // Wait for both threads to complete
            thread1.Join();
            thread2.Join();

            Console.WriteLine("\nMain Thread Completed");
        }

        static void PrintNumbers()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"[Thread 1] Number: {i}");
                Thread.Sleep(500); // pause to simulate delay
            }
        }

        static void PrintAlphabets()
        {
            for (char c = 'A'; c <= 'E'; c++)
            {
                Console.WriteLine($"[Thread 2] Alphabet: {c}");
                Thread.Sleep(500); // pause to simulate delay
            }
        }
    }
}
