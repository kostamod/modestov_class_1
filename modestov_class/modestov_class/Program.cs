using System;
using modestov_class;


//Console.WriteLine("Расчет стоимости телефонного разговора");

//Console.Write("Введите день недели (1-7): ");
//var dayInput = Console.ReadLine();
//int day = 0;
//int.TryParse(dayInput, out day);

//Console.Write("Введите длительность разговора (в минутах): ");
//var durationInput = Console.ReadLine();
//double duration = 0;
//double.TryParse(durationInput, out duration);

//Console.Write("Введите тариф (цена за минуту): ");
//var rateInput = Console.ReadLine();
//double rate = 0;
//double.TryParse(rateInput, out rate);

//var call = new Tel();
//call.Day = day; 
//call.Duration = duration;
//call.CalculateCost(rate);

//Console.WriteLine($"День: {call.Day}, Длительность: {call.Duration} мин, Стоимость: {call.Cost:F2}");

// --- Задание 3 ---
Console.WriteLine();
Console.WriteLine("Задание 3: производитель/наблюдатель квадратов");
var producer = new SquareProducer();
var watcher = new SquareWatcher();
producer.SquareComputed += (s, square) => watcher.OnSquareComputed(s, square);
producer.Run();
