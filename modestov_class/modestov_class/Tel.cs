using System;

namespace modestov_class
{
    
    public class Tel
    {
        private int day;
        private double duration;
        private double cost;

        public int Day
        {
            get => day;
            set
            {
                int d = value;
                while (d < 1 || d > 7)
                {
                    Console.Write($"Неверный день ({d}). Введите день недели (1-7): ");
                    var s = Console.ReadLine();
                    if (!int.TryParse(s, out d))
                    {
                        d = 0; 
                    }
                }
                day = d;
            }
        }

        public double Duration
        {
            get => duration;
            set => duration = value;
        }

        public double Cost => cost;

     
        public void CalculateCost(double ratePerMinute)
        {
            if (ratePerMinute < 0) ratePerMinute = 0;
            if (duration < 0) duration = 0;

            double baseCost = duration * ratePerMinute;
           
            if (day == 6 || day == 7)
            {
                cost = baseCost * 0.9; 
            }
            else
            {
                cost = baseCost;
            }
        }
    }
}
