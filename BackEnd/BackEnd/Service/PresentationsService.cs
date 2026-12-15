using Amazon.DynamoDBv2.DataModel;
using BackEnd.Models;

namespace BackEnd.Service;

public class PresentationsService
{
    private readonly IDynamoDBContext _client;
    
    public PresentationsService(IDynamoDBContext client)
    {
        _client = client;
    }

    public async Task<List<Presentation>> GetPresentations()
    {
        var conditions = new List<ScanCondition>();

        var presentations = await _client.ScanAsync<Presentation>(
            conditions
        ).GetRemainingAsync();

        return presentations;
    }
}