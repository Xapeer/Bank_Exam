using Microsoft.AspNetCore.Mvc;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class FeeController : Controller
{
    private IFeeService _service;

    public FeeController(IFeeService service)
    {
        _service = service;
    }
    
    [HttpGet("get-fee")]
    public async Task<IActionResult> CalcFee(DateTime from, DateTime to)
    {
        return Ok(await _service.CalcFee(from, to));
    }
}