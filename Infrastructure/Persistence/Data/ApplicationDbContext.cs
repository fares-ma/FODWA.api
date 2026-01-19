using Domain.Enums;
using Domain.Models.Identity;
using Domain.Models.Lookups;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Data;

/// <summary>
/// سياق قاعدة البيانات الرئيسي
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    #region DbSets
    
    // Identity (TPH - يتم التعامل معها تلقائياً من خلال ApplicationUser)
    
    // Lookups
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Sector> Sectors => Set<Sector>();
    
    // Junction Tables
    public DbSet<UserSkill> UserSkills => Set<UserSkill>();
    public DbSet<UserService> UserServices => Set<UserService>();
    
    #endregion

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // تخصيص أسماء جداول Identity
        ConfigureIdentityTables(builder);
        
        // تكوين TPH للمستخدمين
        ConfigureUserHierarchy(builder);
        
        // تكوين جداول Lookup
        ConfigureLookupTables(builder);
        
        // تكوين علاقات Many-to-Many
        ConfigureJunctionTables(builder);
        
        // تطبيق Query Filters للـ Soft Delete
        ApplyGlobalFilters(builder);
    }

    #region Configuration Methods
    
    private static void ConfigureIdentityTables(ModelBuilder builder)
    {
        // تخصيص أسماء الجداول
        builder.Entity<ApplicationUser>().ToTable("Users");
        builder.Entity<IdentityRole>().ToTable("Roles");
        builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");
    }
    
    private static void ConfigureUserHierarchy(ModelBuilder builder)
    {
        // تكوين TPH (Table-per-Hierarchy) Discriminator
        builder.Entity<ApplicationUser>(entity =>
        {
            // تحديد عمود التمييز
            entity.HasDiscriminator<string>("Discriminator")
                .HasValue<ApplicationUser>("ApplicationUser")
                .HasValue<IndividualUser>("Individual")
                .HasValue<CompanyUser>("Company");
            
            // فهرس على البريد الإلكتروني
            entity.HasIndex(u => u.Email).IsUnique();
            
            // فهرس على رقم الهاتف
            entity.HasIndex(u => u.PhoneNumber);
            
            // تكوين الحقول
            entity.Property(u => u.FullName)
                .HasMaxLength(200)
                .IsRequired();
            
            entity.Property(u => u.Country)
                .HasMaxLength(100);
            
            entity.Property(u => u.City)
                .HasMaxLength(100);
            
            entity.Property(u => u.Street)
                .HasMaxLength(200);
            
            entity.Property(u => u.BuildingNumber)
                .HasMaxLength(50);
            
            entity.Property(u => u.ApartmentNumber)
                .HasMaxLength(50);
            
            entity.Property(u => u.AboutMe)
                .HasMaxLength(700);
            
            entity.Property(u => u.ProfileImageUrl)
                .HasMaxLength(500);
            
            entity.Property(u => u.BannerImageUrl)
                .HasMaxLength(500);
            
            entity.Property(u => u.RefreshToken)
                .HasMaxLength(500);
        });
        
        // تكوين IndividualUser
        builder.Entity<IndividualUser>(entity =>
        {
            entity.Property(u => u.GeneralJob)
                .HasMaxLength(100);
            
            entity.Property(u => u.Specialization)
                .HasMaxLength(100);
        });
        
        // تكوين CompanyUser
        builder.Entity<CompanyUser>(entity =>
        {
            entity.Property(u => u.TaxNumber)
                .HasMaxLength(50);
            
            entity.Property(u => u.CommercialRegistrationNumber)
                .HasMaxLength(50);
            
            entity.Property(u => u.WebsiteUrl)
                .HasMaxLength(200);
            
            // علاقة مع Sector
            entity.HasOne(u => u.BusinessSector)
                .WithMany(s => s.Companies)
                .HasForeignKey(u => u.BusinessSectorId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
    
    private static void ConfigureLookupTables(ModelBuilder builder)
    {
        // Skills
        builder.Entity<Skill>(entity =>
        {
            entity.ToTable("Skills");
            entity.HasKey(s => s.Id);
            
            entity.Property(s => s.NameAr)
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(s => s.NameEn)
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(s => s.Description)
                .HasMaxLength(500);
            
            entity.HasIndex(s => s.NameEn).IsUnique();
        });
        
        // Services
        builder.Entity<Service>(entity =>
        {
            entity.ToTable("Services");
            entity.HasKey(s => s.Id);
            
            entity.Property(s => s.NameAr)
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(s => s.NameEn)
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(s => s.Description)
                .HasMaxLength(500);
            
            entity.Property(s => s.IconUrl)
                .HasMaxLength(500);
            
            entity.HasIndex(s => s.NameEn).IsUnique();
        });
        
        // Sectors
        builder.Entity<Sector>(entity =>
        {
            entity.ToTable("Sectors");
            entity.HasKey(s => s.Id);
            
            entity.Property(s => s.NameAr)
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(s => s.NameEn)
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(s => s.Description)
                .HasMaxLength(500);
            
            entity.Property(s => s.IconUrl)
                .HasMaxLength(500);
            
            entity.HasIndex(s => s.NameEn).IsUnique();
        });
    }
    
    private static void ConfigureJunctionTables(ModelBuilder builder)
    {
        // UserSkill (Many-to-Many: IndividualUser <-> Skill)
        builder.Entity<UserSkill>(entity =>
        {
            entity.ToTable("UserSkills");
            
            entity.HasKey(us => new { us.UserId, us.SkillId });
            
            entity.HasOne(us => us.User)
                .WithMany(u => u.UserSkills)
                .HasForeignKey(us => us.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(us => us.Skill)
                .WithMany(s => s.UserSkills)
                .HasForeignKey(us => us.SkillId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        // UserService (Many-to-Many: CompanyUser <-> Service)
        builder.Entity<UserService>(entity =>
        {
            entity.ToTable("UserServices");
            
            entity.HasKey(us => new { us.UserId, us.ServiceId });
            
            entity.HasOne(us => us.User)
                .WithMany(u => u.UserServices)
                .HasForeignKey(us => us.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(us => us.Service)
                .WithMany(s => s.UserServices)
                .HasForeignKey(us => us.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.Property(us => us.CustomDescription)
                .HasMaxLength(500);
        });
    }
    
    private static void ApplyGlobalFilters(ModelBuilder builder)
    {
        // فلتر Soft Delete للمستخدمين
        builder.Entity<ApplicationUser>()
            .HasQueryFilter(u => !u.IsDeleted);
        
        // فلتر للـ Lookups
        builder.Entity<Skill>()
            .HasQueryFilter(s => !s.IsDeleted);
        
        builder.Entity<Service>()
            .HasQueryFilter(s => !s.IsDeleted);
        
        builder.Entity<Sector>()
            .HasQueryFilter(s => !s.IsDeleted);
        
        // فلترات متطابقة للجداول الوسطى (Junction Tables)
        // لتجنب تحذيرات EF Core عن العلاقات مع entities لها global query filter
        builder.Entity<UserSkill>()
            .HasQueryFilter(us => !us.Skill.IsDeleted);
        
        builder.Entity<UserService>()
            .HasQueryFilter(us => !us.Service.IsDeleted);
    }
    
    #endregion

    #region Override SaveChanges
    
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }
    
    public override int SaveChanges()
    {
        UpdateAuditFields();
        return base.SaveChanges();
    }
    
    private void UpdateAuditFields()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified);
        
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity is ApplicationUser user)
                {
                    user.CreatedAt = DateTime.UtcNow;
                }
            }
            
            if (entry.State == EntityState.Modified)
            {
                if (entry.Entity is ApplicationUser user)
                {
                    user.UpdatedAt = DateTime.UtcNow;
                }
            }
        }
    }
    
    #endregion
}
