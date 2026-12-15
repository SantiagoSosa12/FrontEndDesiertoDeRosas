using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using BackEnd.Models;


namespace BackEnd.Service;

public class DynamoDbService
{
    private readonly IDynamoDBContext _client;

    public DynamoDbService(IDynamoDBContext client)
    {
        _client = client;
    }

    public async Task<List<OwnService>> GetServicesAsync()
    {
        
        var conditions = new List<ScanCondition>();

        var services = await _client.ScanAsync<OwnService>(
            conditions
        ).GetRemainingAsync();

        return services;
    }
}