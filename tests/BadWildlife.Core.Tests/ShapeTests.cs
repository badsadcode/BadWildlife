using System.Numerics;
using Xunit;

namespace BadWildlife.Core.Tests;

public class ShapeTests
{
    public static TheoryData<string> SpeciesNames => [.. Species.All.Select(s => s.Species)];

    /// <summary>The flesh must be a closed surface except along the mirror plane: a hole means the sampling grid cut something off.</summary>
    [Theory, MemberData(nameof(SpeciesNames))]
    public void DenseSurfaceIsOpenOnlyAtTheMirror(string species)
    {
        for (ulong seed = 1; seed <= 4; seed++)
        {
            var recipe = Species.Get(species);
            (recipe.Seed, recipe.Individuality) = (seed, seed == 1 ? 0.35f : 1);
            var anatomy = new Anatomy(AnimalParameters.Individual(recipe));
            var (vertices, triangles) = Polygonizer.Build(Flesh.Build(anatomy), Animal.CellOf(anatomy));
            Assert.NotEmpty(triangles);
            Assert.DoesNotContain(OpenEdges(triangles), e => vertices[e.A].X > 1e-5f || vertices[e.B].X > 1e-5f);
        }
    }

    internal static IEnumerable<(int A, int B)> OpenEdges(IReadOnlyList<int> triangles)
    {
        var edges = new Dictionary<(int, int), int>();
        for (int i = 0; i < triangles.Count; i++)
        {
            int a = triangles[i], b = triangles[i % 3 == 2 ? i - 2 : i + 1];
            var key = (Math.Min(a, b), Math.Max(a, b));
            edges[key] = edges.GetValueOrDefault(key) + (a < b ? 1 : -1); // consistent winding cancels out
        }
        return edges.Where(e => e.Value != 0).Select(e => e.Key);
    }
}
