using hellowrld2.Services;
using hellowrld2.Services._2block_sort;
using Microsoft.AspNetCore.Mvc;

namespace hellowrld2.Controllers.Block2_sort_controllers.EventController;

[ApiController]
[Route("api/[controller]")]
public class EventController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet("sort")]
    public async Task<ActionResult> GetEvents([FromQuery] List<string> sort)

    {
      var result = await  _eventService.GetSortedEvents(sort);
        return Ok(result);
    }

    
    
    [HttpGet("pagination")]
    public async Task<ActionResult> GetEventsPagination([FromQuery] int page = 1, int per_page = 10)
    {
        var result = await _eventService.GetPaginationEvents(page, per_page);
        
        return Ok(result);
    }
    
    [HttpGet("filtration")]
    public async Task<ActionResult> GetFilteredEvents( [FromQuery] string? genre, int? min_price, int? max_price, DateTime? from,
        DateTime? to, string? name)
    {
        var result = await _eventService.GetFilteredEvents(genre, min_price, max_price, from, to, name);
        
        return Ok(result);
    }

    [HttpGet("SPF")]
    public async Task<ActionResult> GetSPFEvents ([FromQuery] string? genre, string? sort, int page, int per_page,
        DateTime? from,
        DateTime? to)
    {
        var result = await _eventService.GetSPFEvents(genre, sort, page, per_page, from, to);

        return Ok(result);
    }
}