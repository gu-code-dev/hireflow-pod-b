using HireFlow.Infrastructure.Importers;

namespace HireFlow.Infrastructure.Tests;

public class DataGenImporterTests
{
    private static string GetFeedPath(string fileName)
    {
        return Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "..", "..", "..", "..", "..",
                "data", "sample-feeds", fileName));
    }

    [Fact]
    public void GreenhouseImporter_ShouldImportThreeOpenings()
    {
        var importer = new GreenhouseImporter();

        var openings = importer.Import(
            GetFeedPath("greenhouse.json"));

        Assert.Equal(3, openings.Count);
        Assert.Equal("Greenhouse", openings[0].Source);
        Assert.Equal("Junior Software Engineer", openings[0].Title);
    }

    [Fact]
    public void LeverImporter_ShouldImportThreeOpenings()
    {
        var importer = new LeverImporter();

        var openings = importer.Import(
            GetFeedPath("lever.json"));

        Assert.Equal(3, openings.Count);
        Assert.Equal("Lever", openings[0].Source);
        Assert.Equal("Backend Developer", openings[0].Title);
    }
}