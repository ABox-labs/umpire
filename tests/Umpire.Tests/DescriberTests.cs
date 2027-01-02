using ABox.Umpire.Documentation.Describe;
using ABox.Umpire.Plugins.Settings;

namespace ABox.Umpire.Tests;

public sealed class DescriberTests
{
    [TestCase("appdata")]
    [TestCase("chains")]
    [TestCase("contents")]
    [TestCase("exact")]
    [TestCase("generics")]
    [TestCase("inheritance")]
    [TestCase("levels")]
    [TestCase("messages")]
    [TestCase("nesting")]
    [TestCase("separate")]
    public async Task Describe_matches_expected_document(string name)
    {
        string folder = TestApp.Path(name);

        string document = await new Describer().Describe(folder);

        Assert.That(document.Split('\n'), Is.EqualTo(File.ReadAllLines(Path.Combine(folder, "document.md"))));
    }

    [Test]
    public void Describe_stops_without_umpireconfig()
    {
        Assert.That(async () => await new Describer().Describe(Path.GetTempPath()), Throws.TypeOf<SettingsException>());
    }
}
