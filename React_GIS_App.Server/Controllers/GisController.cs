using Microsoft.AspNetCore.Mvc;
using React_GIS_App.Server.Models;
using React_GIS_App.Server.Services;

namespace React_GIS_App.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GisController : ControllerBase
    {

        private readonly GisService _gisService;

        public GisController(GisService gisService)
        {
            _gisService = gisService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<LocationDto>> GetLocations()
        {
            var data = _gisService.GetSanminLocations();
            return Ok(data);
        }
    }
}
