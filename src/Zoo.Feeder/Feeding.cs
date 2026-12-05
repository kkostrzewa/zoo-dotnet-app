namespace Zoo.Feeder;

/// <summary>Feeding rules for the zoo.</summary>
public static class Feeding
{
    /// <summary>
    /// Daily food in kilograms. Zookeepers use a flat 3% of body weight,
    /// which is good enough for a demo.
    /// </summary>
    /// <param name="weightKg">Animal weight in kilograms.</param>
    /// <returns>Kilograms of food per day.</returns>
    public static double DailyFoodKg(double weightKg) => weightKg * 0.03;
}
