using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;

namespace SmartCount.Infrastructure.Persistence.Configurations.Accounting;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("projects", table =>
        {
            table.HasCheckConstraint(
                "CK_projects_dates",
                "[end_date] >= [start_date]");

            table.HasCheckConstraint(
                "CK_projects_code",
                "LEN(LTRIM(RTRIM([code]))) > 0 AND [code] = UPPER([code]) AND [code] NOT LIKE '%[^A-Z0-9_]%'");

            table.HasCheckConstraint(
                "CK_projects_name",
                "LEN(LTRIM(RTRIM([name]))) > 0");
        });

        // Primary Key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(9)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.EndDate)
            .HasColumnName("end_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        // Base Entity
        builder.Property(x => x.IsDeleted)
            .HasColumnName("is_deleted")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .HasColumnName("row_version")
            .IsRowVersion();

        // Audit Properties
        builder.Property(x => x.CreatedById)
            .HasColumnName("created_by_id");

        builder.Property(x => x.CreatedOn)
            .HasColumnName("created_on")
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(x => x.UpdatedById)
            .HasColumnName("updated_by_id");

        builder.Property(x => x.UpdatedOn)
            .HasColumnName("updated_on")
            .HasColumnType("datetime2");

        builder.Property(x => x.DeletedById)
            .HasColumnName("deleted_by_id");

        builder.Property(x => x.DeletedOn)
            .HasColumnName("deleted_on")
            .HasColumnType("datetime2");

        // Relationships
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(x => new { x.CompanyId, x.Code })
            .IsUnique()
            .HasDatabaseName("UQ_projects_company_code");
    }
}