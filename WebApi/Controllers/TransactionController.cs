using Microsoft.AspNetCore.Mvc;
using WebApi.Data.Models;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class TransactionController : Controller
{
    private ITransactionService _service;

    public TransactionController(ITransactionService service)
    {
        _service = service;
    }
    
    [HttpPost("create")]
    public async Task<IActionResult> Create(TransactionDto transactionDto)
    {
        return Ok(await _service.Create(transactionDto));
    }
    
    [HttpGet("get-filtered")]
    public async Task<IActionResult> GetFiltered([FromQuery]int? customerId, DateTime? dateFrom, DateTime? dateTo, decimal? min,
        decimal? max, string? status)
    {
        var result = _service.GetFiltered(customerId, dateFrom, dateTo, min, max, status);
        if (result != null)
        {
            return Ok(result);
        }

        return NotFound();
    }
    
    [HttpGet("get-sus")]
    public async Task<IActionResult> GetSus()
    {
        return Ok(_service.GetSus());
    }
}