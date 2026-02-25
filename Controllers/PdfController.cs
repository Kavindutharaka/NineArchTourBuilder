using Microsoft.AspNetCore.Mvc;
using NineArchTourBuilder.Models;
using NineArchTourBuilder.Services;

namespace NineArchTourBuilder.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PdfController : ControllerBase
{
    private readonly PdfService _pdfService;

    public PdfController(PdfService pdfService)
    {
        _pdfService = pdfService;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] QuoteRequest request)
    {
        var pdfBytes = await _pdfService.GeneratePdfAsync(request);
        var fileName = $"9Arch_TourPackage_{request.ClientName.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.pdf";
        return File(pdfBytes, "application/pdf", fileName);
    }
}
