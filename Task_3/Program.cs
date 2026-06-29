namespace Task_3
{
    interface IInitializable
    {
        void Initialize();
        bool IsInitialized { get; }
    }

    class MyClass : IInitializable
    {
        public bool IsInitialized { get; private set; }
        public void Initialize()
        {
            IsInitialized = true;
        }
    }
    internal class Program
    {
        internal static T Create<T>() where T : IInitializable, new()
        {
            T instance = new T();
            instance.Initialize();
            return instance;
        }
        static void Main(string[] args)
        {
            Console.WriteLine(Create<MyClass>().IsInitialized);
        }
    }
}
