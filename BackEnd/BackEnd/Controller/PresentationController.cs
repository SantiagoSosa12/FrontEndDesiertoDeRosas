using Amazon.DynamoDBv2.DataModel;
using BackEnd.Service;
using Microsoft.AspNetCore.Mvc;

namespace BackEnd.Controller;

[ApiController]
[Route("api/[controller]")]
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
        return Ok(presentations);
    }
}