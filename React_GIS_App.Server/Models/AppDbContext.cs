using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace React_GIS_App.Server.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ConvenienceStore> ConvenienceStores { get; set; }

    public virtual DbSet<Village> Villages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresExtension("postgis")
            .HasPostgresExtension("topology", "postgis_topology");

        modelBuilder.Entity<ConvenienceStore>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("convenience_stores_pkey");

            entity.ToTable("convenience_stores");

            entity.HasIndex(e => e.Geom, "convenience_stores_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasColumnType("character varying")
                .HasColumnName("address");
            entity.Property(e => e.Brand)
                .HasColumnType("character varying")
                .HasColumnName("brand");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(Point,4326)")
                .HasColumnName("geom");
            entity.Property(e => e.Lat).HasColumnName("lat");
            entity.Property(e => e.Lon).HasColumnName("lon");
            entity.Property(e => e.StoreName)
                .HasColumnType("character varying")
                .HasColumnName("store_name");
        });

        modelBuilder.Entity<Village>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("villages_pkey");

            entity.ToTable("villages");

            entity.HasIndex(e => e.Geom, "villages_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AreaKm2).HasColumnName("area_km2");
            entity.Property(e => e.Countycode)
                .HasColumnType("character varying")
                .HasColumnName("countycode");
            entity.Property(e => e.Countyid)
                .HasColumnType("character varying")
                .HasColumnName("countyid");
            entity.Property(e => e.Countyname)
                .HasColumnType("character varying")
                .HasColumnName("countyname");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(Geometry,4326)")
                .HasColumnName("geom");
            entity.Property(e => e.Note)
                .HasColumnType("character varying")
                .HasColumnName("note");
            entity.Property(e => e.Store711Count)
                .HasDefaultValue(0)
                .HasColumnName("store_711_count");
            entity.Property(e => e.Towncode)
                .HasColumnType("character varying")
                .HasColumnName("towncode");
            entity.Property(e => e.Townid)
                .HasColumnType("character varying")
                .HasColumnName("townid");
            entity.Property(e => e.Townname)
                .HasColumnType("character varying")
                .HasColumnName("townname");
            entity.Property(e => e.Villcode)
                .HasColumnType("character varying")
                .HasColumnName("villcode");
            entity.Property(e => e.Villeng)
                .HasColumnType("character varying")
                .HasColumnName("villeng");
            entity.Property(e => e.Villname)
                .HasColumnType("character varying")
                .HasColumnName("villname");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
