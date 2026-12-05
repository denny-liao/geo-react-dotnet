using React_GIS_App.Server.Models;

namespace React_GIS_App.Server.Services
{
    public class GisService
    {
        public IEnumerable<LocationDto> GetSanminLocations()
        {
            return new List<LocationDto>
            {
                new LocationDto
                {
                    Id = 1,
                    Name = "高雄車站",
                    Category = "交通樞紐",
                    Lat = 22.6396,
                    Lng = 120.3021
                },
                new LocationDto
                {
                    Id = 2,
                    Name = "國立科學工藝博物館",
                    Category = "文教場館",
                    Lat = 22.6413,
                    Lng = 120.3228
                },
                new LocationDto
                {
                    Id = 3,
                    Name = "高雄醫學大學",
                    Category = "醫療教育",
                    Lat = 22.6468,
                    Lng = 120.3095
                },
                new LocationDto
                {
                    Id = 4,
                    Name = "愛河之心（如意湖）",
                    Category = "休閒景點",
                    Lat = 22.6562,
                    Lng = 120.3029
                }
            };
        }
    }
}