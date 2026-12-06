using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace React_GIS_App.Server.Models;

public partial class ConvenienceStore
{
    public int Id { get; set; }

    public Point? Geom { get; set; }

    public string? Brand { get; set; }

    public string? StoreName { get; set; }

    public string? Address { get; set; }

    public double? Lon { get; set; }

    public double? Lat { get; set; }
}
