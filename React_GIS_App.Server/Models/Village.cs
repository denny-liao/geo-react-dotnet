using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace React_GIS_App.Server.Models;

public partial class Village
{
    public int Id { get; set; }

    public string? Villcode { get; set; }

    public string? Countyname { get; set; }

    public string? Townname { get; set; }

    public string? Villname { get; set; }

    public string? Villeng { get; set; }

    public string? Countyid { get; set; }

    public string? Countycode { get; set; }

    public string? Townid { get; set; }

    public string? Towncode { get; set; }

    public string? Note { get; set; }

    public Geometry? Geom { get; set; }

    public double? AreaKm2 { get; set; }

    public int? Store711Count { get; set; }
}
