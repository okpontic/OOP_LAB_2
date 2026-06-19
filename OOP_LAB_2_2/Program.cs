namespace OOP_LAB_2_2
{
    using System;
    using System.Diagnostics;
    using System.Net.Http;
    using System.Threading.Tasks;

        class Program
        {
            static readonly string[] urls = {
            "https://jsonplaceholder.typicode.com/todos/1",
            "https://dummyjson.com/products/1",
            "https://api.restful-api.dev/objects/1"
        };

            static async Task Main()
            {
                Console.WriteLine("Запросы к серверам");
                Console.WriteLine("1 - Синхронно (Ждем каждый ответ по очереди)");
                Console.WriteLine("2 - Асинхронно (Отправляем все запросы разом)");
                string choice = Console.ReadLine();

                Stopwatch sw = Stopwatch.StartNew();
                try
                {
                    if (choice == "1")
                        RunSync();
                    else
                        await RunAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[КРИТИЧЕСКАЯ ОШИБКА]: Сервер ответил отказом или недоступен.");
                    Console.WriteLine($"Детали ошибки: {ex.Message}");
                }
                finally
                {
                    sw.Stop();
                    Console.WriteLine($"Общее время работы всех запросов: {sw.ElapsedMilliseconds} мс");
                    Console.ReadLine();
                }
            }

            static void RunSync()
            {
                using (HttpClient client = new HttpClient())
                {
                    foreach (var url in urls)
                    {
                        Console.WriteLine($"\n[Синхронно] Запрашиваем: {url}");
                        HttpResponseMessage response = client.GetAsync(url).Result;
                        response.EnsureSuccessStatusCode();

                        string json = response.Content.ReadAsStringAsync().Result;
                        Console.WriteLine($"Ответ сервера:\n{json}");
                    }
                }
            }

            static async Task RunAsync()
            {
                using (HttpClient client = new HttpClient())
                {
                    Task<string>[] tasks = new Task<string>[urls.Length];

                    for (int i = 0; i < urls.Length; i++)
                    {
                        string url = urls[i];
                        Console.WriteLine($"[Асинхронно] Полетел запрос к: {url}");
                        tasks[i] = ProcessUrlAsync(client, url);
                    }

                    string[] results = await Task.WhenAll(tasks);

                    Console.WriteLine("\nВсе ответы получены");
                    foreach (var json in results)
                    {
                        Console.WriteLine($"Ответ сервера:\n{json}\n");
                    }
                }
            }
            static async Task<string> ProcessUrlAsync(HttpClient client, string url)
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
        }
    }

