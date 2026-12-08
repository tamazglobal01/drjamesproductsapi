using drjamesapi.Model.ProductVerify;
using Microsoft.EntityFrameworkCore;

namespace drjamesapi.Data
{
    /// <summary>
    /// PostgreSQL context. Tables / columns use snake_case - see Database/schema.sql.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        /// <summary>Table mainurlmaster</summary>
        public DbSet<MainUrlMaster> MainUrlMasters { get; set; }

        /// <summary>Table prod_code_verify</summary>
        public DbSet<ProdCodeVerify> ProdCodeVerify { get; set; }

        /// <summary>Table drjames_products_verification</summary>
        public DbSet<DrJamesProductVerification> DrJamesProductsVerification { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MainUrlMaster>(e =>
            {
                e.ToTable("mainurlmaster");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                e.Property(x => x.UrlCode).HasColumnName("urlcode").IsRequired();
                e.Property(x => x.ProductCode).HasColumnName("productcode").IsRequired();
                e.HasIndex(x => x.UrlCode).IsUnique().HasDatabaseName("ux_main_url_master_url_code");
            });

            modelBuilder.Entity<ProdCodeVerify>(e =>
            {
                e.ToTable("prod_code_verify");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                e.Property(x => x.ProductCode).HasColumnName("product_code").IsRequired();
                e.Property(x => x.Status).HasColumnName("status");
                e.Property(x => x.VerifiedOn).HasColumnName("verified_on").HasColumnType("timestamp without time zone");
                e.Property(x => x.VerifiedLoc).HasColumnName("verified_loc");
                e.Property(x => x.VerifiedIp).HasColumnName("verified_ip");
                e.Property(x => x.SiteName).HasColumnName("sitename");
                e.Property(x => x.NewCode).HasColumnName("new_code");
            });

            modelBuilder.Entity<DrJamesProductVerification>(e =>
            {
                e.ToTable("drjamesproductsverification");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                e.Property(x => x.SiteName).HasColumnName("sitename");
                e.Property(x => x.Code).HasColumnName("code").IsRequired();
                e.Property(x => x.VerifiedIp).HasColumnName("verifiedip");
                e.Property(x => x.VerifiedOn).HasColumnName("verifiedon").HasColumnType("timestamp without time zone");
                e.Property(x => x.Country).HasColumnName("country");
                e.Property(x => x.City).HasColumnName("city");
                e.Property(x => x.Status).HasColumnName("status");
            });
        }
    }
}
