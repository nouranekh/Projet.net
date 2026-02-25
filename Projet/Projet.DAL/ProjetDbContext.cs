using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Projet.BL.Entities;

namespace ProjetDAL
{
    public class ProjetDbContext : DbContext
    {
        public DbSet<Forest> Forests { get; set; }
        public DbSet<Creature> Creatures { get; set; }
        public DbSet<Schtroumpf> Schtroumpfs { get; set; }
        public DbSet<GrandSchtroumpf> GrandSchtroumpfs { get; set; }
        public DbSet<Bug> Bugs { get; set; }
        public DbSet<Spider> Spiders { get; set; }
        public DbSet<BzzFly> BzzFlies { get; set; }
        public DbSet<Berry> Berries { get; set; }
        public DbSet<RedPotion> RedPotions { get; set; }
        public DbSet<BluePotion> BluePotions { get; set; }

        public ProjetDbContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(LocalDB)\\MSSQLLocalDB;Initial Catalog=ProjetDB;Integrated Security=True"
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            ConfigureCreatureHierarchy(modelBuilder);
            ConfigureItemHierarchy(modelBuilder);
            ConfigureForest(modelBuilder);
        }

        // TPH — toute la hiérarchie Creature dans une seule table
        private static void ConfigureCreatureHierarchy(ModelBuilder mb)
        {
            mb.Entity<Creature>(e =>
            {
                e.ToTable("Creatures");
                e.HasDiscriminator<string>("CreatureType")
                    .HasValue<Schtroumpf>("Schtroumpf")
                    .HasValue<GrandSchtroumpf>("GrandSchtroumpf")
                    .HasValue<Bug>("Bug")
                    .HasValue<Spider>("Spider")
                    .HasValue<BzzFly>("BzzFly");

                e.Property(c => c.Name).HasMaxLength(100).IsRequired();
                e.Property(c => c.Health).HasDefaultValue(100);
            });
        }

        // TPH — toute la hiérarchie Item dans une seule table
        private static void ConfigureItemHierarchy(ModelBuilder mb)
        {
            mb.Entity<Item>(e =>
            {
                e.ToTable("Items");
                e.HasDiscriminator<string>("ItemType")
                    .HasValue<Berry>("Berry")
                    .HasValue<RedPotion>("RedPotion")
                    .HasValue<BluePotion>("BluePotion");
            });
        }

        // Forest — relation 1-N avec Creature
        private static void ConfigureForest(ModelBuilder mb)
        {
            mb.Entity<Forest>(e =>
            {
                e.ToTable("Forests");
                e.Property(f => f.Name).HasMaxLength(100).IsRequired();
                e.Property(f => f.GridSizeMin).HasDefaultValue(-10);
                e.Property(f => f.GridSizeMax).HasDefaultValue(10);

                e.HasMany(f => f.Creatures)
                    .WithOne(c => c.Forest)
                    .HasForeignKey(c => c.ForestId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}