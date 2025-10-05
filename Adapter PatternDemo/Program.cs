namespace Adapter_PatternDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Adaptee adaptee = new Adaptee();
            ITarget target = new Adapter(adaptee);

            target.Request(); // Outputs: Specific request is called.
        }
    }
}
