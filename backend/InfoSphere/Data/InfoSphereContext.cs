using Microsoft.EntityFrameworkCore;
using InfoSphere.Models;

namespace InfoSphere.Data
{
    public class InfoSphereContext : DbContext
    {
        public InfoSphereContext(DbContextOptions<InfoSphereContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Policy> Policies { get; set; }
        public DbSet<Faq> Faqs { get; set; }
        public DbSet<Contribution> Contributions { get; set; }
        public DbSet<EmployeeActivity> EmployeeActivities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Policy>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Policies)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Policy>()
                .HasOne(p => p.CreatedByAdminNavigation)
                .WithMany(a => a.CreatedPolicies)
                .HasForeignKey(p => p.CreatedByAdmin)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Policy>()
                .HasOne(p => p.UpdatedByAdminNavigation)
                .WithMany(a => a.UpdatedPolicies)
                .HasForeignKey(p => p.UpdatedByAdmin)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Faq>()
                .HasOne(f => f.Category)
                .WithMany(c => c.Faqs)
                .HasForeignKey(f => f.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Faq>()
                .HasOne(f => f.CreatedByAdminNavigation)
                .WithMany(a => a.CreatedFaqs)
                .HasForeignKey(f => f.CreatedByAdmin)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Faq>()
                .HasOne(f => f.UpdatedByAdminNavigation)
                .WithMany(a => a.UpdatedFaqs)
                .HasForeignKey(f => f.UpdatedByAdmin)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Contribution>()
                .HasOne(c => c.Employee)
                .WithMany(e => e.Contributions)
                .HasForeignKey(c => c.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Contribution>()
                .HasOne(c => c.SuggestedCategory)
                .WithMany(cat => cat.Contributions)
                .HasForeignKey(c => c.SuggestedCategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Contribution>()
                .HasOne(c => c.ReviewedByAdminNavigation)
                .WithMany(a => a.ReviewedContributions)
                .HasForeignKey(c => c.ReviewedByAdmin)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<EmployeeActivity>()
                .HasOne(ea => ea.Employee)
                .WithMany(e => e.Activities)
                .HasForeignKey(ea => ea.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure indexes
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            modelBuilder.Entity<Admin>()
                .HasIndex(a => a.Email)
                .IsUnique();

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<Category>()
                .HasIndex(c => new { c.IsActive, c.DisplayOrder });

            modelBuilder.Entity<Policy>()
                .HasIndex(p => new { p.CategoryId, p.IsPublished });

            modelBuilder.Entity<Policy>()
                .HasIndex(p => new { p.Title, p.Summary })
                .HasDatabaseName("ft_policies_title_summary");

            modelBuilder.Entity<Faq>()
                .HasIndex(f => new { f.IsPublished, f.CreatedAt });

            modelBuilder.Entity<Faq>()
                .HasIndex(f => new { f.Question, f.AnswerHtml })
                .HasDatabaseName("ft_faqs_question_answer");

            modelBuilder.Entity<Contribution>()
                .HasIndex(c => new { c.Status, c.UpdatedAt });

            modelBuilder.Entity<Contribution>()
                .HasIndex(c => new { c.Title, c.Description })
                .HasDatabaseName("ft_contrib_title_desc");

            modelBuilder.Entity<EmployeeActivity>()
                .HasIndex(ea => new { ea.EmployeeId, ea.OccurredAt });
        }
    }
}

