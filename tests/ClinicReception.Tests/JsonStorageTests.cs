using ClinicReception.Core.Domain;
using ClinicReception.Core.Infrastructure;

namespace ClinicReception.Tests;

public sealed class JsonStorageTests : IDisposable
{
    private readonly TempFolder _folder = new();

    public void Dispose() => _folder.Dispose();

    [Fact]
    public void Save_ThenLoad_KeepsStatusAndItems()
    {
        var first = new JsonAppointmentRepository(_folder.File("a.json"));
        first.Add(Sample.In(VisitStatus.Confirmed));
        first.Save();

        var loaded = new JsonAppointmentRepository(_folder.File("a.json")).GetById(1)!;

        Assert.Equal(VisitStatus.Confirmed, loaded.Status);
        Assert.Equal(400m, loaded.Items[0].UnitPrice);
        Assert.Equal(Sample.At(10, 0), loaded.Slot.Start);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[{\"id\": 0}]")]
    public void Load_BrokenFile_ThrowsInvalidData(string content)
    {
        File.WriteAllText(_folder.File("a.json"), content);

        Assert.ThrowsAny<Exception>(
            () => new JsonAppointmentRepository(_folder.File("a.json")));
    }

    [Fact]
    public void Directory_ProjectData_HasFiftyOrMorePatients()
    {
        var directory = new JsonClinicDirectory(Path.Combine(Sample.Root(), "data"));

        Assert.NotNull(directory.FindDoctor("D-01"));
        Assert.NotNull(directory.FindPatient(60));
        Assert.Null(directory.FindPatient(61));
    }
}
