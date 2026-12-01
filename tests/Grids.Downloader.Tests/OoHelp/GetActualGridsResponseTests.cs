using OutOfHome.DataProviders.Boards.Grids.Downloader.Entities.Oohelp;
using OutOfHome.DataProviders.Boards.Grids.Downloader.Services;

namespace OutOfHome.DataProviders.Boards.Grids.Downloader.Tests.OoHelp;

public class GetActualGridsResponseTests(ITestOutputHelper output) : TestBase(output)
{
    const string Provider = "OoHelp";
    private readonly OohelpHttpService service = new(HttpClientFactory.Create());

    [Fact]
    public async Task GetActualGrids()
    {
        var grids = await service.GetActualGrids(new GetActualGridsRequest());

        Assert.NotEmpty(grids);
        Assert.Equal(9, grids.Count);

        Log($"{grids.Count} Providers received:");
        foreach (var prov in grids)
        {
            Log($"{prov.Provider.Name} ({prov.BoardsCount}) : {prov.Downloaded}");
        }

        await SaveResponse(grids, "GetActualGridsResponse.json");
    }

    private async Task SaveResponse<TResponse>(TResponse response, string fileName)
    {
        var folder = GetFilesFolder(Provider);
        var file = new FileInfo(Path.Combine(folder, fileName));

        using var stream = file.Create();
        await System.Text.Json.JsonSerializer.SerializeAsync(stream, response, cancellationToken: TestContext.Current.CancellationToken);
    }
}
