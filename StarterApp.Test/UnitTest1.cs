using StarterApp.Database.Models;
using StarterApp.Database.Data.Repositories;

namespace StarterApp.Test;

public class UnitTest1
{

    [Fact]
    public void Item_TitleCantBeEmpty()
    {
        var football = new Item {Title = "Football"};
        Assert.NotEmpty(football.Title);
    }
    [Fact]
    public void Item_DailyrateIsGreaterThanZero()
    {
        var football = new Item {Dailyrate = 12.00m};
        Assert.True(football.Dailyrate > 0);
    }
}
