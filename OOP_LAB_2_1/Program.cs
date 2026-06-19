namespace OOP_LAB_2_1
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Threading;

    
        class Program
        {
            static Semaphore maxThreadsSemaphore = new Semaphore(4, 4);
            static object listMonitorLock = new object();
            static Mutex totalSumMutex = new Mutex();

            static List<string> resultsLog = new List<string>();
            static int totalSumAllSets = 0;

            static void Main()
            {
                Console.WriteLine("Обработка наборов чисел");
                string filePath = "numbers.txt";

                GenerateData(filePath);

                string[] lines = File.ReadAllLines(filePath);
                Thread[] threads = new Thread[lines.Length];
                Stopwatch sw = Stopwatch.StartNew();

                for (int i = 0; i < lines.Length; i++)
                {
                    int setId = i + 1;
                    string line = lines[i];
                    threads[i] = new Thread(() => ProcessSet(setId, line));
                    threads[i].Start();
                }

                foreach (var t in threads) t.Join();
                sw.Stop();

                Console.WriteLine("\n Лог обработки наборов");
                foreach (var res in resultsLog) Console.WriteLine(res);

                Console.WriteLine($"Общий итог всех сумм: {totalSumAllSets}");
                Console.WriteLine($"Время выполнения: {sw.ElapsedMilliseconds} мс");
                Console.ReadLine();
            }

            static void ProcessSet(int setId, string line)
            {
                maxThreadsSemaphore.WaitOne();
                try
                {
                    int[] numbers = line.Split(' ').Select(int.Parse).ToArray();
                    int localSum = numbers.Sum();
                    int threadId = Thread.CurrentThread.ManagedThreadId;

                    lock (listMonitorLock)
                    {
                        resultsLog.Add($"Набор {setId:D2}: Сумма = {localSum} (Обработал Поток {threadId})");
                    }

                    totalSumMutex.WaitOne();
                    try { totalSumAllSets += localSum; }
                    finally { totalSumMutex.ReleaseMutex(); }
                }
                finally
                {
                    maxThreadsSemaphore.Release();
                }
            }

            static void GenerateData(string path)
            {
                if (File.Exists(path)) return;
                Random rnd = new Random();
                using (StreamWriter sw = new StreamWriter(path))
                {
                    for (int i = 0; i < 15; i++)
                    {
                        var nums = Enumerable.Range(0, 100).Select(_ => rnd.Next(1, 101));
                        sw.WriteLine(string.Join(" ", nums));
                    }
                }
            }
        }
    }

