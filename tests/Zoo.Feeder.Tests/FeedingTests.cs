namespace Zoo.Feeder.Tests;

public class FeedingTests
{
    [Fact]
    public void ZebraEatsMoreThanOtter() =>
        Assert.True(Feeding.DailyFoodKg(380.0) > Feeding.DailyFoodKg(11.0));
}
