using System;
using System.Threading;

namespace modestov_class
{
   
    public class SquareProducer
    {
        public event EventHandler<int> SquareComputed;

        public void Run()
        {
            for (int i = 1; i <= 10; i++)
            {
                int square = i * i;
                Console.WriteLine($"Producer: {i}^2 = {square}");
                SquareComputed?.Invoke(this, square);
                Thread.Sleep(100);
            }
        }
    }

   
    public class SquareWatcher
    {
        private bool notified = false;

        public void OnSquareComputed(object sender, int square)
        {
            if (!notified && square > 25)
            {
                Console.WriteLine("Квадрат числа больше 25!");
                notified = true;
            }
        }
    }
}
