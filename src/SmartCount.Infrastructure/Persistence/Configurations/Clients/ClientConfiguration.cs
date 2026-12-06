
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Clients;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Clients;

public class ClientConfiguration : AuditableEntityConfiguration<Client>
{
    public override void Configure(EntityTypeBuilder<Client> builder)
    {
        base.Configure(builder);

        builder.ToTable("clients", table =>
        {
            table.HasCheckConstraint(
                "CK_clients_name",
                "LEN(TRIM([name])) > 0");

            table.HasCheckConstraint(
                "CK_clients_email",
                "[email] IS NULL OR LEN(TRIM([email])) > 0");

            table.HasCheckConstraint(
                "CK_clients_phone",
                "[phone] IS NULL OR LEN(TRIM([phone])) > 0");
        });

        // Properties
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

        // Relationship
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        // Index
        builder.HasIndex(x => x.CompanyId)
            .HasDatabaseName("IX_clients_company_id");
    }
}
