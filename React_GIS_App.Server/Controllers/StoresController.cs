using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Features;
using NetTopologySuite.IO;
using React_GIS_App.Server.Models;

namespace React_GIS_App.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StoresController : ControllerBase
{
    private readonly AppDbContext _context;

    public StoresController(AppDbContext context)
    {
        _context = context;
    }

    // 呼叫方式：GET /api/stores
    [HttpGet]
    public async Task<IActionResult> GetStores()
    {
        var query = _context.ConvenienceStores
            .AsNoTracking()
            .Where(s => s.Geom != null);

        var stores = await query
            .Select(s => new
            {
                s.Id,
                s.Brand,
                s.StoreName,
                s.Address,
                s.Geom
            })
            .ToListAsync();

        // 組裝成標準 GeoJSON FeatureCollection
        var featureCollection = new FeatureCollection();

        foreach (var s in stores)
        {
            var attributes = new AttributesTable
            {
                { "id", s.Id },
                { "brand", s.Brand },
                { "storeName", s.StoreName },
                { "address", s.Address }
            };

            featureCollection.Add(new Feature(s.Geom, attributes));
        }

        var geoJsonWriter = new GeoJsonWriter();
        string geoJsonString = geoJsonWriter.Write(featureCollection);

        return Content(geoJsonString, "application/json");
    }
}
