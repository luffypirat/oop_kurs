using Xunit;
using oop_kurs.Models;

namespace oop_kurs.Tests;

public class MissionTests
{
    private static Mission CreateMission() =>
        new Mission("Тест", "Описание", 5, new Resource(ResourceType.Gold, 100));

    [Fact]
    public void NewMission_StatusIsAvailable()
    {
        var mission = CreateMission();

        Assert.Equal(MissionStatus.Available, mission.Status);
    }

    [Fact]
    public void Start_FromAvailable_BecomesActive()
    {
        var mission = CreateMission();

        mission.Start();

        Assert.Equal(MissionStatus.Active, mission.Status);
    }

    [Fact]
    public void Complete_WithoutStart_Throws()
    {
        var mission = CreateMission();

        Assert.Throws<DomainException>(() => mission.Complete());
    }

    [Fact]
    public void Complete_AfterStart_Succeeds()
    {
        var mission = CreateMission();

        mission.Start();
        mission.Complete();

        Assert.Equal(MissionStatus.Completed, mission.Status);
    }

    [Fact]
    public void Assign_SameMemberTwice_Throws()
    {
        var mission = CreateMission();
        var id = Guid.NewGuid();

        mission.Assign(id);

        Assert.Throws<DomainException>(() => mission.Assign(id));
    }
}