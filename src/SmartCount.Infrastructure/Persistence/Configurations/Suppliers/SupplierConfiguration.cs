
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Suppliers;
using SmartCount.Domain.Entities.Organization;

namespace SmartCount.Infrastructure.Persistence.Configurations.Suppliers;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers", table =>
        {
            table.HasCheckConstraint(
                "CK_suppliers_name",
                "LEN(LTRIM(RTRIM([name]))) > 0");

            table.HasCheckConstraint(
                "CK_suppliers_email",
                "[email] IS NULL OR LEN(LTRIM(RTRIM([email]))) > 0");

            table.HasCheckConstraint(
                "CK_suppliers_phone",
                "[phone] IS NULL OR LEN(LTRIM(RTRIM([phone]))) > 0");
        });

        // Primary Key
        builder.HasKey(x => x.Id)
            .HasName("PK_suppliers");

        // Properties
        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.Address)
            .HasColumnName("address")
            .HasMaxLength(500);

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(120);

        builder.Property(x => x.Phone)
            .HasColumnName("phone")
            .HasMaxLength(24);

        builder.Property(x => x.TaxNumber)
            .HasColumnName("tax_number")
            .HasMaxLength(36);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        // Base Entity Properties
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
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_suppliers_companies");

        // Indexes
        builder.HasIndex(x => x.CompanyId)
            .HasDatabaseName("IX_suppliers_company_id");
    }
}
