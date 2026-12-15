using Xunit;
using oop_kurs.Models;

namespace oop_kurs.Tests;

public class ResourceTests
{
    [Fact]
    public void Constructor_NegativeAmount_Throws()
    {
        Assert.Throws<DomainException>(() =>
        {
            _ = new Resource(ResourceType.Gold, -1);
        });
    }

    [Fact]
    public void Increase_AddsAmount()
    {
        var resource = new Resource(ResourceType.Wood, 10);

        resource.Increase(5);

        Assert.Equal(15, resource.Amount);
    }

    [Fact]
    public void Decrease_WithinAvailable_Subtracts()
    {
        var resource = new Resource(ResourceType.Stone, 10);

        resource.Decrease(4);

        Assert.Equal(6, resource.Amount);
    }

    [Fact]
    public void Decrease_MoreThanAvailable_Throws()
    {
        var resource = new Resource(ResourceType.Gold, 5);

        Assert.Throws<DomainException>(() => resource.Decrease(10));
    }
}