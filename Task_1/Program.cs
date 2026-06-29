namespace Task_1;


    internal class Pair<T1, T2>
    {
        internal T1 First { get; set; }
        internal T2 Second { get; set; }

        internal Pair(T1 first, T2 second)
        {
            First = first;
            Second = second;
        }

    internal Pair<T2, T1> SwapSides() => new Pair<T2, T1>(Second, First);

    internal void Print()
        {
            Console.WriteLine($"First: {First}, Second: {Second}");
        }
    }


    internal class Program
    {
    static void Main(string[] args)
        {
            Console.WriteLine("Original Pair:");
            var originalPair = new Pair<string, int>("Hello", 42);
            originalPair.Print();

            Console.WriteLine("Swapped Pair:");
            var swappedPair = originalPair.SwapSides();
            swappedPair.Print();
        }


    }

