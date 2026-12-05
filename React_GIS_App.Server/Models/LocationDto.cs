using System;

namespace React_GIS_App.Server.Models
{
    public class LocationDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // 地標名稱
        public string Category { get; set; } = string.Empty; // 類別（如：交通、教育、景點）
        public double Lat { get; set; } // 緯度 (Latitude)
        public double Lng { get; set; } // 經度 (Longitude)
    }
}
