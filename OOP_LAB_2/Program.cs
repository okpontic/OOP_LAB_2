namespace OOP_LAB_2
{
    using System;
    using System.Diagnostics;
    using System.Threading;

    
        class Program
        {
            static readonly object monitorLock = new object();
            static readonly Mutex mutexLock = new Mutex();
            static readonly Semaphore semaphoreLock = new Semaphore(1, 1);

            static int totalPrimeCount = 0;

            static void Main()
            {
                Console.WriteLine("Подсчет простых чисел");
                Console.WriteLine("Выберите метод синхронизации:");
                Console.WriteLine("1 - Monitor (lock)");
                Console.WriteLine("2 - Mutex");
                Console.WriteLine("3 - Semaphore");
                string choice = Console.ReadLine();

                int maxNumber = 10000;
                int numThreads = 4;
                Thread[] threads = new Thread[numThreads];
                int range = maxNumber / numThreads;

                Stopwatch sw = Stopwatch.StartNew();

                for (int i = 0; i < numThreads; i++)
                {
                    int start = i * range + 1;
                    int end = (i == numThreads - 1) ? maxNumber : (i + 1) * range;

                    threads[i] = new Thread(() => FindPrimes(start, end, choice));
                    threads[i].Start();
                }

                foreach (var t in threads) t.Join();

                sw.Stop();
                Console.WriteLine($"Всего простых чисел найдено: {totalPrimeCount}");
                Console.WriteLine($"Время выполнения: {sw.ElapsedMilliseconds} мс");
                Console.ReadLine();
            }

            static void FindPrimes(int start, int end, string syncMethod)
            {
                int localCount = 0;
                int threadId = Thread.CurrentThread.ManagedThreadId;

                for (int i = start; i <= end; i++)
                {
                    Console.WriteLine($"[Поток {threadId}] Проверяем число {i}...");

                    if (IsPrime(i))
                    {
                        Console.WriteLine($"[Поток {threadId}] НАЙДЕНО ПРОСТОЕ ЧИСЛО: {i}");
                        localCount++;
                    }
                }

                switch (syncMethod)
                {
                    case "1":
                        lock (monitorLock) { totalPrimeCount += localCount; }
                        break;
                    case "2":
                        mutexLock.WaitOne();
                        try { totalPrimeCount += localCount; } finally { mutexLock.ReleaseMutex(); }
                        break;
                    case "3":
                        semaphoreLock.WaitOne();
                        try { totalPrimeCount += localCount; } finally { semaphoreLock.Release(); }
                        break;
                }
            }

            static bool IsPrime(int number)
            {
                if (number < 2) return false;
                for (int i = 2; i * i <= number; i++)
                    if (number % i == 0) return false;
                return true;
            }
        }
    }
