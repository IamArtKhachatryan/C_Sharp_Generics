namespace Task_2
{
    internal class Program
    {

        static T[] Filter<T>(T[] array, Predicate<T> predicate)
        {
            T[] filtered_array = new T[array.Length];
            int index = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (predicate(array[i]))
                {
                    filtered_array[index++] = array[i];
                }   
            }
            return filtered_array[..index];
        }

        static TOut[] Project<TIn, TOut>(TIn[] array, Func<TIn, TOut> transformer)
        {
            TOut[] projected_array = new TOut[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                projected_array[i] = transformer(array[i]);
            }
            return projected_array;
        }

        static void Main(string[] args)
        {
            Predicate<int> predicate = (item) => item % 2 == 0;
            Func<int, string> transformer = (item) => $"N{item}";
            int[] array = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int[] filtered_array = Filter(array, predicate);
            string[] projected_array = Project(filtered_array, transformer);
            Console.WriteLine("Filtered array:");
            foreach (var item in filtered_array)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine("\nProjected array:");
            foreach (var item in projected_array)
            {
                Console.Write(item + " ");
            }
        }
    }
}
