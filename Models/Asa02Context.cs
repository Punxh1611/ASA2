using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ASA2.Models;

public partial class Asa02Context : DbContext
{
    public Asa02Context()
    {
    }

    public Asa02Context(DbContextOptions<Asa02Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Artist> Artists { get; set; }

    public virtual DbSet<ArtistBand> ArtistBands { get; set; }

    public virtual DbSet<ArtistSolo> ArtistSolos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=msi\\SQLEXPRESS; Initial Catalog=ASA02; Integrated Security=True; Pooling=False; Encrypt=False; TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ArtistBand>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.ArtistBand)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Artist_Band_Artist");
        });

        modelBuilder.Entity<ArtistSolo>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.ArtistSolo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Artist_Solo_Artist");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
