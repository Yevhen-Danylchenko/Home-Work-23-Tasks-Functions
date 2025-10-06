using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home_Work_23_Tasks.Models
{
    public class MyTasks
    {
        public void TaskNumbers()
        { 
            Task task_numbers = Task.Run(() =>
            {
                for (int i = 1; i < 11; i++)
                {
                    Console.WriteLine($"Task Numbers - Count: {i}");
                    Thread.Sleep(200);
                }
            });

            task_numbers.Wait();
        }

        public void TaskSum()
        {
            Task<int> sumNumbers = Task.Run(() =>
            {
                int sum = 0;
                for (int i = 1; i <= 100; i++)
                {
                    sum += i;
                    Thread.Sleep(100);
                }
                return sum;
            });

            Console.WriteLine($"Sum of numbers from 1 to 100 is: {sumNumbers.Result}");
        }

        public void TasksSumAndFactorialAndLetters()
        {
            Task<int> sumNumbers_1 = Task.Run(() =>
            {
                int sum = 0;
                for (int i = 1; i <= 100; i++)
                {
                    sum += i;
                    Thread.Sleep(100);
                }
                return sum;
            });

            Task<int> factorialTask = Task.Run(() =>
            {
                int factorial = 1;
                for (int i = 1; i <= 10; i++)
                {
                    factorial *= i;
                    Thread.Sleep(300);
                }
                return factorial;
            });

            Task<string> stringTask = Task.Run(() =>
            {
                string result = "";
                for (char c = 'A'; c <= 'Z'; c++)
                {
                    result += c;
                    Thread.Sleep(400);
                }
                return result;
            });

            Task message = Task.Run(async () =>
            {
                int seconds = 0;

                while (!sumNumbers_1.IsCompleted || !factorialTask.IsCompleted || !stringTask.IsCompleted)
                {
                    seconds += 2;
                    Console.WriteLine($"Timer {seconds}");
                    await Task.Delay(2000);
                }
            });

            Task.WaitAll(sumNumbers_1, factorialTask, stringTask, message);

            Console.WriteLine($"Sum of numbers from 1 to 100 is: {sumNumbers_1.Result}");
            Console.WriteLine($"Factorial of 5 is: {factorialTask.Result}");
            Console.WriteLine($"Concatenated string: {stringTask.Result}");
        }

        public void TaskStringAndFile()
        {
            Task readString = Task.Run(() =>
            {
                Console.WriteLine("Enter a string:");
                string input = Console.ReadLine();
                int length = input.Length;
                Console.WriteLine($"Length of the entered string: {length}");
                return input;
            });

            Task writeToFile = Task.Run(() =>
            {
                string filePath = "text.txt";
                using (StreamWriter writer = new StreamWriter(filePath, append: true))
                {
                    writer.WriteLine($"{readString}");
                }
                Console.WriteLine($"Data written to {filePath}");
            });

            Task.WaitAll(readString, writeToFile);
        }

        public void RandomNumbers()
        {
            Task<int[]> generateRandomNumbers = Task.Run(() =>
            {
                Random rand = new Random();
                int[] numbers = new int[10];
                for (int i = 0; i < numbers.Length; i++)
                {
                    numbers[i] = rand.Next(1, 101);
                    Thread.Sleep(100);
                }
                return numbers;
            });

            Task<int[]> eventNambers = generateRandomNumbers.ContinueWith(t =>
            {
                return t.Result.Where(n => n % 2 == 0).ToArray();
            });

            Task<double> averageTask = eventNambers.ContinueWith(t =>
            {
                return t.Result.Average();
            });

            Task.WaitAll(generateRandomNumbers, eventNambers, averageTask);

            Console.WriteLine($"Generated Random Numbers: {string.Join(", ", generateRandomNumbers.Result)}");
            Console.WriteLine($"Even Numbers: {string.Join(", ", eventNambers.Result)}");
            Console.WriteLine($"Average of Even Numbers: {averageTask.Result}");
        }

        public void SquereNumber()
        {
            Parallel.For(1, 21, i =>
            {
                int square = i * i;
                Console.WriteLine($"Square of {i} is {square}");
                Thread.Sleep(200);
            });
        }

        public void NameList()
        {
            List<string> names = new List<string>
            {
                "Alice", "Bob", "Charlie", "David", "Eve",
                "Frank", "Grace", "Hannah", "Ivy", "Jack"
            };
            Parallel.ForEach(names, name =>
            {
                string n = name;
                Console.WriteLine($"{n}: {n.Length}");
                Thread.Sleep(300);
            });
        }

        public void SumMass()
        {
            int[] num = { 4, 6, 7, 3, 12, 17, 8, 10, 131, 19, 24, 33, 80 };
            int sum = 0;
            int max = num[0];
            Parallel.Invoke(
                () =>
                {
                    for (int i = 0; i < num.Length; i++)
                    {
                        sum += num[i];
                        Thread.Sleep(200);
                    }
                },
                () =>
                {
                    for (int i = 1; i < num.Length; i++)
                    {
                        if (num[i] > max)
                        {
                            max = num[i];
                        }
                        Thread.Sleep(200);
                    }
                },
                () =>
                {
                    for (int i = 0; i < num.Length; i++)
                    {
                        Console.WriteLine(num[i]);
                        Thread.Sleep(200);
                    }
                    Console.WriteLine($"Sum: {sum}");
                    Console.WriteLine($"Max: {max}");
                }
            );
        }
    }
}
