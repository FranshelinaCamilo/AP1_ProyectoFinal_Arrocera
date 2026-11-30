using System;
using System.Collections.Generic;
using Arrocera.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Arrocera.Data.Context;

public partial class Contexto : DbContext
{
    public Contexto(DbContextOptions<Contexto> options)
        : base(options)
    {
    }

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserPasskey> AspNetUserPasskeys { get; set; }

    public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<CategoriasArroz> CategoriasArrozs { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Observacione> Observaciones { get; set; }

    public virtual DbSet<PruebasLaboratorio> PruebasLaboratorios { get; set; }

    public virtual DbSet<PruebasLaboratorioDetalle> PruebasLaboratorioDetalles { get; set; }

    public virtual DbSet<TicketsPesaje> TicketsPesajes { get; set; }

    public virtual DbSet<Variedade> Variedades { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AspNetRole>(entity =>
        {
            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedName] IS NOT NULL)");

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetRoleClaim>(entity =>
        {
            entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedUserName] IS NOT NULL)");

            entity.Property(e => e.Cargo).HasDefaultValue("");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.NombreCompleto).HasDefaultValue("");
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.PhoneNumber).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRole",
                    r => r.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<AspNetUser>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("AspNetUserRoles");
                        j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
                        j.IndexerProperty<string>("UserId");
                        j.IndexerProperty<string>("RoleId");
                    });
        });

        modelBuilder.Entity<AspNetUserClaim>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserLogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

            entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.ProviderKey).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserPasskey>(entity =>
        {
            entity.HasKey(e => e.CredentialId);

            entity.HasIndex(e => e.UserId, "IX_AspNetUserPasskeys_UserId");

            entity.Property(e => e.CredentialId).HasMaxLength(1024);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserPasskeys).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserToken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.Name).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserTokens).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<CategoriasArroz>(entity =>
        {
            entity.HasKey(e => e.CategoriaArrozId);

            entity.ToTable("CategoriasArroz");

            entity.HasIndex(e => e.Nombre, "IX_CategoriasArroz_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasIndex(e => e.Rnc, "IX_Clientes_Rnc").IsUnique();

            entity.Property(e => e.Telefono).HasDefaultValue("");
        });

        modelBuilder.Entity<Observacione>(entity =>
        {
            entity.HasKey(e => e.ObservacionId);

            entity.Property(e => e.Nombre).HasMaxLength(120);
            entity.Property(e => e.UnidadMedida).HasMaxLength(40);
        });

        modelBuilder.Entity<PruebasLaboratorio>(entity =>
        {
            entity.HasKey(e => e.PruebaLaboratorioId);

            entity.ToTable("PruebasLaboratorio");

            entity.HasIndex(e => e.AnalistaId, "IX_PruebasLaboratorio_AnalistaId");

            entity.HasIndex(e => e.CategoriaArrozId, "IX_PruebasLaboratorio_CategoriaArrozId");

            entity.HasIndex(e => e.TicketPesajeId, "IX_PruebasLaboratorio_TicketPesajeId");

            entity.Property(e => e.Color).HasMaxLength(50);

            entity.HasOne(d => d.Analista).WithMany(p => p.PruebasLaboratorios)
                .HasForeignKey(d => d.AnalistaId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.CategoriaArroz).WithMany(p => p.PruebasLaboratorios)
                .HasForeignKey(d => d.CategoriaArrozId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.TicketPesaje).WithMany(p => p.PruebasLaboratorios)
                .HasForeignKey(d => d.TicketPesajeId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<PruebasLaboratorioDetalle>(entity =>
        {
            entity.ToTable("PruebasLaboratorioDetalle");

            entity.HasIndex(e => e.ObservacionId, "IX_PruebasLaboratorioDetalle_ObservacionId");

            entity.HasIndex(e => e.PruebaLaboratorioId, "IX_PruebasLaboratorioDetalle_PruebaLaboratorioId");

            entity.HasOne(d => d.Observacion).WithMany(p => p.PruebasLaboratorioDetalles).HasForeignKey(d => d.ObservacionId);

            entity.HasOne(d => d.PruebaLaboratorio).WithMany(p => p.PruebasLaboratorioDetalles).HasForeignKey(d => d.PruebaLaboratorioId);
        });

        modelBuilder.Entity<TicketsPesaje>(entity =>
        {
            entity.HasKey(e => e.TicketPesajeId);

            entity.ToTable("TicketsPesaje");

            entity.HasIndex(e => e.ClienteId, "IX_TicketsPesaje_ClienteId");

            entity.HasIndex(e => e.NumeroTicket, "IX_TicketsPesaje_NumeroTicket").IsUnique();

            entity.HasIndex(e => e.UsuarioId, "IX_TicketsPesaje_UsuarioId");

            entity.HasIndex(e => e.VariedadId, "IX_TicketsPesaje_VariedadId");

            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.NumeroTicket).HasMaxLength(50);
            entity.Property(e => e.Placa).HasMaxLength(20);

            entity.HasOne(d => d.Cliente).WithMany(p => p.TicketsPesajes).HasForeignKey(d => d.ClienteId);

            entity.HasOne(d => d.Usuario).WithMany(p => p.TicketsPesajes).HasForeignKey(d => d.UsuarioId);

            entity.HasOne(d => d.Variedad).WithMany(p => p.TicketsPesajes).HasForeignKey(d => d.VariedadId);
        });

        modelBuilder.Entity<Variedade>(entity =>
        {
            entity.HasKey(e => e.VariedadId);

            entity.HasIndex(e => e.Nombre, "IX_Variedades_Nombre").IsUnique();

            entity.Property(e => e.Codigo).HasMaxLength(50);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
