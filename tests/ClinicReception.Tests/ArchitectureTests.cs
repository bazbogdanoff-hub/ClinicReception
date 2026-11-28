namespace ClinicReception.Tests;

/// <summary>Домен і прикладний шар не знають про файли, консоль і інфраструктуру.</summary>
public class ArchitectureTests
{
    [Theory]
    [InlineData("Domain", "Core.Application")]
    [InlineData("Domain", "Core.Infrastructure")]
    [InlineData("Domain", "Console.")]
    [InlineData("Domain", "File.")]
    [InlineData("Application", "Core.Infrastructure")]
    [InlineData("Application", "JsonSerializer")]
    [InlineData("Application", "Console.")]
    [InlineData("Application", "File.")]
    public void Layer_Sources_DoNotUseForbidden(string layer, string forbidden)
    {
        string folder = Path.Combine(Sample.Root(), "src", "ClinicReception.Core", layer);

        var guilty = Directory.GetFiles(folder, "*.cs")
            .Where(file => File.ReadAllText(file).Contains(forbidden, StringComparison.Ordinal));

        Assert.Empty(guilty);
    }
}
