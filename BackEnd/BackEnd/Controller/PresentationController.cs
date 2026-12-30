using Amazon.DynamoDBv2.DataModel;
using BackEnd.Service;
using Microsoft.AspNetCore.Mvc;

namespace BackEnd.Controller;

[ApiController]
[Route("api/presentations")]
public class PresentationController: ControllerBase
{
    private readonly PresentationsService _presentationsService;

    public PresentationController(PresentationsService presentationsService)
    {
        _presentationsService = presentationsService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPresentations()
    {
        var presentations = await _presentationsService.GetPresentations();
        Response.Headers.Append("X-App-Version", "v2");
        return Ok(presentations);
    }
}