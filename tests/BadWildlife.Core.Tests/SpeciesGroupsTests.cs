using Xunit;

namespace BadWildlife.Core.Tests;

public class SpeciesGroupsTests
{
    [Fact]
    public void EveryAnimalIsInExactlyOneGroup()
    {
        var grouped = SpeciesGroups.All.SelectMany(g => g.Presets).Select(s => s.Species);
        Assert.Equal(Species.All.Select(s => s.Species).Order(), grouped.Order());
        Assert.All(SpeciesGroups.All, g => Assert.InRange(g.Presets.Count, 1, 40));
    }
}
