using NineArchTourBuilder.Models;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace NineArchTourBuilder.Services;

public class PdfService
{
    private readonly IWebHostEnvironment _env;
    private readonly SeedDataService _seedData;

    public PdfService(IWebHostEnvironment env, SeedDataService seedData)
    {
        _env = env;
        _seedData = seedData;
    }

    public async Task<byte[]> GeneratePdfAsync(QuoteRequest request)
    {
        var backgroundPath = Path.Combine(_env.WebRootPath, "assets", "background.png");
        var backgroundBase64 = Convert.ToBase64String(await File.ReadAllBytesAsync(backgroundPath));
        var backgroundDataUri = $"data:image/png;base64,{backgroundBase64}";

        var vehicle = _seedData.GetVehicles().FirstOrDefault(v => v.Id == request.SelectedVehicleId);
        var html = BuildHtml(request, vehicle, backgroundDataUri);

        var browserFetcher = new BrowserFetcher();
        await browserFetcher.DownloadAsync();

        await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions
        {
            Headless = true,
            Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
        });

        await using var page = await browser.NewPageAsync();
        await page.SetContentAsync(html, new NavigationOptions
        {
            WaitUntil = new[] { WaitUntilNavigation.Networkidle0 },
            Timeout = 60000
        });

        var pdfBytes = await page.PdfDataAsync(new PdfOptions
        {
            Format = PaperFormat.A4,
            PrintBackground = true,
            MarginOptions = new MarginOptions
            {
                Top = "0mm",
                Bottom = "0mm",
                Left = "0mm",
                Right = "0mm"
            }
        });

        return pdfBytes;
    }

    private string BuildHtml(QuoteRequest request, Vehicle? vehicle, string backgroundDataUri)
    {
        var daysHtml = BuildDaysHtml(request.Days);
        var inclusionsHtml = string.Join("\n", request.Inclusions.Select(i => $"<li>{i}</li>"));
        var exclusionsHtml = string.Join("\n", request.Exclusions.Select(e => $"<li>{e}</li>"));

        var vehicleHtml = vehicle != null ? $@"
            <div class='vehicle-section'>
                <h2>Vehicle Details</h2>
                <table class='vehicle-table'>
                    <tr><td class='label'>Model:</td><td>{vehicle.Model}</td></tr>
                    <tr><td class='label'>Maximum Seating Capacity:</td><td>{vehicle.Capacity}</td></tr>
                    <tr><td class='label'>Luggage Space:</td><td>{vehicle.LuggageSpace}</td></tr>
                    <tr><td class='label'>AC Status:</td><td>{vehicle.AcStatus}</td></tr>
                </table>
            </div>" : "";

        var nightsLabel = request.NumberOfNights > 0
            ? $"{request.NumberOfNights} Nights / {request.NumberOfNights + 1} Days"
            : $"{request.Days.Count - 1} Nights / {request.Days.Count} Days";

        var routeSummary = string.Join(" \u2192 ",
            request.Days
                .Where(d => !string.IsNullOrEmpty(d.HotelLocation))
                .Select(d => d.HotelLocation)
                .Distinct());

        return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <style>
        @import url('https://fonts.googleapis.com/css2?family=Open+Sans:wght@300;400;600;700&display=swap');

        * {{
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }}

        body {{
            font-family: 'Open Sans', 'Segoe UI', sans-serif;
            color: #333;
            font-size: 11pt;
            line-height: 1.5;
        }}

        .page {{
            width: 210mm;
            min-height: 297mm;
            position: relative;
            page-break-after: always;
            overflow: hidden;
        }}

        .page-bg {{
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            z-index: 0;
            background-image: url('{backgroundDataUri}');
            background-size: cover;
            background-position: center;
            background-repeat: no-repeat;
        }}

        .page-content {{
            position: relative;
            z-index: 1;
            padding: 110px 50px 130px 50px;
            min-height: 297mm;
        }}

        /* ===== COVER PAGE ===== */
        .cover-content {{
            position: relative;
            z-index: 1;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            min-height: 297mm;
            text-align: center;
            padding: 120px 60px 140px 60px;
        }}

        .cover-content .tour-badge {{
            background: linear-gradient(135deg, #0066cc, #004499);
            color: white;
            padding: 8px 30px;
            border-radius: 25px;
            font-size: 10pt;
            font-weight: 600;
            letter-spacing: 2px;
            text-transform: uppercase;
            margin-bottom: 30px;
        }}

        .cover-content h1 {{
            font-size: 28pt;
            font-weight: 700;
            color: #0a1628;
            margin-bottom: 8px;
            line-height: 1.2;
        }}

        .cover-content .subtitle {{
            font-size: 14pt;
            color: #0066cc;
            font-weight: 600;
            margin-bottom: 25px;
        }}

        .cover-content .route-text {{
            font-size: 11pt;
            color: #555;
            margin-bottom: 30px;
        }}

        .cover-divider {{
            width: 80px;
            height: 3px;
            background: linear-gradient(90deg, #0066cc, #00aaff);
            margin: 0 auto 30px;
            border-radius: 2px;
        }}

        .cover-details {{
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            gap: 20px;
            margin-top: 10px;
        }}

        .cover-detail-item {{
            background: #f0f7ff;
            border: 1px solid #d0e3f7;
            border-radius: 10px;
            padding: 14px 22px;
            min-width: 140px;
            text-align: center;
        }}

        .cover-detail-item .detail-label {{
            font-size: 8pt;
            color: #777;
            text-transform: uppercase;
            letter-spacing: 1px;
            font-weight: 600;
        }}

        .cover-detail-item .detail-value {{
            font-size: 11pt;
            color: #0a1628;
            font-weight: 700;
            margin-top: 4px;
        }}

        .cover-client {{
            margin-top: 35px;
            font-size: 12pt;
            color: #333;
        }}

        .cover-client strong {{
            color: #0066cc;
        }}

        /* ===== ITINERARY PAGES ===== */
        .day-block {{
            margin-bottom: 30px;
            page-break-inside: avoid;
        }}

        .day-header {{
            background: linear-gradient(135deg, #0066cc, #004499);
            color: white;
            padding: 10px 20px;
            border-radius: 8px 8px 0 0;
            font-size: 13pt;
            font-weight: 700;
        }}

        .day-body {{
            display: flex;
            gap: 20px;
            border: 1px solid #e0e0e0;
            border-top: none;
            border-radius: 0 0 8px 8px;
            padding: 18px;
            background: rgba(255,255,255,0.85);
        }}

        .day-image {{
            flex: 0 0 200px;
            height: 150px;
            border-radius: 8px;
            overflow: hidden;
        }}

        .day-image img {{
            width: 100%;
            height: 100%;
            object-fit: cover;
        }}

        .day-text {{
            flex: 1;
        }}

        .day-text ul {{
            list-style: none;
            padding: 0;
            margin: 0 0 10px 0;
        }}

        .day-text ul li {{
            padding: 2px 0 2px 18px;
            position: relative;
            font-size: 9.5pt;
            line-height: 1.6;
        }}

        .day-text ul li::before {{
            content: '\2022';
            position: absolute;
            left: 0;
            color: #0066cc;
            font-weight: bold;
            font-size: 12pt;
            line-height: 1.3;
        }}

        .day-text ul li.sub-item {{
            padding-left: 34px;
        }}

        .day-text ul li.sub-item::before {{
            left: 16px;
            content: '\25E6';
            font-size: 10pt;
        }}

        .day-highlights {{
            font-size: 9pt;
            color: #0066cc;
            font-weight: 600;
            margin-top: 6px;
        }}

        .day-meals {{
            font-size: 9pt;
            color: #666;
            margin-top: 4px;
        }}

        .day-hotel {{
            margin-top: 8px;
            padding: 8px 12px;
            background: #f5f9ff;
            border-left: 3px solid #0066cc;
            border-radius: 4px;
            font-size: 9pt;
        }}

        .day-hotel strong {{
            color: #0a1628;
        }}

        .day-hotel .star {{
            color: #f5a623;
        }}

        /* ===== ACCOMMODATION PAGE ===== */
        .accommodation-title {{
            font-size: 16pt;
            font-weight: 700;
            color: #0a1628;
            margin-bottom: 20px;
            text-align: center;
        }}

        .hotel-card {{
            display: flex;
            gap: 18px;
            margin-bottom: 22px;
            border: 1px solid #e0e0e0;
            border-radius: 10px;
            overflow: hidden;
            background: rgba(255,255,255,0.9);
            page-break-inside: avoid;
        }}

        .hotel-card-image {{
            flex: 0 0 180px;
            min-height: 130px;
        }}

        .hotel-card-image img {{
            width: 100%;
            height: 100%;
            object-fit: cover;
        }}

        .hotel-card-info {{
            flex: 1;
            padding: 14px 16px 14px 0;
        }}

        .hotel-card-info h3 {{
            font-size: 11pt;
            color: #0a1628;
            margin-bottom: 2px;
        }}

        .hotel-card-info .hotel-meta {{
            font-size: 8.5pt;
            color: #777;
            margin-bottom: 6px;
        }}

        .hotel-card-info .hotel-meta .star {{
            color: #f5a623;
        }}

        .hotel-card-info p {{
            font-size: 9pt;
            color: #555;
            line-height: 1.5;
        }}

        /* ===== LAST PAGE: COST + VEHICLE + INCLUSIONS ===== */
        .vehicle-section {{
            margin-bottom: 25px;
        }}

        .vehicle-section h2,
        .inclusions-section h2 {{
            font-size: 14pt;
            color: #0a1628;
            margin-bottom: 12px;
            padding-bottom: 6px;
            border-bottom: 2px solid #0066cc;
        }}

        .vehicle-table {{
            width: 100%;
            border-collapse: collapse;
            background: rgba(255,255,255,0.9);
            border-radius: 8px;
            overflow: hidden;
        }}

        .vehicle-table td {{
            padding: 8px 14px;
            font-size: 10pt;
            border-bottom: 1px solid #eee;
        }}

        .vehicle-table td.label {{
            font-weight: 600;
            color: #333;
            width: 220px;
        }}

        .inclusions-section {{
            margin-bottom: 25px;
        }}

        .two-col {{
            display: flex;
            gap: 30px;
        }}

        .two-col > div {{
            flex: 1;
        }}

        .two-col h3 {{
            font-size: 11pt;
            color: #0066cc;
            margin-bottom: 8px;
        }}

        .two-col ul {{
            list-style: none;
            padding: 0;
        }}

        .two-col ul li {{
            padding: 3px 0 3px 18px;
            position: relative;
            font-size: 9.5pt;
            line-height: 1.6;
        }}

        .inclusions-list li::before {{
            content: '\2713';
            position: absolute;
            left: 0;
            color: #28a745;
            font-weight: bold;
        }}

        .exclusions-list li::before {{
            content: '\2717';
            position: absolute;
            left: 0;
            color: #dc3545;
            font-weight: bold;
        }}

        .cost-banner {{
            background: linear-gradient(135deg, #0066cc, #004499);
            color: white;
            padding: 18px 30px;
            border-radius: 10px;
            text-align: center;
            margin-top: 25px;
        }}

        .cost-banner .cost-label {{
            font-size: 10pt;
            font-weight: 400;
            opacity: 0.9;
        }}

        .cost-banner .cost-value {{
            font-size: 24pt;
            font-weight: 700;
            margin-top: 4px;
        }}

        .footer-note {{
            margin-top: 25px;
            text-align: center;
            font-size: 8pt;
            color: #999;
        }}

        @media print {{
            .page {{
                page-break-after: always;
            }}
        }}
    </style>
</head>
<body>

    <!-- PAGE 1: COVER -->
    <div class='page'>
        <div class='page-bg'></div>
        <div class='cover-content'>
            <div class='tour-badge'>Personalized Luxury Tour</div>
            <h1>Sri Lanka Tour Itinerary</h1>
            <div class='subtitle'>{EscapeHtml(request.TourTitle)}</div>
            <div class='cover-divider'></div>
            <div class='route-text'>Route: {EscapeHtml(routeSummary)}</div>

            <div class='cover-details'>
                <div class='cover-detail-item'>
                    <div class='detail-label'>Duration</div>
                    <div class='detail-value'>{nightsLabel}</div>
                </div>
                <div class='cover-detail-item'>
                    <div class='detail-label'>Hotel Category</div>
                    <div class='detail-value'>{EscapeHtml(request.HotelCategory)}</div>
                </div>
                <div class='cover-detail-item'>
                    <div class='detail-label'>Meal Plan</div>
                    <div class='detail-value'>{EscapeHtml(request.MealPlan)}</div>
                </div>
                <div class='cover-detail-item'>
                    <div class='detail-label'>Arrival</div>
                    <div class='detail-value'>{EscapeHtml(request.ArrivalDate)}</div>
                </div>
            </div>

            <div class='cover-client'>
                Prepared for <strong>{EscapeHtml(request.ClientName)}</strong>
            </div>
        </div>
    </div>

    <!-- PAGES 2+: ITINERARY -->
    {daysHtml}

    <!-- ACCOMMODATION DETAILS PAGE -->
    {BuildAccommodationPage(request.Days, backgroundDataUri)}

    <!-- LAST PAGE: COST, VEHICLE, INCLUSIONS -->
    <div class='page'>
        <div class='page-bg'></div>
        <div class='page-content'>
            {vehicleHtml}

            <div class='inclusions-section'>
                <h2>Tour Package Details</h2>
                <div class='two-col'>
                    <div>
                        <h3>Inclusions</h3>
                        <ul class='inclusions-list'>
                            {inclusionsHtml}
                        </ul>
                    </div>
                    <div>
                        <h3>Exclusions</h3>
                        <ul class='exclusions-list'>
                            {exclusionsHtml}
                        </ul>
                    </div>
                </div>
            </div>

            {(request.TotalCost > 0 ? $@"
            <div class='cost-banner'>
                <div class='cost-label'>Total Tour Cost</div>
                <div class='cost-value'>{request.CurrencyCode} {request.TotalCost:N2}</div>
            </div>" : "")}

            <div class='footer-note'>
                This quotation is valid for 7 days from the date of issue.<br/>
                9 Arch Travels &mdash; Your Gateway to Sri Lanka
            </div>
        </div>
    </div>

</body>
</html>";
    }

    private string BuildDaysHtml(List<DayPlan> days)
    {
        if (days.Count == 0) return "";

        var pages = new List<string>();
        var currentPageDays = new List<string>();
        int daysOnPage = 0;

        foreach (var day in days)
        {
            var descriptionItems = day.ItineraryDescription
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line =>
                {
                    var text = line.TrimStart('-', ' ', '\u2022');
                    var isSubItem = line.StartsWith("  ") || line.StartsWith("\t");
                    var cssClass = isSubItem ? " class='sub-item'" : "";
                    return $"<li{cssClass}>{EscapeHtml(text.Trim())}</li>";
                });

            var hotelHtml = !string.IsNullOrEmpty(day.HotelName) && day.HotelName != "N/A"
                ? $@"<div class='day-hotel'>
                        <strong>Overnight:</strong> {EscapeHtml(day.HotelName)}
                        {(!string.IsNullOrEmpty(day.HotelStarRating) ? $"<span class='star'> \u2605 {EscapeHtml(day.HotelStarRating)}</span>" : "")}
                        {(!string.IsNullOrEmpty(day.HotelLocation) ? $" &mdash; {EscapeHtml(day.HotelLocation)}" : "")}
                    </div>"
                : "";

            var dayBlock = $@"
                <div class='day-block'>
                    <div class='day-header'>Day {day.DayNumber} &mdash; {EscapeHtml(GetDayTitle(day))}</div>
                    <div class='day-body'>
                        {(!string.IsNullOrEmpty(day.ItineraryImageUrl) ? $@"
                        <div class='day-image'>
                            <img src='{day.ItineraryImageUrl}' alt='Day {day.DayNumber}' />
                        </div>" : "")}
                        <div class='day-text'>
                            <ul>{string.Join("\n", descriptionItems)}</ul>
                            {(!string.IsNullOrEmpty(day.Highlights) ? $"<div class='day-highlights'>Highlights: {EscapeHtml(day.Highlights)}</div>" : "")}
                            <div class='day-meals'>Meals: {EscapeHtml(day.Meals)}</div>
                            {hotelHtml}
                        </div>
                    </div>
                </div>";

            currentPageDays.Add(dayBlock);
            daysOnPage++;

            if (daysOnPage >= 2)
            {
                pages.Add(WrapInPage(string.Join("\n", currentPageDays)));
                currentPageDays.Clear();
                daysOnPage = 0;
            }
        }

        if (currentPageDays.Count > 0)
        {
            pages.Add(WrapInPage(string.Join("\n", currentPageDays)));
        }

        return string.Join("\n", pages);
    }

    private string WrapInPage(string content, string bgDataUri = "")
    {
        return $@"
            <div class='page'>
                <div class='page-bg'></div>
                <div class='page-content'>
                    {content}
                </div>
            </div>";
    }

    private string BuildAccommodationPage(List<DayPlan> days, string backgroundDataUri)
    {
        var hotelDays = days.Where(d => !string.IsNullOrEmpty(d.HotelName) && d.HotelName != "N/A").ToList();
        if (hotelDays.Count == 0) return "";

        var cards = hotelDays.Select(d => $@"
            <div class='hotel-card'>
                {(!string.IsNullOrEmpty(d.HotelImageUrl) ? $@"
                <div class='hotel-card-image'>
                    <img src='{d.HotelImageUrl}' alt='{EscapeHtml(d.HotelName)}' />
                </div>" : "")}
                <div class='hotel-card-info'>
                    <h3>Day {d.DayNumber} | {EscapeHtml(d.HotelLocation)} &mdash; {EscapeHtml(d.HotelName)}</h3>
                    <div class='hotel-meta'>
                        <span class='star'>\u2605</span> {EscapeHtml(d.HotelStarRating)}
                    </div>
                    <p>{EscapeHtml(d.HotelDescription)}</p>
                </div>
            </div>").ToList();

        // Split accommodation cards across pages if needed (3 per page)
        var pages = new List<string>();
        for (int i = 0; i < cards.Count; i += 3)
        {
            var batch = cards.Skip(i).Take(3);
            var pageContent = $@"
                <h2 class='accommodation-title'>Accommodation Details{(i > 0 ? " (Continued)" : "")}</h2>
                {string.Join("\n", batch)}";
            pages.Add($@"
                <div class='page'>
                    <div class='page-bg'></div>
                    <div class='page-content'>
                        {pageContent}
                    </div>
                </div>");
        }

        return string.Join("\n", pages);
    }

    private static string GetDayTitle(DayPlan day)
    {
        if (!string.IsNullOrEmpty(day.HotelLocation))
            return day.HotelLocation;
        return $"Day {day.DayNumber}";
    }

    private static string EscapeHtml(string? text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        return text
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&#39;");
    }
}
