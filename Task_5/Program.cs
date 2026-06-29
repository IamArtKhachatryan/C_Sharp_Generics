namespace Task_5
{
    internal class Result<T>
    {
        public bool Success { get; init; }
        public T? Value { get; init; }
        public int Attempts { get; init; }
        public Exception? Error { get; init; }

        public void Print()
        {
            Console.WriteLine($"Success: {Success},");
            Console.WriteLine($"Value: {Value},");
            Console.WriteLine($"Attempts: {Attempts}");
            Console.WriteLine($"Error: {Error}");
        }
    }
    internal class Program
    {
        public static Result<T> Execute<T>(Func<T> operation, int maxAttempts, Func<Exception, bool>? shouldRetry = null)
        {
            Exception? lastExp = null;
            int attempts = 0;
            while (attempts < maxAttempts)
            {
                try
                {
                    attempts++;
                    T value = operation();
                    return new Result<T>
                    {
                        Success = true,
                        Value = value,
                        Attempts = attempts
                    };
                }
                catch (Exception e)
                {
                        lastExp = e;
                        bool tryAgain = shouldRetry == null || shouldRetry(e);
                        if (!tryAgain) break;
                }
            }
            return new Result<T>
            {
                Success = false,
                Attempts = attempts,
                Error = lastExp
            };
        }
        static void Main(string[] args)
        {
            int i = 0;
            if (int.TryParse(Console.ReadLine(), out int n))
            {
                Result<int> result = Execute<int>(
                                         operation: () =>
                                         {
                                             i++;
                                             if (i < 4) throw new ArgumentException($"Count is {i}");
                                             return i;
                                         },
                n,
                (ex) => ex is ArgumentException
                );
                result.Print();
            }
            else
            {
                Console.WriteLine("Invalid input");
            }
        }
    }
}

