namespace DynamicalProgramming
{
    public class KnapsackSolver
    {
        public (int maxValue, List<int> items) Solve(int capacity, int[] weights, int[] values, bool printTable)
        {
            if (capacity < 0) throw new ArgumentException("Вместимость не может быть отрицательной.");
            if (weights.Length != values.Length) throw new ArgumentException("Массивы весов и стоимостей должны иметь одинаковую длину.");

            int n = weights.Length - 1;
            int[,] dp = new int[n + 1, capacity + 1];

            for (int i = 1; i <= n; i++)
            {
                for (int s = 0; s <= capacity; s++)
                {
                    if (weights[i] <= s)
                    {
                        int include = dp[i - 1, s - weights[i]] + values[i];
                        int exclude = dp[i - 1, s];
                        dp[i, s] = Math.Max(include, exclude);
                    }
                    else
                    {
                        dp[i, s] = dp[i - 1, s];
                    }
                }
            }

            if (printTable)
            {
                PrintTable(dp, n, capacity, weights, values);
            }

            List<int> chosenItems = ReconstructItems(dp, weights, n, capacity);

            return (dp[n, capacity], chosenItems);
        }
        private List<int> ReconstructItems(int[,] dp, int[] weights, int n, int capacity)
        {
            List<int> items = new List<int>();
            int i = n;
            int s = capacity;

            while (i > 0 && s > 0)
            {
                if (dp[i, s] != dp[i - 1, s])
                {
                    items.Add(i);
                    s -= weights[i];
                }
                i--;
            }

            items.Reverse();
            return items;
        }
        private void PrintTable(int[,] dp, int n, int capacity, int[] weights, int[] values)
        {
            Console.WriteLine("\nТаблица динамического программирования:");
            Console.Write("i\\s |");
            for (int s = 0; s <= capacity; s++)
                Console.Write($"{s,4}");
            Console.WriteLine();
            Console.WriteLine(new string('-', 6 + (capacity + 1) * 4));

            for (int i = 0; i <= n; i++)
            {
                Console.Write($"{i,3}  |");
                for (int s = 0; s <= capacity; s++)
                {
                    Console.Write($"{dp[i, s],4}");
                }
                if (i > 0)
                    Console.Write($"   (w={weights[i]}, p={values[i]})");
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}