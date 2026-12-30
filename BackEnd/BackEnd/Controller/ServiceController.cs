using Amazon.DynamoDBv2.DataModel;
using BackEnd.Service;
using Microsoft.AspNetCore.Mvc;
namespace BackEnd.Controller;

[ApiController]
[Route("api/services")]
public class ServiceController: ControllerBase
{
    private readonly DynamoDbService _dynamoDbService;

    public ServiceController(DynamoDbService dynamoDbService)
    {
        _dynamoDbService = dynamoDbService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetServices()
    {
        var services = await _dynamoDbService.GetServicesAsync();
        Response.Headers.Append("X-App-Version", "v2");
        return Ok(services);
    }
}