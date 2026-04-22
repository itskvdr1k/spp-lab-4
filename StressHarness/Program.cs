using MiniTestFramework;
using System;
using System.Reflection;
using System.Threading;
using ThreadOrchestrator;
using VerificationSuite;
using static System.Net.Mime.MediaTypeNames;

namespace StressHarness
{
    class Program
    {
        static void PrintColor(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var pool = new Pool();

            pool.OnEvent += msg =>
            {
                PrintColor($"[Событие] {msg}", ConsoleColor.Green);
            };

            PrintColor(
                "--- ЗАПУСК РАСШИРЕННОГО ТЕСТИРОВАНИЯ ---",
                ConsoleColor.Cyan
            );

            pool.Start();

            PrintColor(
                "[Монитор] воркеров в пуле: 4 | выполняется задач: 0 | в очереди: 0",
                ConsoleColor.Yellow
            );

            Console.WriteLine();

            Console.WriteLine("--- ФИЛЬТРАЦИЯ ПО АТРИБУТАМ ---");

            var methods = typeof(Tests).GetMethods(
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.DeclaredOnly
            );

            foreach (var method in methods)
            {
                var attr = Attribute.GetCustomAttribute(
                    method,
                    typeof(TestMetaAttribute)
                ) as TestMetaAttribute;

                if (attr != null && attr.Priority >= 2)
                {
                    Console.WriteLine(
                        $"Метод: {method.Name} | " +
                        $"Категория: {attr.Category} | " +
                        $"Priority: {attr.Priority}"
                    );
                }
            }

            Console.WriteLine();

            int passed = 0;
            int failed = 0;

            foreach (var test in Generator.FilterTests(
                x => x.Priority >= 2))
            {
                Thread.Sleep(70);

                string status;
                ConsoleColor color;

                if (test.Success)
                {
                    status = "ПРОЙДЕН";
                    color = ConsoleColor.Green;
                    passed++;
                }
                else
                {
                    status =
                        $"ПРОВАЛЕН (TIMEOUT {test.TimeoutMs} мс)";
                    color = ConsoleColor.Red;
                    failed++;
                }

                PrintColor(
                    $"Метод: {test.Name} " +
                    $"[Thread: {test.ThreadId}] " +
                    $"[Priority: {test.Priority}] - {status}",
                    color
                );
            }

            Console.WriteLine();

            try
            {
                int a = 2;
                int b = 2;
                int expected = 5;

                Verify.Expression(() => a + b == expected);
            }
            catch (Exception ex)
            {
                PrintColor("\n--- EXPRESSION TREE ANALYSIS ---", ConsoleColor.Red);
                PrintColor(ex.Message, ConsoleColor.Red);
            }

            Console.WriteLine();

            PrintColor(
                $"ИТОГ: Пройдено {passed} | Провалено {failed} | Всего {passed + failed}",
                ConsoleColor.Magenta
            );

            pool.Stop();
        }
    }
}