//Лабораторная работа №11.2
// Linq to Object.
// Вариант 13.23
Random rand = new Random();
List<Car> cars = new List<Car>();
for (int i = 1; i <= 30; i++)
{
    cars.Add(new Car(rand.Next(60, 160), rand.Next(300000, 2000000)));
}
decimal totalSum = cars
    .Where(c => c.HorsePower > 100)
    .Sum(c => c.Price);
Console.WriteLine("Список авто у которых больше 100 л.с.:");
foreach (var car in cars.Where(c => c.HorsePower > 100))
{
    Console.WriteLine($"{car.HorsePower} л.с. — {car.Price} руб.");
}
Console.WriteLine($"Общая стоимость автомобилей с мощностью более 100 л.с.: {totalSum} руб.");
record Car(int HorsePower, decimal Price);
