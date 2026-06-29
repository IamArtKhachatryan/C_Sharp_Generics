
namespace Task_4
{
    internal class TopNBuffer<T> where T : IComparable<T>
    {
        private T[] _buffer;
        private int _n;
        internal TopNBuffer(int n)
        {
            _n = n;
            _buffer = new T[_n];
        }
        public void Add(T item)
        {
            for (int i = _n - 1; i >= 0; i--) {
                if (item.CompareTo(_buffer[i]) <= 0)
                    return;
                if (i == _n - 1)
                    _buffer[i] = item;
                else (_buffer[i + 1], _buffer[i]) = (_buffer[i], _buffer[i + 1]);
            }
        }

        public void Print()
        {
            foreach (var item in _buffer)
            {
                Console.WriteLine(item);
            }
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TopNBuffer<int> buffer = new TopNBuffer<int>(3);
            int[] values = { 5, 1, 9, 3, 7, 2 };
            foreach (var v in values)
                buffer.Add(v);
            buffer.Print();
        }
    }
}
