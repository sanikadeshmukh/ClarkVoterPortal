using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ClarkVoterPortal.Models.Voters;

public partial class VotersDbContext : DbContext
{
    public VotersDbContext(DbContextOptions<VotersDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Election> Elections { get; set; }

    public virtual DbSet<ImportLog> ImportLogs { get; set; }

    public virtual DbSet<Party> Parties { get; set; }

    public virtual DbSet<Precinct> Precincts { get; set; }

    public virtual DbSet<VoteHistory> VoteHistories { get; set; }

    public virtual DbSet<VoteType> VoteTypes { get; set; }

    public virtual DbSet<Voter> Voters { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Election>(entity =>
        {
            entity.HasKey(e => e.ElectionCode).HasName("PK__Election__629747A726EB4209");

            entity.ToTable("Election");

            entity.Property(e => e.ElectionCode)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.ElectionType)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ImportLog>(entity =>
        {
            entity.HasKey(e => e.ImportId).HasName("PK__ImportLo__869767EA780D0F21");

            entity.ToTable("ImportLog");

            entity.Property(e => e.FileName)
                .HasMaxLength(260)
                .IsUnicode(false);
            entity.Property(e => e.LoadedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Notes)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Party>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("PK__Party__A25C5AA61755999D");

            entity.ToTable("Party");

            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Precinct>(entity =>
        {
            entity.HasKey(e => e.PrecinctNum).HasName("PK__Precinct__95C8050FDF9E8D4B");

            entity.ToTable("Precinct");

            entity.Property(e => e.PrecinctNum)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Assembly)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.City)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Commission)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Congress)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Senate)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VoteHistory>(entity =>
        {
            entity.HasKey(e => new { e.RegistrationNum, e.ElectionCode });

            entity.ToTable("VoteHistory");

            entity.HasIndex(e => e.ElectionCode, "IX_VoteHistory_Election");

            entity.Property(e => e.RegistrationNum)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ElectionCode)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.VoteType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.RegistrationNumNavigation).WithMany(p => p.VoteHistories)
                .HasForeignKey(d => d.RegistrationNum)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VoteHistory_Voter");
        });

        modelBuilder.Entity<VoteType>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("PK__VoteType__A25C5AA6CE90E863");

            entity.ToTable("VoteType");

            entity.Property(e => e.Code)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Description)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Voter>(entity =>
        {
            entity.HasKey(e => e.RegistrationNum).HasName("PK__Voter__C78E40BBF459873C");

            entity.ToTable("Voter");

            entity.Property(e => e.RegistrationNum)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Assembly)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Party)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PrecinctNum)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ZipCode)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
