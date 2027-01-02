using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartCount.Application.Common.Interfaces;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Assets;
using SmartCount.Domain.Entities.Authentication;
using SmartCount.Domain.Entities.Authorization;
using SmartCount.Domain.Entities.Banking;
using SmartCount.Domain.Entities.Bills;
using SmartCount.Domain.Entities.Budgeting;
using SmartCount.Domain.Entities.Clients;
using SmartCount.Domain.Entities.Invoices;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Domain.Entities.Projects;
using SmartCount.Domain.Entities.Suppliers;
using SmartCount.Domain.Entities.System;
using SmartCount.Domain.Entities.Taxation;
using SmartCount.Domain.Entities.Tenancy;
using SmartCount.Infrastructure.Identity;

namespace SmartCount.Infrastructure.Persistence;

public class SmartCountContext : IdentityDbContext<ApplicationUser, ApplicationRole, int>
{
    private readonly ICurrentUser? _currentUser;
    public SmartCountContext(DbContextOptions<SmartCountContext> options, ICurrentUser? currentUser = null): base(options)
    {
        _currentUser = currentUser ;
    }
    // Authentication
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    // Autherization
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    // Tenancy
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<CompanyCurrency> CompanyCurrencies => Set<CompanyCurrency>();

    // System
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<Feature> Features => Set<Feature>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<PlanFeature> PlanFeatures => Set<PlanFeature>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();

    // Accounting
    public DbSet<AccountType> AccountTypes => Set<AccountType>();
    public DbSet<AccountGroup> AccountGroups => Set<AccountGroup>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<CostCenter> CostCenters => Set<CostCenter>();
    public DbSet<FiscalYear> FiscalYears => Set<FiscalYear>();
    public DbSet<AccountingPeriod> AccountingPeriods => Set<AccountingPeriod>();
    public DbSet<Journal> Journals => Set<Journal>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<JournalLine> JournalLines => Set<JournalLine>();
    public DbSet<Project> Projects => Set<Project>();

    // Banking
    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
    public DbSet<BankStatement> BankStatements => Set<BankStatement>();
    public DbSet<BankStatementLine> BankStatementLines => Set<BankStatementLine>();
    public DbSet<Reconciliation> Reconciliations => Set<Reconciliation>();

    // Budgeting
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<BudgetLine> BudgetLines => Set<BudgetLine>();

    // Clients
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ClientPayment> ClientPayments => Set<ClientPayment>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();

    // Suppliers
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<SupplierPayment> SupplierPayments => Set<SupplierPayment>();
    public DbSet<Bill> Bills => Set<Bill>();
    public DbSet<BillLine> BillLines => Set<BillLine>();

    // Assets
    public DbSet<AssetCategory> AssetCategories => Set<AssetCategory>();
    public DbSet<FixedAsset> FixedAssets => Set<FixedAsset>();
    public DbSet<Depreciation> Depreciations => Set<Depreciation>();

    // Taxation
    public DbSet<TaxRate> TaxRates => Set<TaxRate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SmartCountContext).Assembly);

        // Global Filters
        modelBuilder.Entity<Company>().HasQueryFilter(company => company.TenantId == _currentUser.TenantId && !company.IsDeleted);
    }
}