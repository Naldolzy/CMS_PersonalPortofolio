using CMS_PersonalPortofolio.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CMS_PersonalPortofolio.DataAccess.Context
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) {
        
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<ServiceItem> ServiceItems { get; set; }
        public DbSet<CompanyInformation> CompanyInformations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Users>().HasIndex(x => x.email).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(x => x.slug).IsUnique();
            modelBuilder.Entity<Article>().HasIndex(x => x.slug).IsUnique();
            modelBuilder.Entity<Article>().HasIndex(x => new { x.status, x.published_at });
            modelBuilder.Entity<Article>().HasIndex(x => x.category_id);
            modelBuilder.Entity<ServiceItem>().HasIndex(x => x.Slug).IsUnique();
            modelBuilder.Entity<ServiceItem>().HasIndex(x => new { x.Status, x.IsFeatured });

            modelBuilder.Entity<Article>()
                .HasOne(x => x.Category)
                .WithMany(x => x.Articles)
                .HasForeignKey(x => x.category_id)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Article>()
                .HasOne(x => x.Users)
                .WithMany(x => x.articles)
                .HasForeignKey(x => x.user_id)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}

