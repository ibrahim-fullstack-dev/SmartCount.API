using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartCount.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "currencies",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    name_ar = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    symbol = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    decimal_places = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)2),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    is_system = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_currencies", x => x.id);
                    table.CheckConstraint("CK_currencies_code", "LEN([code]) = 3 AND [code] = UPPER([code]) AND [code] NOT LIKE '%[^A-Z]%'");
                    table.CheckConstraint("CK_currencies_decimal_places", "[decimal_places] BETWEEN 0 AND 4");
                    table.CheckConstraint("CK_currencies_name_ar", "LEN(LTRIM(RTRIM([name_ar]))) > 0");
                    table.CheckConstraint("CK_currencies_name_en", "LEN(LTRIM(RTRIM([name_en]))) > 0");
                });

            migrationBuilder.CreateTable(
                name: "features",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_features", x => x.id);
                    table.CheckConstraint("CK_features_code", "LEN(LTRIM(RTRIM([code]))) > 0\r\nAND [code] = UPPER([code])\r\nAND [code] NOT LIKE '%[^A-Z0-9_]%'");
                    table.CheckConstraint("CK_features_name", "LEN(LTRIM(RTRIM([name]))) > 0");
                });

            migrationBuilder.CreateTable(
                name: "tenants",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    domain = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    is_suspended = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tenants", x => x.id);
                    table.CheckConstraint("CK_tenants_code", "LEN(LTRIM(RTRIM([code]))) > 0");
                    table.CheckConstraint("CK_tenants_domain", "LEN(LTRIM(RTRIM([domain]))) > 0");
                    table.CheckConstraint("CK_tenants_name", "LEN(LTRIM(RTRIM([name]))) > 0");
                    table.CheckConstraint("CK_tenants_suspension", "[is_suspended] = 0 OR [is_active] = 1");
                });

            migrationBuilder.CreateTable(
                name: "plans",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    monthly_price = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    yearly_price = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    currency_id = table.Column<int>(type: "int", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plans", x => x.id);
                    table.CheckConstraint("CK_plans_code", "LEN(LTRIM(RTRIM([code]))) > 0\r\nAND [code] = UPPER([code])\r\nAND [code] NOT LIKE '%[^A-Z0-9_]%'");
                    table.CheckConstraint("CK_plans_monthly_price", "[monthly_price] >= 0");
                    table.CheckConstraint("CK_plans_name", "LEN(LTRIM(RTRIM([name]))) > 0");
                    table.CheckConstraint("CK_plans_yearly_price", "[yearly_price] >= 0");
                    table.ForeignKey(
                        name: "FK_plans_currencies",
                        column: x => x.currency_id,
                        principalTable: "currencies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    tenant_id = table.Column<int>(type: "int", nullable: true),
                    is_system = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoles_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    tenant_id = table.Column<int>(type: "int", nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "companies",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    tenant_id = table.Column<int>(type: "int", nullable: false),
                    default_currency_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    registration_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    tax_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_companies", x => x.id);
                    table.CheckConstraint("CK_companies_name", "LEN(LTRIM(RTRIM([name]))) > 0");
                    table.ForeignKey(
                        name: "FK_companies_currencies",
                        column: x => x.default_currency_id,
                        principalTable: "currencies",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_companies_tenants",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "plan_features",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    plan_id = table.Column<int>(type: "int", nullable: false),
                    feature_id = table.Column<int>(type: "int", nullable: false),
                    is_enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    limit_value = table.Column<int>(type: "int", nullable: true),
                    PlanId1 = table.Column<int>(type: "int", nullable: false),
                    FeatureId1 = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plan_features", x => x.Id);
                    table.CheckConstraint("CK_plan_features_limit", "[limit_value] IS NULL OR [limit_value] >= 0");
                    table.ForeignKey(
                        name: "FK_plan_features_features",
                        column: x => x.feature_id,
                        principalTable: "features",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plan_features_features_FeatureId1",
                        column: x => x.FeatureId1,
                        principalTable: "features",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_plan_features_plans",
                        column: x => x.plan_id,
                        principalTable: "plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plan_features_plans_PlanId1",
                        column: x => x.PlanId1,
                        principalTable: "plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "subscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    tenant_id = table.Column<int>(type: "int", nullable: false),
                    plan_id = table.Column<int>(type: "int", nullable: false),
                    currency_id = table.Column<int>(type: "int", nullable: false),
                    TenantId1 = table.Column<int>(type: "int", nullable: false),
                    PlanId1 = table.Column<int>(type: "int", nullable: false),
                    CurrencyId1 = table.Column<int>(type: "int", nullable: false),
                    status = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    price = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    billing_cycle = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    start_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    current_period_start = table.Column<DateTime>(type: "datetime2", nullable: false),
                    current_period_end = table.Column<DateTime>(type: "datetime2", nullable: false),
                    trial_ends_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    cancel_at_period_end = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    cancelled_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subscriptions", x => x.Id);
                    table.CheckConstraint("CK_subscriptions_billing_cycle", "[billing_cycle] IN ('Monthly', 'Yearly')");
                    table.CheckConstraint("CK_subscriptions_cancel_at_period_end", "[cancel_at_period_end] = 0 OR [status] NOT IN ('Cancelled', 'Expired')");
                    table.CheckConstraint("CK_subscriptions_cancelled_on", "([status] = 'Cancelled' AND [cancelled_on] IS NOT NULL) OR ([status] <> 'Cancelled' AND [cancelled_on] IS NULL)");
                    table.CheckConstraint("CK_subscriptions_period_end", "[current_period_end] > [current_period_start]");
                    table.CheckConstraint("CK_subscriptions_period_start", "[current_period_start] >= [start_date]");
                    table.CheckConstraint("CK_subscriptions_price", "[price] >= 0");
                    table.CheckConstraint("CK_subscriptions_status", "[status] IN ('Trialing', 'Active', 'PastDue', 'Cancelled', 'Expired')");
                    table.CheckConstraint("CK_subscriptions_trial_end", "[trial_ends_on] IS NULL OR [trial_ends_on] > [start_date]");
                    table.ForeignKey(
                        name: "FK_subscriptions_currencies",
                        column: x => x.currency_id,
                        principalTable: "currencies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_subscriptions_currencies_CurrencyId1",
                        column: x => x.CurrencyId1,
                        principalTable: "currencies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_subscriptions_plans",
                        column: x => x.plan_id,
                        principalTable: "plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_subscriptions_plans_PlanId1",
                        column: x => x.PlanId1,
                        principalTable: "plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_subscriptions_tenants",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_subscriptions_tenants_TenantId1",
                        column: x => x.TenantId1,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "account_types",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: true),
                    code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    name_ar = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    normal_balance = table.Column<int>(type: "int", maxLength: 6, nullable: false),
                    financial_statement = table.Column<int>(type: "int", maxLength: 20, nullable: false),
                    is_system = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_account_types", x => x.id);
                    table.CheckConstraint("CK_account_types_code", "LEN(LTRIM(RTRIM([code]))) > 0\r\nAND [code] = UPPER([code])\r\nAND [code] NOT LIKE '%[^A-Z0-9_]%'");
                    table.CheckConstraint("CK_account_types_financial_statement", "[financial_statement] IN ('BalanceSheet', 'IncomeStatement')");
                    table.CheckConstraint("CK_account_types_name_ar", "LEN(LTRIM(RTRIM([name_ar]))) > 0");
                    table.CheckConstraint("CK_account_types_name_en", "LEN(LTRIM(RTRIM([name_en]))) > 0");
                    table.CheckConstraint("CK_account_types_normal_balance", "[normal_balance] IN ('Debit', 'Credit')");
                    table.CheckConstraint("CK_account_types_system", "([is_system] = 1 AND [company_id] IS NULL)\r\nOR\r\n([is_system] = 0 AND [company_id] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_account_types_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "clients",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    phone = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
                    tax_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clients", x => x.id);
                    table.CheckConstraint("CK_clients_email", "[email] IS NULL OR LEN(TRIM([email])) > 0");
                    table.CheckConstraint("CK_clients_name", "LEN(TRIM([name])) > 0");
                    table.CheckConstraint("CK_clients_phone", "[phone] IS NULL OR LEN(TRIM([phone])) > 0");
                    table.ForeignKey(
                        name: "FK_clients_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "company_currencies",
                columns: table => new
                {
                    company_id = table.Column<int>(type: "int", nullable: false),
                    currency_id = table.Column<int>(type: "int", nullable: false),
                    CompanyId1 = table.Column<int>(type: "int", nullable: false),
                    CurrencyId1 = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_currencies", x => new { x.company_id, x.currency_id });
                    table.ForeignKey(
                        name: "FK_company_currencies_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_company_currencies_companies_CompanyId1",
                        column: x => x.CompanyId1,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_company_currencies_currencies",
                        column: x => x.currency_id,
                        principalTable: "currencies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_company_currencies_currencies_CurrencyId1",
                        column: x => x.CurrencyId1,
                        principalTable: "currencies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cost_centers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    code = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CompanyId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cost_centers", x => x.id);
                    table.CheckConstraint("CK_cost_centers_code", "LEN(TRIM([code])) > 0 AND [code] = UPPER([code]) AND [code] NOT LIKE '%[^A-Z0-9_]%'");
                    table.CheckConstraint("CK_cost_centers_name", "LEN(TRIM([name])) > 0");
                    table.ForeignKey(
                        name: "FK_cost_centers_companies_CompanyId1",
                        column: x => x.CompanyId1,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_cost_centers_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fiscal_years",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    start_date = table.Column<DateTime>(type: "date", nullable: false),
                    end_date = table.Column<DateTime>(type: "date", nullable: false),
                    is_closed = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fiscal_years", x => x.id);
                    table.CheckConstraint("CK_fiscal_years_date_range", "[end_date] >= [start_date]");
                    table.ForeignKey(
                        name: "FK_fiscal_years_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "journals",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    code = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CompanyId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_journals", x => x.id);
                    table.CheckConstraint("CK_journals_code", "LEN(LTRIM(RTRIM([code]))) > 0 AND [code] = UPPER([code]) AND [code] NOT LIKE '%[^A-Z0-9_]%'");
                    table.CheckConstraint("CK_journals_name", "LEN(LTRIM(RTRIM([name]))) > 0");
                    table.ForeignKey(
                        name: "FK_journals_companies_CompanyId1",
                        column: x => x.CompanyId1,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_journals_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "projects",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    code = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    start_date = table.Column<DateTime>(type: "date", nullable: false),
                    end_date = table.Column<DateTime>(type: "date", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CompanyId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_projects", x => x.id);
                    table.CheckConstraint("CK_projects_code", "LEN(LTRIM(RTRIM([code]))) > 0 AND [code] = UPPER([code]) AND [code] NOT LIKE '%[^A-Z0-9_]%'");
                    table.CheckConstraint("CK_projects_dates", "[end_date] >= [start_date]");
                    table.CheckConstraint("CK_projects_name", "LEN(LTRIM(RTRIM([name]))) > 0");
                    table.ForeignKey(
                        name: "FK_projects_companies_CompanyId1",
                        column: x => x.CompanyId1,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_projects_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "suppliers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    phone = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
                    tax_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CompanyId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_suppliers", x => x.id);
                    table.CheckConstraint("CK_suppliers_email", "[email] IS NULL OR LEN(LTRIM(RTRIM([email]))) > 0");
                    table.CheckConstraint("CK_suppliers_name", "LEN(LTRIM(RTRIM([name]))) > 0");
                    table.CheckConstraint("CK_suppliers_phone", "[phone] IS NULL OR LEN(LTRIM(RTRIM([phone]))) > 0");
                    table.ForeignKey(
                        name: "FK_suppliers_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_suppliers_companies_CompanyId1",
                        column: x => x.CompanyId1,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tax_rates",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    rate = table.Column<decimal>(type: "decimal(7,4)", precision: 7, scale: 4, nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CompanyId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tax_rates", x => x.id);
                    table.CheckConstraint("CK_tax_rates_name", "LEN(LTRIM(RTRIM([name]))) > 0");
                    table.CheckConstraint("CK_tax_rates_rate", "[rate] >= 0 AND [rate] <= 100");
                    table.ForeignKey(
                        name: "FK_tax_rates_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tax_rates_companies_CompanyId1",
                        column: x => x.CompanyId1,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "account_groups",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    account_type_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    parent_group_id = table.Column<int>(type: "int", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_account_groups", x => x.id);
                    table.CheckConstraint("CK_account_groups_code", "LEN(LTRIM(RTRIM([code]))) > 0\r\nAND [code] = UPPER([code])\r\nAND [code] NOT LIKE '%[^A-Z0-9_]%'");
                    table.CheckConstraint("CK_account_groups_name", "LEN(LTRIM(RTRIM([name]))) > 0");
                    table.CheckConstraint("CK_account_groups_parent", "[parent_group_id] IS NULL OR [parent_group_id] <> [id]");
                    table.ForeignKey(
                        name: "FK_account_groups_account_types",
                        column: x => x.account_type_id,
                        principalTable: "account_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_account_groups_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_account_groups_parent_groups",
                        column: x => x.parent_group_id,
                        principalTable: "account_groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "accounting_periods",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fiscal_year_id = table.Column<int>(type: "int", nullable: false),
                    period_number = table.Column<int>(type: "int", nullable: false),
                    start_date = table.Column<DateTime>(type: "date", nullable: false),
                    end_date = table.Column<DateTime>(type: "date", nullable: false),
                    is_closed = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FiscalYearId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_accounting_periods", x => x.id);
                    table.CheckConstraint("CK_accounting_periods_date_range", "[end_date] >= [start_date]");
                    table.CheckConstraint("CK_accounting_periods_period_number", "[period_number] > 0");
                    table.ForeignKey(
                        name: "FK_accounting_periods_fiscal_years_FiscalYearId1",
                        column: x => x.FiscalYearId1,
                        principalTable: "fiscal_years",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_accounting_periods_fiscal_years_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "fiscal_years",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "budgets",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    fiscal_year_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CompanyId1 = table.Column<int>(type: "int", nullable: false),
                    FiscalYearId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_budgets", x => x.id);
                    table.CheckConstraint("CK_budgets_name", "LEN(TRIM([name])) > 0");
                    table.ForeignKey(
                        name: "FK_budgets_companies_CompanyId1",
                        column: x => x.CompanyId1,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_budgets_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_budgets_fiscal_years_FiscalYearId1",
                        column: x => x.FiscalYearId1,
                        principalTable: "fiscal_years",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_budgets_fiscal_years_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "fiscal_years",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "accounts",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    account_group_id = table.Column<int>(type: "int", nullable: false),
                    code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AccountGroupId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_accounts", x => x.id);
                    table.CheckConstraint("CK_accounts_code", "LEN(LTRIM(RTRIM([code]))) > 0\r\nAND [code] = UPPER([code])\r\nAND [code] NOT LIKE '%[^A-Z0-9_]%'");
                    table.CheckConstraint("CK_accounts_name", "LEN(LTRIM(RTRIM([name]))) > 0");
                    table.ForeignKey(
                        name: "FK_accounts_account_groups",
                        column: x => x.account_group_id,
                        principalTable: "account_groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_accounts_account_groups_AccountGroupId1",
                        column: x => x.AccountGroupId1,
                        principalTable: "account_groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_accounts_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "bills",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    accounting_period_id = table.Column<int>(type: "int", nullable: false),
                    supplier_id = table.Column<int>(type: "int", nullable: false),
                    bill_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    issue_date = table.Column<DateTime>(type: "date", nullable: false),
                    due_date = table.Column<DateTime>(type: "date", nullable: false),
                    status = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false, defaultValue: "Draft"),
                    AccountingPeriodId1 = table.Column<int>(type: "int", nullable: false),
                    SupplierId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bills", x => x.id);
                    table.CheckConstraint("CK_bills_bill_number", "LEN(LTRIM(RTRIM([bill_number]))) > 0");
                    table.CheckConstraint("CK_bills_dates", "[due_date] >= [issue_date]");
                    table.CheckConstraint("CK_bills_status", "[status] IN ('Draft', 'Issued', 'PartiallyPaid', 'Paid', 'Cancelled')");
                    table.ForeignKey(
                        name: "FK_bills_accounting_periods",
                        column: x => x.accounting_period_id,
                        principalTable: "accounting_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bills_accounting_periods_AccountingPeriodId1",
                        column: x => x.AccountingPeriodId1,
                        principalTable: "accounting_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bills_suppliers",
                        column: x => x.supplier_id,
                        principalTable: "suppliers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bills_suppliers_SupplierId1",
                        column: x => x.SupplierId1,
                        principalTable: "suppliers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "client_payments",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    accounting_period_id = table.Column<int>(type: "int", nullable: false),
                    client_id = table.Column<int>(type: "int", nullable: false),
                    payment_date = table.Column<DateTime>(type: "date", nullable: false),
                    amount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    reference_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    AccountingPeriodId1 = table.Column<int>(type: "int", nullable: false),
                    ClientId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_client_payments", x => x.id);
                    table.CheckConstraint("CK_client_payments_amount", "[amount] > 0");
                    table.CheckConstraint("CK_client_payments_reference_number", "[reference_number] IS NULL OR LEN(LTRIM(RTRIM([reference_number]))) > 0");
                    table.ForeignKey(
                        name: "FK_client_payments_accounting_periods_AccountingPeriodId1",
                        column: x => x.AccountingPeriodId1,
                        principalTable: "accounting_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_client_payments_accounting_periods_accounting_period_id",
                        column: x => x.accounting_period_id,
                        principalTable: "accounting_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_client_payments_clients_ClientId1",
                        column: x => x.ClientId1,
                        principalTable: "clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_client_payments_clients_client_id",
                        column: x => x.client_id,
                        principalTable: "clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "invoices",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    accounting_period_id = table.Column<int>(type: "int", nullable: false),
                    client_id = table.Column<int>(type: "int", nullable: false),
                    invoice_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    issue_date = table.Column<DateTime>(type: "date", nullable: false),
                    due_date = table.Column<DateTime>(type: "date", nullable: false),
                    status = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    AccountingPeriodId1 = table.Column<int>(type: "int", nullable: false),
                    ClientId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invoices", x => x.id);
                    table.CheckConstraint("CK_invoices_dates", "[due_date] >= [issue_date]");
                    table.CheckConstraint("CK_invoices_invoice_number", "LEN(LTRIM(RTRIM([invoice_number]))) > 0");
                    table.CheckConstraint("CK_invoices_status", "[status] IN ('Draft', 'Issued', 'PartiallyPaid', 'Paid', 'Cancelled')");
                    table.ForeignKey(
                        name: "FK_invoices_accounting_periods_AccountingPeriodId1",
                        column: x => x.AccountingPeriodId1,
                        principalTable: "accounting_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_invoices_accounting_periods_accounting_period_id",
                        column: x => x.accounting_period_id,
                        principalTable: "accounting_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_invoices_clients_ClientId1",
                        column: x => x.ClientId1,
                        principalTable: "clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_invoices_clients_client_id",
                        column: x => x.client_id,
                        principalTable: "clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "journal_entries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    accounting_period_id = table.Column<int>(type: "int", nullable: false),
                    journal_id = table.Column<int>(type: "int", nullable: false),
                    entry_date = table.Column<DateTime>(type: "date", nullable: false),
                    posting_date = table.Column<DateTime>(type: "date", nullable: true),
                    reference_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    status = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false, defaultValue: "Draft"),
                    AccountingPeriodId1 = table.Column<int>(type: "int", nullable: false),
                    JournalId1 = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedById = table.Column<int>(type: "int", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_journal_entries", x => x.Id);
                    table.CheckConstraint("CK_journal_entries_description", "LEN(LTRIM(RTRIM([description]))) > 0");
                    table.CheckConstraint("CK_journal_entries_posting_date", "([status] = 'Draft' AND [posting_date] IS NULL) OR ([status] IN ('Posted', 'Reversed') AND [posting_date] IS NOT NULL)");
                    table.CheckConstraint("CK_journal_entries_reference_number", "[reference_number] IS NULL OR LEN(LTRIM(RTRIM([reference_number]))) > 0");
                    table.CheckConstraint("CK_journal_entries_status", "[status] IN ('Draft', 'Posted', 'Reversed')");
                    table.ForeignKey(
                        name: "FK_journal_entries_accounting_periods",
                        column: x => x.accounting_period_id,
                        principalTable: "accounting_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_journal_entries_accounting_periods_AccountingPeriodId1",
                        column: x => x.AccountingPeriodId1,
                        principalTable: "accounting_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_journal_entries_journals",
                        column: x => x.journal_id,
                        principalTable: "journals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_journal_entries_journals_JournalId1",
                        column: x => x.JournalId1,
                        principalTable: "journals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "asset_categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    asset_account_id = table.Column<int>(type: "int", nullable: false),
                    expense_account_id = table.Column<int>(type: "int", nullable: false),
                    depreciation_account_id = table.Column<int>(type: "int", nullable: false),
                    depreciation_method = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    useful_life_months = table.Column<int>(type: "int", nullable: false),
                    AssetAccountId1 = table.Column<int>(type: "int", nullable: false),
                    ExpenseAccountId1 = table.Column<int>(type: "int", nullable: false),
                    DepreciationAccountId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asset_categories", x => x.id);
                    table.CheckConstraint("CK_asset_categories_depreciation_method", "[depreciation_method] IN ('StraightLine', 'DecliningBalance')");
                    table.CheckConstraint("CK_asset_categories_name", "LEN(LTRIM(RTRIM([name]))) > 0");
                    table.CheckConstraint("CK_asset_categories_useful_life", "[useful_life_months] > 0");
                    table.ForeignKey(
                        name: "FK_asset_categories_accounts_AssetAccountId1",
                        column: x => x.AssetAccountId1,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_asset_categories_accounts_DepreciationAccountId1",
                        column: x => x.DepreciationAccountId1,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_asset_categories_accounts_ExpenseAccountId1",
                        column: x => x.ExpenseAccountId1,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_asset_categories_asset_accounts",
                        column: x => x.asset_account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_categories_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_categories_depreciation_accounts",
                        column: x => x.depreciation_account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asset_categories_expense_accounts",
                        column: x => x.expense_account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "bank_accounts",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    account_id = table.Column<int>(type: "int", nullable: false),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    currency_id = table.Column<int>(type: "int", nullable: false),
                    account_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    bank_name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    routing_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    AccountId1 = table.Column<int>(type: "int", nullable: false),
                    CompanyId1 = table.Column<int>(type: "int", nullable: false),
                    CurrencyId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bank_accounts", x => x.id);
                    table.CheckConstraint("CK_bank_accounts_account_number", "LEN(LTRIM(RTRIM([account_number]))) > 0");
                    table.CheckConstraint("CK_bank_accounts_bank_name", "LEN(LTRIM(RTRIM([bank_name]))) > 0");
                    table.CheckConstraint("CK_bank_accounts_routing_number", "[routing_number] IS NULL OR LEN(LTRIM(RTRIM([routing_number]))) > 0");
                    table.ForeignKey(
                        name: "FK_bank_accounts_accounts_AccountId1",
                        column: x => x.AccountId1,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bank_accounts_accounts_account_id",
                        column: x => x.account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bank_accounts_companies_CompanyId1",
                        column: x => x.CompanyId1,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bank_accounts_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bank_accounts_currencies_CurrencyId1",
                        column: x => x.CurrencyId1,
                        principalTable: "currencies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bank_accounts_currencies_currency_id",
                        column: x => x.currency_id,
                        principalTable: "currencies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "budget_lines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    budget_id = table.Column<int>(type: "int", nullable: false),
                    account_id = table.Column<int>(type: "int", nullable: false),
                    accounting_period_id = table.Column<int>(type: "int", nullable: false),
                    amount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    BudgetId1 = table.Column<int>(type: "int", nullable: false),
                    AccountId1 = table.Column<int>(type: "int", nullable: false),
                    AccountingPeriodId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_budget_lines", x => x.Id);
                    table.CheckConstraint("CK_budget_lines_amount", "[amount] >= 0");
                    table.ForeignKey(
                        name: "FK_budget_lines_accounting_periods_AccountingPeriodId1",
                        column: x => x.AccountingPeriodId1,
                        principalTable: "accounting_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_budget_lines_accounting_periods_accounting_period_id",
                        column: x => x.accounting_period_id,
                        principalTable: "accounting_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_budget_lines_accounts_AccountId1",
                        column: x => x.AccountId1,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_budget_lines_accounts_account_id",
                        column: x => x.account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_budget_lines_budgets_BudgetId1",
                        column: x => x.BudgetId1,
                        principalTable: "budgets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_budget_lines_budgets_budget_id",
                        column: x => x.budget_id,
                        principalTable: "budgets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "supplier_payments",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    accounting_period_id = table.Column<int>(type: "int", nullable: false),
                    supplier_id = table.Column<int>(type: "int", nullable: false),
                    amount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    payment_date = table.Column<DateTime>(type: "date", nullable: false),
                    reference_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    AccountingPeriodId1 = table.Column<int>(type: "int", nullable: false),
                    SupplierId1 = table.Column<int>(type: "int", nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supplier_payments", x => x.id);
                    table.CheckConstraint("CK_supplier_payments_amount", "[amount] > 0");
                    table.CheckConstraint("CK_supplier_payments_reference_number", "[reference_number] IS NULL OR LEN(LTRIM(RTRIM([reference_number]))) > 0");
                    table.ForeignKey(
                        name: "FK_supplier_payments_accounting_periods",
                        column: x => x.accounting_period_id,
                        principalTable: "accounting_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supplier_payments_accounting_periods_AccountingPeriodId1",
                        column: x => x.AccountingPeriodId1,
                        principalTable: "accounting_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_supplier_payments_accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_supplier_payments_suppliers",
                        column: x => x.supplier_id,
                        principalTable: "suppliers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supplier_payments_suppliers_SupplierId1",
                        column: x => x.SupplierId1,
                        principalTable: "suppliers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "bill_lines",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    bill_id = table.Column<int>(type: "int", nullable: false),
                    account_id = table.Column<int>(type: "int", nullable: false),
                    tax_rate_id = table.Column<int>(type: "int", nullable: true),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    quantity = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    unit_price = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    amount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    tax_rate_percent = table.Column<decimal>(type: "decimal(7,4)", precision: 7, scale: 4, nullable: false, defaultValue: 0m),
                    tax_amount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    BillId1 = table.Column<int>(type: "int", nullable: false),
                    AccountId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bill_lines", x => x.id);
                    table.CheckConstraint("CK_bill_lines_amount", "[amount] >= 0");
                    table.CheckConstraint("CK_bill_lines_description", "LEN(LTRIM(RTRIM([description]))) > 0");
                    table.CheckConstraint("CK_bill_lines_quantity", "[quantity] > 0");
                    table.CheckConstraint("CK_bill_lines_tax_amount", "[tax_amount] >= 0");
                    table.CheckConstraint("CK_bill_lines_tax_rate_percent", "[tax_rate_percent] BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_bill_lines_unit_price", "[unit_price] >= 0");
                    table.ForeignKey(
                        name: "FK_bill_lines_accounts",
                        column: x => x.account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bill_lines_accounts_AccountId1",
                        column: x => x.AccountId1,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bill_lines_bills",
                        column: x => x.bill_id,
                        principalTable: "bills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bill_lines_bills_BillId1",
                        column: x => x.BillId1,
                        principalTable: "bills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bill_lines_tax_rates",
                        column: x => x.tax_rate_id,
                        principalTable: "tax_rates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "invoice_lines",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    account_id = table.Column<int>(type: "int", nullable: false),
                    invoice_id = table.Column<int>(type: "int", nullable: false),
                    tax_rate_id = table.Column<int>(type: "int", nullable: true),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    quantity = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    unit_price = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    amount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    tax_rate_percent = table.Column<decimal>(type: "decimal(7,4)", precision: 7, scale: 4, nullable: false, defaultValue: 0m),
                    tax_amount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    InvoiceId1 = table.Column<int>(type: "int", nullable: false),
                    AccountId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invoice_lines", x => x.id);
                    table.CheckConstraint("CK_invoice_lines_amount", "[amount] >= 0");
                    table.CheckConstraint("CK_invoice_lines_description", "LEN(LTRIM(RTRIM([description]))) > 0");
                    table.CheckConstraint("CK_invoice_lines_quantity", "[quantity] > 0");
                    table.CheckConstraint("CK_invoice_lines_tax_amount", "[tax_amount] >= 0");
                    table.CheckConstraint("CK_invoice_lines_tax_rate_percent", "[tax_rate_percent] >= 0 AND [tax_rate_percent] <= 100");
                    table.CheckConstraint("CK_invoice_lines_unit_price", "[unit_price] >= 0");
                    table.ForeignKey(
                        name: "FK_invoice_lines_accounts_AccountId1",
                        column: x => x.AccountId1,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_invoice_lines_accounts_account_id",
                        column: x => x.account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_invoice_lines_invoices_InvoiceId1",
                        column: x => x.InvoiceId1,
                        principalTable: "invoices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_invoice_lines_invoices_invoice_id",
                        column: x => x.invoice_id,
                        principalTable: "invoices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_invoice_lines_tax_rates_tax_rate_id",
                        column: x => x.tax_rate_id,
                        principalTable: "tax_rates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "journal_lines",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    journal_entry_id = table.Column<int>(type: "int", nullable: false),
                    account_id = table.Column<int>(type: "int", nullable: false),
                    cost_center_id = table.Column<int>(type: "int", nullable: true),
                    project_id = table.Column<int>(type: "int", nullable: true),
                    tax_rate_id = table.Column<int>(type: "int", nullable: true),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    debit = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false, defaultValue: 0m),
                    credit = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false, defaultValue: 0m),
                    JournalEntryId1 = table.Column<int>(type: "int", nullable: false),
                    AccountId1 = table.Column<int>(type: "int", nullable: false),
                    CostCenterId1 = table.Column<int>(type: "int", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_journal_lines", x => x.id);
                    table.CheckConstraint("CK_journal_lines_amounts", "([debit] > 0 AND [credit] = 0) OR ([credit] > 0 AND [debit] = 0)");
                    table.CheckConstraint("CK_journal_lines_description", "LEN(LTRIM(RTRIM([description]))) > 0");
                    table.ForeignKey(
                        name: "FK_journal_lines_accounts",
                        column: x => x.account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_journal_lines_accounts_AccountId1",
                        column: x => x.AccountId1,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_journal_lines_cost_centers",
                        column: x => x.cost_center_id,
                        principalTable: "cost_centers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_journal_lines_cost_centers_CostCenterId1",
                        column: x => x.CostCenterId1,
                        principalTable: "cost_centers",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_journal_lines_journal_entries",
                        column: x => x.journal_entry_id,
                        principalTable: "journal_entries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_journal_lines_journal_entries_JournalEntryId1",
                        column: x => x.JournalEntryId1,
                        principalTable: "journal_entries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_journal_lines_projects",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_journal_lines_tax_rates",
                        column: x => x.tax_rate_id,
                        principalTable: "tax_rates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fixed_assets",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    acquisition_cost = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    acquisition_date = table.Column<DateTime>(type: "date", nullable: false),
                    asset_category_id = table.Column<int>(type: "int", nullable: false),
                    code = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    salvage_value = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    status = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    CompanyId1 = table.Column<int>(type: "int", nullable: false),
                    AssetCategoryId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fixed_assets", x => x.id);
                    table.CheckConstraint("CK_fixed_assets_acquisition_cost", "[acquisition_cost] > 0");
                    table.CheckConstraint("CK_fixed_assets_code", "LEN(LTRIM(RTRIM([code]))) > 0 AND [code] = UPPER([code]) AND [code] NOT LIKE '%[^A-Z0-9_]%'");
                    table.CheckConstraint("CK_fixed_assets_name", "LEN(LTRIM(RTRIM([name]))) > 0");
                    table.CheckConstraint("CK_fixed_assets_salvage_value", "[salvage_value] >= 0 AND [salvage_value] <= [acquisition_cost]");
                    table.CheckConstraint("CK_fixed_assets_status", "[status] IN ('Active', 'Disposed', 'WrittenOff')");
                    table.ForeignKey(
                        name: "FK_fixed_assets_asset_categories_AssetCategoryId1",
                        column: x => x.AssetCategoryId1,
                        principalTable: "asset_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_fixed_assets_asset_categories_asset_category_id",
                        column: x => x.asset_category_id,
                        principalTable: "asset_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fixed_assets_companies_CompanyId1",
                        column: x => x.CompanyId1,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_fixed_assets_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "bank_statements",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    bank_account_id = table.Column<int>(type: "int", nullable: false),
                    statement_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    opening_balance = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    closing_balance = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    start_date = table.Column<DateTime>(type: "date", nullable: false),
                    end_date = table.Column<DateTime>(type: "date", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bank_statements", x => x.id);
                    table.CheckConstraint("CK_bank_statements_dates", "[end_date] >= [start_date]");
                    table.CheckConstraint("CK_bank_statements_statement_number", "LEN(LTRIM(RTRIM([statement_number]))) > 0");
                    table.ForeignKey(
                        name: "FK_bank_statements_bank_accounts_bank_account_id",
                        column: x => x.bank_account_id,
                        principalTable: "bank_accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "depreciations",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fixed_asset_id = table.Column<int>(type: "int", nullable: false),
                    journal_entry_id = table.Column<int>(type: "int", nullable: false),
                    depreciation_date = table.Column<DateTime>(type: "date", nullable: false),
                    amount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    FixedAssetId1 = table.Column<int>(type: "int", nullable: false),
                    JournalEntryId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_depreciations", x => x.id);
                    table.CheckConstraint("CK_depreciations_amount", "[amount] > 0");
                    table.ForeignKey(
                        name: "FK_depreciations_fixed_assets",
                        column: x => x.fixed_asset_id,
                        principalTable: "fixed_assets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_depreciations_fixed_assets_FixedAssetId1",
                        column: x => x.FixedAssetId1,
                        principalTable: "fixed_assets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_depreciations_journal_entries",
                        column: x => x.journal_entry_id,
                        principalTable: "journal_entries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_depreciations_journal_entries_JournalEntryId1",
                        column: x => x.JournalEntryId1,
                        principalTable: "journal_entries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "bank_statement_lines",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    bank_statement_id = table.Column<int>(type: "int", nullable: false),
                    amount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    reference_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    transaction_date = table.Column<DateTime>(type: "date", nullable: false),
                    value_date = table.Column<DateTime>(type: "date", nullable: false),
                    BankStatementId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bank_statement_lines", x => x.id);
                    table.CheckConstraint("CK_bank_statement_lines_description", "LEN(LTRIM(RTRIM([description]))) > 0");
                    table.CheckConstraint("CK_bank_statement_lines_reference_number", "[reference_number] IS NULL OR LEN(LTRIM(RTRIM([reference_number]))) > 0");
                    table.ForeignKey(
                        name: "FK_bank_statement_lines_bank_statements_BankStatementId1",
                        column: x => x.BankStatementId1,
                        principalTable: "bank_statements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bank_statement_lines_bank_statements_bank_statement_id",
                        column: x => x.bank_statement_id,
                        principalTable: "bank_statements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reconciliations",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    bank_statement_line_id = table.Column<int>(type: "int", nullable: false),
                    journal_line_id = table.Column<int>(type: "int", nullable: false),
                    reconciliation_date = table.Column<DateTime>(type: "date", nullable: false),
                    BankStatementLineId1 = table.Column<int>(type: "int", nullable: false),
                    JournalLineId1 = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_by_id = table.Column<int>(type: "int", nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_by_id = table.Column<int>(type: "int", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by_id = table.Column<int>(type: "int", nullable: true),
                    deleted_on = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reconciliations", x => x.id);
                    table.ForeignKey(
                        name: "FK_reconciliations_bank_statement_lines",
                        column: x => x.bank_statement_line_id,
                        principalTable: "bank_statement_lines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reconciliations_bank_statement_lines_BankStatementLineId1",
                        column: x => x.BankStatementLineId1,
                        principalTable: "bank_statement_lines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reconciliations_journal_lines",
                        column: x => x.journal_line_id,
                        principalTable: "journal_lines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reconciliations_journal_lines_JournalLineId1",
                        column: x => x.JournalLineId1,
                        principalTable: "journal_lines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_account_groups_account_type_id",
                table: "account_groups",
                column: "account_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_account_groups_parent_group_id",
                table: "account_groups",
                column: "parent_group_id");

            migrationBuilder.CreateIndex(
                name: "UQ_account_groups_company_code",
                table: "account_groups",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_account_types_company_code",
                table: "account_types",
                columns: new[] { "company_id", "code" },
                unique: true,
                filter: "[company_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_account_types_system_code",
                table: "account_types",
                column: "code",
                unique: true,
                filter: "[company_id] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_accounting_periods_FiscalYearId1",
                table: "accounting_periods",
                column: "FiscalYearId1");

            migrationBuilder.CreateIndex(
                name: "UQ_accounting_periods_fiscal_year_period_number",
                table: "accounting_periods",
                columns: new[] { "fiscal_year_id", "period_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_accounts_account_group_id",
                table: "accounts",
                column: "account_group_id");

            migrationBuilder.CreateIndex(
                name: "IX_accounts_AccountGroupId1",
                table: "accounts",
                column: "AccountGroupId1");

            migrationBuilder.CreateIndex(
                name: "UQ_accounts_company_code",
                table: "accounts",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_tenant_id",
                table: "AspNetRoles",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_tenant_id",
                table: "AspNetUsers",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_asset_categories_asset_account_id",
                table: "asset_categories",
                column: "asset_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_asset_categories_AssetAccountId1",
                table: "asset_categories",
                column: "AssetAccountId1");

            migrationBuilder.CreateIndex(
                name: "IX_asset_categories_depreciation_account_id",
                table: "asset_categories",
                column: "depreciation_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_asset_categories_DepreciationAccountId1",
                table: "asset_categories",
                column: "DepreciationAccountId1");

            migrationBuilder.CreateIndex(
                name: "IX_asset_categories_expense_account_id",
                table: "asset_categories",
                column: "expense_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_asset_categories_ExpenseAccountId1",
                table: "asset_categories",
                column: "ExpenseAccountId1");

            migrationBuilder.CreateIndex(
                name: "UQ_asset_categories_company_name",
                table: "asset_categories",
                columns: new[] { "company_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_bank_accounts_AccountId1",
                table: "bank_accounts",
                column: "AccountId1");

            migrationBuilder.CreateIndex(
                name: "IX_bank_accounts_company_id",
                table: "bank_accounts",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_bank_accounts_CompanyId1",
                table: "bank_accounts",
                column: "CompanyId1");

            migrationBuilder.CreateIndex(
                name: "IX_bank_accounts_currency_id",
                table: "bank_accounts",
                column: "currency_id");

            migrationBuilder.CreateIndex(
                name: "IX_bank_accounts_CurrencyId1",
                table: "bank_accounts",
                column: "CurrencyId1");

            migrationBuilder.CreateIndex(
                name: "UX_bank_accounts_account_id",
                table: "bank_accounts",
                column: "account_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_bank_statement_lines_bank_statement_id",
                table: "bank_statement_lines",
                column: "bank_statement_id");

            migrationBuilder.CreateIndex(
                name: "IX_bank_statement_lines_BankStatementId1",
                table: "bank_statement_lines",
                column: "BankStatementId1");

            migrationBuilder.CreateIndex(
                name: "UX_bank_statements_account_number",
                table: "bank_statements",
                columns: new[] { "bank_account_id", "statement_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_bill_lines_account_id",
                table: "bill_lines",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_bill_lines_AccountId1",
                table: "bill_lines",
                column: "AccountId1");

            migrationBuilder.CreateIndex(
                name: "IX_bill_lines_bill_id",
                table: "bill_lines",
                column: "bill_id");

            migrationBuilder.CreateIndex(
                name: "IX_bill_lines_BillId1",
                table: "bill_lines",
                column: "BillId1");

            migrationBuilder.CreateIndex(
                name: "IX_bill_lines_tax_rate_id",
                table: "bill_lines",
                column: "tax_rate_id");

            migrationBuilder.CreateIndex(
                name: "IX_bills_AccountingPeriodId1",
                table: "bills",
                column: "AccountingPeriodId1");

            migrationBuilder.CreateIndex(
                name: "IX_bills_supplier_id",
                table: "bills",
                column: "supplier_id");

            migrationBuilder.CreateIndex(
                name: "IX_bills_SupplierId1",
                table: "bills",
                column: "SupplierId1");

            migrationBuilder.CreateIndex(
                name: "UQ_bills_period_number",
                table: "bills",
                columns: new[] { "accounting_period_id", "bill_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_budget_lines_account_id",
                table: "budget_lines",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_budget_lines_AccountId1",
                table: "budget_lines",
                column: "AccountId1");

            migrationBuilder.CreateIndex(
                name: "IX_budget_lines_accounting_period_id",
                table: "budget_lines",
                column: "accounting_period_id");

            migrationBuilder.CreateIndex(
                name: "IX_budget_lines_AccountingPeriodId1",
                table: "budget_lines",
                column: "AccountingPeriodId1");

            migrationBuilder.CreateIndex(
                name: "IX_budget_lines_BudgetId1",
                table: "budget_lines",
                column: "BudgetId1");

            migrationBuilder.CreateIndex(
                name: "UQ_budget_lines_budget_account_period",
                table: "budget_lines",
                columns: new[] { "budget_id", "account_id", "accounting_period_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_budgets_CompanyId1",
                table: "budgets",
                column: "CompanyId1");

            migrationBuilder.CreateIndex(
                name: "IX_budgets_fiscal_year_id",
                table: "budgets",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_budgets_FiscalYearId1",
                table: "budgets",
                column: "FiscalYearId1");

            migrationBuilder.CreateIndex(
                name: "UQ_budgets_company_fiscal_year_name",
                table: "budgets",
                columns: new[] { "company_id", "fiscal_year_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_client_payments_accounting_period_id",
                table: "client_payments",
                column: "accounting_period_id");

            migrationBuilder.CreateIndex(
                name: "IX_client_payments_AccountingPeriodId1",
                table: "client_payments",
                column: "AccountingPeriodId1");

            migrationBuilder.CreateIndex(
                name: "IX_client_payments_client_id",
                table: "client_payments",
                column: "client_id");

            migrationBuilder.CreateIndex(
                name: "IX_client_payments_ClientId1",
                table: "client_payments",
                column: "ClientId1");

            migrationBuilder.CreateIndex(
                name: "IX_clients_company_id",
                table: "clients",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_companies_default_currency_id",
                table: "companies",
                column: "default_currency_id");

            migrationBuilder.CreateIndex(
                name: "IX_companies_tenant_id",
                table: "companies",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_company_currencies_CompanyId1",
                table: "company_currencies",
                column: "CompanyId1");

            migrationBuilder.CreateIndex(
                name: "IX_company_currencies_currency_id",
                table: "company_currencies",
                column: "currency_id");

            migrationBuilder.CreateIndex(
                name: "IX_company_currencies_CurrencyId1",
                table: "company_currencies",
                column: "CurrencyId1");

            migrationBuilder.CreateIndex(
                name: "IX_cost_centers_CompanyId1",
                table: "cost_centers",
                column: "CompanyId1");

            migrationBuilder.CreateIndex(
                name: "UQ_cost_centers_company_code",
                table: "cost_centers",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_currencies_code",
                table: "currencies",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_depreciations_fixed_asset_id",
                table: "depreciations",
                column: "fixed_asset_id");

            migrationBuilder.CreateIndex(
                name: "IX_depreciations_FixedAssetId1",
                table: "depreciations",
                column: "FixedAssetId1");

            migrationBuilder.CreateIndex(
                name: "IX_depreciations_JournalEntryId1",
                table: "depreciations",
                column: "JournalEntryId1");

            migrationBuilder.CreateIndex(
                name: "UX_depreciations_journal_entry_id",
                table: "depreciations",
                column: "journal_entry_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_features_code",
                table: "features",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_fiscal_years_company_start_date",
                table: "fiscal_years",
                columns: new[] { "company_id", "start_date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_fixed_assets_asset_category_id",
                table: "fixed_assets",
                column: "asset_category_id");

            migrationBuilder.CreateIndex(
                name: "IX_fixed_assets_AssetCategoryId1",
                table: "fixed_assets",
                column: "AssetCategoryId1");

            migrationBuilder.CreateIndex(
                name: "IX_fixed_assets_CompanyId1",
                table: "fixed_assets",
                column: "CompanyId1");

            migrationBuilder.CreateIndex(
                name: "UQ_fixed_assets_company_code",
                table: "fixed_assets",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_invoice_lines_account_id",
                table: "invoice_lines",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_lines_AccountId1",
                table: "invoice_lines",
                column: "AccountId1");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_lines_invoice_id",
                table: "invoice_lines",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_lines_InvoiceId1",
                table: "invoice_lines",
                column: "InvoiceId1");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_lines_tax_rate_id",
                table: "invoice_lines",
                column: "tax_rate_id");

            migrationBuilder.CreateIndex(
                name: "IX_invoices_AccountingPeriodId1",
                table: "invoices",
                column: "AccountingPeriodId1");

            migrationBuilder.CreateIndex(
                name: "IX_invoices_client_id",
                table: "invoices",
                column: "client_id");

            migrationBuilder.CreateIndex(
                name: "IX_invoices_ClientId1",
                table: "invoices",
                column: "ClientId1");

            migrationBuilder.CreateIndex(
                name: "UQ_invoices_period_number",
                table: "invoices",
                columns: new[] { "accounting_period_id", "invoice_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_journal_entries_accounting_period_id",
                table: "journal_entries",
                column: "accounting_period_id");

            migrationBuilder.CreateIndex(
                name: "IX_journal_entries_AccountingPeriodId1",
                table: "journal_entries",
                column: "AccountingPeriodId1");

            migrationBuilder.CreateIndex(
                name: "IX_journal_entries_journal_id",
                table: "journal_entries",
                column: "journal_id");

            migrationBuilder.CreateIndex(
                name: "IX_journal_entries_JournalId1",
                table: "journal_entries",
                column: "JournalId1");

            migrationBuilder.CreateIndex(
                name: "IX_journal_lines_account_id",
                table: "journal_lines",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_journal_lines_AccountId1",
                table: "journal_lines",
                column: "AccountId1");

            migrationBuilder.CreateIndex(
                name: "IX_journal_lines_cost_center_id",
                table: "journal_lines",
                column: "cost_center_id");

            migrationBuilder.CreateIndex(
                name: "IX_journal_lines_CostCenterId1",
                table: "journal_lines",
                column: "CostCenterId1");

            migrationBuilder.CreateIndex(
                name: "IX_journal_lines_journal_entry_id",
                table: "journal_lines",
                column: "journal_entry_id");

            migrationBuilder.CreateIndex(
                name: "IX_journal_lines_JournalEntryId1",
                table: "journal_lines",
                column: "JournalEntryId1");

            migrationBuilder.CreateIndex(
                name: "IX_journal_lines_project_id",
                table: "journal_lines",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "IX_journal_lines_tax_rate_id",
                table: "journal_lines",
                column: "tax_rate_id");

            migrationBuilder.CreateIndex(
                name: "IX_journals_CompanyId1",
                table: "journals",
                column: "CompanyId1");

            migrationBuilder.CreateIndex(
                name: "UQ_journals_company_code",
                table: "journals",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_plan_features_feature_id",
                table: "plan_features",
                column: "feature_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_features_FeatureId1",
                table: "plan_features",
                column: "FeatureId1");

            migrationBuilder.CreateIndex(
                name: "IX_plan_features_PlanId1",
                table: "plan_features",
                column: "PlanId1");

            migrationBuilder.CreateIndex(
                name: "UQ_plan_features",
                table: "plan_features",
                columns: new[] { "plan_id", "feature_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_plans_currency_id",
                table: "plans",
                column: "currency_id");

            migrationBuilder.CreateIndex(
                name: "UQ_plans_code",
                table: "plans",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_projects_CompanyId1",
                table: "projects",
                column: "CompanyId1");

            migrationBuilder.CreateIndex(
                name: "UQ_projects_company_code",
                table: "projects",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_reconciliations_BankStatementLineId1",
                table: "reconciliations",
                column: "BankStatementLineId1");

            migrationBuilder.CreateIndex(
                name: "IX_reconciliations_JournalLineId1",
                table: "reconciliations",
                column: "JournalLineId1");

            migrationBuilder.CreateIndex(
                name: "UX_reconciliations_bank_statement_line_id",
                table: "reconciliations",
                column: "bank_statement_line_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_reconciliations_journal_line_id",
                table: "reconciliations",
                column: "journal_line_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_subscriptions_currency_id",
                table: "subscriptions",
                column: "currency_id");

            migrationBuilder.CreateIndex(
                name: "IX_subscriptions_CurrencyId1",
                table: "subscriptions",
                column: "CurrencyId1");

            migrationBuilder.CreateIndex(
                name: "IX_subscriptions_plan_id",
                table: "subscriptions",
                column: "plan_id");

            migrationBuilder.CreateIndex(
                name: "IX_subscriptions_PlanId1",
                table: "subscriptions",
                column: "PlanId1");

            migrationBuilder.CreateIndex(
                name: "IX_subscriptions_TenantId1",
                table: "subscriptions",
                column: "TenantId1");

            migrationBuilder.CreateIndex(
                name: "UX_subscriptions_tenant_current",
                table: "subscriptions",
                column: "tenant_id",
                unique: true,
                filter: "[status] NOT IN ('Cancelled', 'Expired')");

            migrationBuilder.CreateIndex(
                name: "IX_supplier_payments_AccountId",
                table: "supplier_payments",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_supplier_payments_accounting_period_id",
                table: "supplier_payments",
                column: "accounting_period_id");

            migrationBuilder.CreateIndex(
                name: "IX_supplier_payments_AccountingPeriodId1",
                table: "supplier_payments",
                column: "AccountingPeriodId1");

            migrationBuilder.CreateIndex(
                name: "IX_supplier_payments_supplier_id",
                table: "supplier_payments",
                column: "supplier_id");

            migrationBuilder.CreateIndex(
                name: "IX_supplier_payments_SupplierId1",
                table: "supplier_payments",
                column: "SupplierId1");

            migrationBuilder.CreateIndex(
                name: "IX_suppliers_company_id",
                table: "suppliers",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_suppliers_CompanyId1",
                table: "suppliers",
                column: "CompanyId1");

            migrationBuilder.CreateIndex(
                name: "IX_tax_rates_company_id",
                table: "tax_rates",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_tax_rates_CompanyId1",
                table: "tax_rates",
                column: "CompanyId1");

            migrationBuilder.CreateIndex(
                name: "UQ_tenants_code",
                table: "tenants",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_tenants_domain",
                table: "tenants",
                column: "domain",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "bill_lines");

            migrationBuilder.DropTable(
                name: "budget_lines");

            migrationBuilder.DropTable(
                name: "client_payments");

            migrationBuilder.DropTable(
                name: "company_currencies");

            migrationBuilder.DropTable(
                name: "depreciations");

            migrationBuilder.DropTable(
                name: "invoice_lines");

            migrationBuilder.DropTable(
                name: "plan_features");

            migrationBuilder.DropTable(
                name: "reconciliations");

            migrationBuilder.DropTable(
                name: "subscriptions");

            migrationBuilder.DropTable(
                name: "supplier_payments");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "bills");

            migrationBuilder.DropTable(
                name: "budgets");

            migrationBuilder.DropTable(
                name: "fixed_assets");

            migrationBuilder.DropTable(
                name: "invoices");

            migrationBuilder.DropTable(
                name: "features");

            migrationBuilder.DropTable(
                name: "bank_statement_lines");

            migrationBuilder.DropTable(
                name: "journal_lines");

            migrationBuilder.DropTable(
                name: "plans");

            migrationBuilder.DropTable(
                name: "suppliers");

            migrationBuilder.DropTable(
                name: "asset_categories");

            migrationBuilder.DropTable(
                name: "clients");

            migrationBuilder.DropTable(
                name: "bank_statements");

            migrationBuilder.DropTable(
                name: "cost_centers");

            migrationBuilder.DropTable(
                name: "journal_entries");

            migrationBuilder.DropTable(
                name: "projects");

            migrationBuilder.DropTable(
                name: "tax_rates");

            migrationBuilder.DropTable(
                name: "bank_accounts");

            migrationBuilder.DropTable(
                name: "accounting_periods");

            migrationBuilder.DropTable(
                name: "journals");

            migrationBuilder.DropTable(
                name: "accounts");

            migrationBuilder.DropTable(
                name: "fiscal_years");

            migrationBuilder.DropTable(
                name: "account_groups");

            migrationBuilder.DropTable(
                name: "account_types");

            migrationBuilder.DropTable(
                name: "companies");

            migrationBuilder.DropTable(
                name: "currencies");

            migrationBuilder.DropTable(
                name: "tenants");
        }
    }
}
