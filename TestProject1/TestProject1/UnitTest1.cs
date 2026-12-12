using ClarkVoterPortal.Models.Voters;
using ClarkVoterPortal.Services;
using Microsoft.EntityFrameworkCore;

namespace TestProject1;

public class ReportServiceTests
{
    private static VotersDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<VotersDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VotersDbContext(options);
    }

    [Fact]
    public async Task GetTurnout_CountsEachVoteType()
    {
        // Arrange
        using var db = CreateDb();
        db.VoteHistories.AddRange(
            new VoteHistory { RegistrationNum = "1", ElectionCode = "24G", VoteType = "M" },
            new VoteHistory { RegistrationNum = "2", ElectionCode = "24G", VoteType = "E" },
            new VoteHistory { RegistrationNum = "3", ElectionCode = "24G", VoteType = "P" },
            new VoteHistory { RegistrationNum = "1", ElectionCode = "22G", VoteType = "M" });
        await db.SaveChangesAsync();
        var service = new ReportService(db);

        // Act
        var rows = await service.GetTurnoutAsync();

        // Assert
        var row = rows.Single(r => r.ElectionCode == "24G");
        Assert.Equal(3, row.Voted);
        Assert.Equal(1, row.Mail);
        Assert.Equal(1, row.Early);
        Assert.Equal(1, row.InPerson);
        Assert.Equal(2024, row.Year);
        Assert.Equal("General", row.ElectionType);
    }

    [Fact]
    public async Task GetTurnout_NewestElectionComesFirst()
    {
        using var db = CreateDb();
        db.VoteHistories.AddRange(
            new VoteHistory { RegistrationNum = "1", ElectionCode = "18G", VoteType = "M" },
            new VoteHistory { RegistrationNum = "1", ElectionCode = "24G", VoteType = "M" });
        await db.SaveChangesAsync();

        var rows = await new ReportService(db).GetTurnoutAsync();

        Assert.Equal("24G", rows.First().ElectionCode);
    }

    [Theory]
    [InlineData("24P", "Primary")]
    [InlineData("22G", "General")]
    [InlineData("23HS", "Special/Other")]
    public async Task GetTurnout_LabelsElectionType(string code, string expectedType)
    {
        using var db = CreateDb();
        db.VoteHistories.Add(new VoteHistory { RegistrationNum = "1", ElectionCode = code, VoteType = "M" });
        await db.SaveChangesAsync();

        var rows = await new ReportService(db).GetTurnoutAsync();

        Assert.Equal(expectedType, rows.Single().ElectionType);
    }
}