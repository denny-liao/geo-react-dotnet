using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Features;
using NetTopologySuite.IO;
using React_GIS_App.Server.Models;

[ApiController]
[Route("api/[controller]")]
public class VillagesController : ControllerBase
{
    private readonly AppDbContext _context;

    public VillagesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("kaohsiung")]
    public async Task<IActionResult> GetKaohsiungVillages()
    {
        // 1. 從資料庫只撈取需要的欄位（AsNoTracking 提升查詢效能）
        var villages = await _context.Villages
            .AsNoTracking()
            .Where(v => v.Countyname == "高雄市" && v.Geom != null)
            .Select(v => new
            {
                v.Villcode,
                v.Townname,
                v.Villname,
                v.Geom,
                v.AreaKm2,
                v.Store711Count
            })
            .ToListAsync();

        // 2. 組裝成標準 GeoJSON FeatureCollection
        var featureCollection = new FeatureCollection();

        foreach (var v in villages)
        {
            // 設定前端 Leaflet 點擊/Hover 時會用到的屬性 (properties)
            var attributes = new AttributesTable
            {
                { "villcode", v.Villcode },
                { "townname", v.Townname },
                { "villname", v.Villname },
                { "areaKm2", v.AreaKm2 ?? 0 },
                { "store711Count", v.Store711Count }
            };

            featureCollection.Add(new Feature(v.Geom, attributes));
        }

        // 3. 序列化為標準 GeoJSON 字串並指定 Content-Type 為 application/json
        var geoJsonWriter = new GeoJsonWriter();
        string geoJsonString = geoJsonWriter.Write(featureCollection);

        return Content(geoJsonString, "application/json");
    }
}
