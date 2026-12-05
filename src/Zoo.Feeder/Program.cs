using Zoo.Feeder;

(string Animal, double Weight)[] animals = [("otter", 11.0), ("red panda", 5.5), ("zebra", 380.0)];
foreach (var (animal, weight) in animals)
{
    Console.WriteLine($"{animal}: {Feeding.DailyFoodKg(weight):F2} kg/day");
}
