using Domain.Models.Lookups;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Persistence.Data;

/// <summary>
/// Database seeder for initial data
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            // Seed Roles
            await SeedRolesAsync(roleManager, logger);
            
            // Seed Sectors
            await SeedSectorsAsync(context, logger);
            
            // Seed Skills
            await SeedSkillsAsync(context, logger);
            
            // Seed Services
            await SeedServicesAsync(context, logger);
            
            await context.SaveChangesAsync();
            logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error seeding database");
            throw;
        }
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager, ILogger logger)
    {
        var roles = new[] { "Admin", "User", "Company", "Moderator" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Role '{Role}' created", role);
            }
        }
    }

    private static async Task SeedSectorsAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.Sectors.AnyAsync())
            return;

        var sectors = new List<Sector>
        {
            new() { Id = Guid.NewGuid(), NameAr = "تقنية المعلومات", NameEn = "Information Technology", DisplayOrder = 1 },
            new() { Id = Guid.NewGuid(), NameAr = "التجارة الإلكترونية", NameEn = "E-Commerce", DisplayOrder = 2 },
            new() { Id = Guid.NewGuid(), NameAr = "الرعاية الصحية", NameEn = "Healthcare", DisplayOrder = 3 },
            new() { Id = Guid.NewGuid(), NameAr = "التعليم", NameEn = "Education", DisplayOrder = 4 },
            new() { Id = Guid.NewGuid(), NameAr = "العقارات", NameEn = "Real Estate", DisplayOrder = 5 },
            new() { Id = Guid.NewGuid(), NameAr = "المالية والبنوك", NameEn = "Finance & Banking", DisplayOrder = 6 },
            new() { Id = Guid.NewGuid(), NameAr = "السياحة والضيافة", NameEn = "Tourism & Hospitality", DisplayOrder = 7 },
            new() { Id = Guid.NewGuid(), NameAr = "الصناعة", NameEn = "Manufacturing", DisplayOrder = 8 },
            new() { Id = Guid.NewGuid(), NameAr = "البناء والتشييد", NameEn = "Construction", DisplayOrder = 9 },
            new() { Id = Guid.NewGuid(), NameAr = "الإعلام والترفيه", NameEn = "Media & Entertainment", DisplayOrder = 10 },
            new() { Id = Guid.NewGuid(), NameAr = "النقل والخدمات اللوجستية", NameEn = "Transportation & Logistics", DisplayOrder = 11 },
            new() { Id = Guid.NewGuid(), NameAr = "الزراعة", NameEn = "Agriculture", DisplayOrder = 12 },
            new() { Id = Guid.NewGuid(), NameAr = "الطاقة", NameEn = "Energy", DisplayOrder = 13 },
            new() { Id = Guid.NewGuid(), NameAr = "الاتصالات", NameEn = "Telecommunications", DisplayOrder = 14 },
            new() { Id = Guid.NewGuid(), NameAr = "أخرى", NameEn = "Other", DisplayOrder = 99 },
        };

        await context.Sectors.AddRangeAsync(sectors);
        logger.LogInformation("{Count} sectors seeded", sectors.Count);
    }

    private static async Task SeedSkillsAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.Skills.AnyAsync())
            return;

        var skills = new List<Skill>
        {
            // Programming Languages
            new() { Id = Guid.NewGuid(), NameAr = "C#", NameEn = "C#", DisplayOrder = 1 },
            new() { Id = Guid.NewGuid(), NameAr = "جافا سكريبت", NameEn = "JavaScript", DisplayOrder = 2 },
            new() { Id = Guid.NewGuid(), NameAr = "بايثون", NameEn = "Python", DisplayOrder = 3 },
            new() { Id = Guid.NewGuid(), NameAr = "جافا", NameEn = "Java", DisplayOrder = 4 },
            new() { Id = Guid.NewGuid(), NameAr = "PHP", NameEn = "PHP", DisplayOrder = 5 },
            new() { Id = Guid.NewGuid(), NameAr = "سويفت", NameEn = "Swift", DisplayOrder = 6 },
            new() { Id = Guid.NewGuid(), NameAr = "كوتلن", NameEn = "Kotlin", DisplayOrder = 7 },
            new() { Id = Guid.NewGuid(), NameAr = "تايب سكريبت", NameEn = "TypeScript", DisplayOrder = 8 },
            
            // Frameworks
            new() { Id = Guid.NewGuid(), NameAr = "React", NameEn = "React", DisplayOrder = 10 },
            new() { Id = Guid.NewGuid(), NameAr = "Angular", NameEn = "Angular", DisplayOrder = 11 },
            new() { Id = Guid.NewGuid(), NameAr = "Vue.js", NameEn = "Vue.js", DisplayOrder = 12 },
            new() { Id = Guid.NewGuid(), NameAr = "Node.js", NameEn = "Node.js", DisplayOrder = 13 },
            new() { Id = Guid.NewGuid(), NameAr = ".NET Core", NameEn = ".NET Core", DisplayOrder = 14 },
            new() { Id = Guid.NewGuid(), NameAr = "Laravel", NameEn = "Laravel", DisplayOrder = 15 },
            new() { Id = Guid.NewGuid(), NameAr = "Flutter", NameEn = "Flutter", DisplayOrder = 16 },
            new() { Id = Guid.NewGuid(), NameAr = "React Native", NameEn = "React Native", DisplayOrder = 17 },
            
            // Design
            new() { Id = Guid.NewGuid(), NameAr = "تصميم UI/UX", NameEn = "UI/UX Design", DisplayOrder = 20 },
            new() { Id = Guid.NewGuid(), NameAr = "فيجما", NameEn = "Figma", DisplayOrder = 21 },
            new() { Id = Guid.NewGuid(), NameAr = "أدوبي فوتوشوب", NameEn = "Adobe Photoshop", DisplayOrder = 22 },
            new() { Id = Guid.NewGuid(), NameAr = "أدوبي إليستريتور", NameEn = "Adobe Illustrator", DisplayOrder = 23 },
            new() { Id = Guid.NewGuid(), NameAr = "التصميم الجرافيكي", NameEn = "Graphic Design", DisplayOrder = 24 },
            
            // Database
            new() { Id = Guid.NewGuid(), NameAr = "SQL Server", NameEn = "SQL Server", DisplayOrder = 30 },
            new() { Id = Guid.NewGuid(), NameAr = "MySQL", NameEn = "MySQL", DisplayOrder = 31 },
            new() { Id = Guid.NewGuid(), NameAr = "PostgreSQL", NameEn = "PostgreSQL", DisplayOrder = 32 },
            new() { Id = Guid.NewGuid(), NameAr = "MongoDB", NameEn = "MongoDB", DisplayOrder = 33 },
            
            // DevOps & Cloud
            new() { Id = Guid.NewGuid(), NameAr = "Docker", NameEn = "Docker", DisplayOrder = 40 },
            new() { Id = Guid.NewGuid(), NameAr = "Kubernetes", NameEn = "Kubernetes", DisplayOrder = 41 },
            new() { Id = Guid.NewGuid(), NameAr = "AWS", NameEn = "AWS", DisplayOrder = 42 },
            new() { Id = Guid.NewGuid(), NameAr = "Azure", NameEn = "Azure", DisplayOrder = 43 },
            new() { Id = Guid.NewGuid(), NameAr = "Git", NameEn = "Git", DisplayOrder = 44 },
            
            // Other
            new() { Id = Guid.NewGuid(), NameAr = "إدارة المشاريع", NameEn = "Project Management", DisplayOrder = 50 },
            new() { Id = Guid.NewGuid(), NameAr = "التسويق الرقمي", NameEn = "Digital Marketing", DisplayOrder = 51 },
            new() { Id = Guid.NewGuid(), NameAr = "كتابة المحتوى", NameEn = "Content Writing", DisplayOrder = 52 },
            new() { Id = Guid.NewGuid(), NameAr = "تحسين محركات البحث", NameEn = "SEO", DisplayOrder = 53 },
        };

        await context.Skills.AddRangeAsync(skills);
        logger.LogInformation("{Count} skills seeded", skills.Count);
    }

    private static async Task SeedServicesAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.Services.AnyAsync())
            return;

        var services = new List<Service>
        {
            new() { Id = Guid.NewGuid(), NameAr = "تطوير مواقع الويب", NameEn = "Web Development", DisplayOrder = 1 },
            new() { Id = Guid.NewGuid(), NameAr = "تطوير تطبيقات الموبايل", NameEn = "Mobile App Development", DisplayOrder = 2 },
            new() { Id = Guid.NewGuid(), NameAr = "تصميم واجهات المستخدم", NameEn = "UI/UX Design", DisplayOrder = 3 },
            new() { Id = Guid.NewGuid(), NameAr = "التسويق الرقمي", NameEn = "Digital Marketing", DisplayOrder = 4 },
            new() { Id = Guid.NewGuid(), NameAr = "إدارة وسائل التواصل الاجتماعي", NameEn = "Social Media Management", DisplayOrder = 5 },
            new() { Id = Guid.NewGuid(), NameAr = "تحسين محركات البحث", NameEn = "SEO Services", DisplayOrder = 6 },
            new() { Id = Guid.NewGuid(), NameAr = "كتابة المحتوى", NameEn = "Content Writing", DisplayOrder = 7 },
            new() { Id = Guid.NewGuid(), NameAr = "التصميم الجرافيكي", NameEn = "Graphic Design", DisplayOrder = 8 },
            new() { Id = Guid.NewGuid(), NameAr = "تحليل البيانات", NameEn = "Data Analysis", DisplayOrder = 9 },
            new() { Id = Guid.NewGuid(), NameAr = "الذكاء الاصطناعي", NameEn = "Artificial Intelligence", DisplayOrder = 10 },
            new() { Id = Guid.NewGuid(), NameAr = "الحوسبة السحابية", NameEn = "Cloud Computing", DisplayOrder = 11 },
            new() { Id = Guid.NewGuid(), NameAr = "أمن المعلومات", NameEn = "Cybersecurity", DisplayOrder = 12 },
            new() { Id = Guid.NewGuid(), NameAr = "استشارات تقنية", NameEn = "IT Consulting", DisplayOrder = 13 },
            new() { Id = Guid.NewGuid(), NameAr = "التدريب والتأهيل", NameEn = "Training & Development", DisplayOrder = 14 },
            new() { Id = Guid.NewGuid(), NameAr = "إنتاج الفيديو", NameEn = "Video Production", DisplayOrder = 15 },
            new() { Id = Guid.NewGuid(), NameAr = "التصوير الفوتوغرافي", NameEn = "Photography", DisplayOrder = 16 },
            new() { Id = Guid.NewGuid(), NameAr = "الترجمة", NameEn = "Translation", DisplayOrder = 17 },
            new() { Id = Guid.NewGuid(), NameAr = "الدعم الفني", NameEn = "Technical Support", DisplayOrder = 18 },
        };

        await context.Services.AddRangeAsync(services);
        logger.LogInformation("{Count} services seeded", services.Count);
    }
}
