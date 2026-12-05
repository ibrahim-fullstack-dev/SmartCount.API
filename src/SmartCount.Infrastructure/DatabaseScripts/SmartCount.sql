-- Accounting Ledger Database (accounting-ledger-database) v1 — mssql
-- Synthetic sample data, CC0-1.0. Deterministic: the same spec and seed produce this byte for byte.
-- seed: catalogue:accounting-ledger-database
-- Tables in dependency order; foreign keys are added after the data.

BEGIN TRANSACTION;


-- =====================================================
-- 1. TENANTS
-- =====================================================

CREATE TABLE [tenants]
(
    [id] int IDENTITY(1,1) NOT NULL,

    -- Tenant Properties
    [code] nvarchar(36) NOT NULL,
    [name] nvarchar(120) NOT NULL,
    [domain] nvarchar(255) NOT NULL,

    [is_active] bit NOT NULL DEFAULT 1,
    [is_suspended] bit NOT NULL DEFAULT 0,

    -- BaseEntity Properties
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity Properties
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),

    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,

    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_tenants]
        PRIMARY KEY ([id]),

    CONSTRAINT [UQ_tenants_code]
        UNIQUE ([code]),

    CONSTRAINT [UQ_tenants_domain]
        UNIQUE ([domain]),

    CONSTRAINT [CK_tenants_code]
        CHECK (LEN(LTRIM(RTRIM([code]))) > 0),

    CONSTRAINT [CK_tenants_name]
        CHECK (LEN(LTRIM(RTRIM([name]))) > 0),

    CONSTRAINT [CK_tenants_domain]
        CHECK (LEN(LTRIM(RTRIM([domain]))) > 0),

    CONSTRAINT [CK_tenants_suspension]
        CHECK ([is_suspended] = 0 OR [is_active] = 1)
);


-- =====================================================
-- 2. CURRENCIES
-- =====================================================


CREATE TABLE [currencies]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [code] nvarchar(3) NOT NULL,
    [name_ar] nvarchar(120) NOT NULL,
    [name_en] nvarchar(120) NOT NULL,
    [symbol] nvarchar(10) NULL,

    [decimal_places] tinyint NOT NULL DEFAULT 2,
    [is_system] bit NOT NULL DEFAULT 0,
    [is_active] bit NOT NULL DEFAULT 1,

    CONSTRAINT [PK_currencies]
        PRIMARY KEY ([id]),

    CONSTRAINT [UQ_currencies_code]
        UNIQUE ([code]),

    CONSTRAINT [CK_currencies_decimal_places]
        CHECK ([decimal_places] BETWEEN 0 AND 4),

    CONSTRAINT [CK_currencies_code]
        CHECK (
            LEN([code]) = 3
            AND [code] NOT LIKE '%[^A-Z]%'
        ),

    CONSTRAINT [CK_currencies_name_ar]
        CHECK (LEN(LTRIM(RTRIM([name_ar]))) > 0),

    CONSTRAINT [CK_currencies_name_en]
        CHECK (LEN(LTRIM(RTRIM([name_en]))) > 0)
);



-- =====================================================
-- 3. COMPANIES
-- =====================================================

CREATE TABLE [companies]
(
    [id] int IDENTITY(1,1) NOT NULL,

    -- Company Properties
    [tenant_id] int NOT NULL,
    [default_currency_id] int NOT NULL,

    [name] nvarchar(80) NOT NULL,
    [address] nvarchar(250) NULL,
    [registration_number] nvarchar(36) NULL,
    [tax_number] nvarchar(36) NULL,

    [is_active] bit NOT NULL
        CONSTRAINT [DF_companies_is_active] DEFAULT 1,

    -- BaseEntity Properties
    [is_deleted] bit NOT NULL
        CONSTRAINT [DF_companies_is_deleted] DEFAULT 0,

    [row_version] rowversion NOT NULL,

    -- AuditableEntity Properties
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL
        CONSTRAINT [DF_companies_created_on] DEFAULT SYSUTCDATETIME(),

    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,

    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_companies]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_companies_tenants]
        FOREIGN KEY ([tenant_id])
        REFERENCES [tenants]([id])
        ON DELETE NO ACTION,

    CONSTRAINT [FK_companies_currencies]
        FOREIGN KEY ([default_currency_id])
        REFERENCES [currencies]([id])
        ON DELETE NO ACTION,

    CONSTRAINT [CK_companies_name]
        CHECK (LEN(LTRIM(RTRIM([name]))) > 0)
);

CREATE INDEX [IX_companies_tenant_id]
    ON [companies]([tenant_id]);

-- =====================================================
-- 4. FEATURES
-- =====================================================

CREATE TABLE [features]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [code] nvarchar(50) NOT NULL,
    [name] nvarchar(120) NOT NULL,
    [description] nvarchar(500) NULL,

    [is_active] bit NOT NULL DEFAULT 1,

    CONSTRAINT [PK_features]
        PRIMARY KEY ([id]),

    CONSTRAINT [UQ_features_code]
        UNIQUE ([code]),

    CONSTRAINT [CK_features_code]
        CHECK (
        LEN(LTRIM(RTRIM([code]))) > 0
        AND [code] = UPPER([code])
        AND [code] NOT LIKE '%[^A-Z0-9_]%'
    ),

    CONSTRAINT [CK_features_name]
        CHECK (LEN(LTRIM(RTRIM([name]))) > 0)
);


-- =====================================================
-- 5. PLANS
-- =====================================================



CREATE TABLE [plans]
(
    [id] int IDENTITY(1,1) NOT NULL,

    -- Plan Properties
    [code] nvarchar(36) NOT NULL,
    [name] nvarchar(120) NOT NULL,
    [description] nvarchar(500) NULL,

    [monthly_price] decimal(18,4) NOT NULL,
    [yearly_price] decimal(18,4) NOT NULL,

    [currency_id] int NOT NULL,

    [is_active] bit NOT NULL DEFAULT 1,

    CONSTRAINT [PK_plans]
        PRIMARY KEY ([id]),

    CONSTRAINT [UQ_plans_code]
        UNIQUE ([code]),

    CONSTRAINT [FK_plans_currencies]
        FOREIGN KEY ([currency_id])
        REFERENCES [currencies]([id]),

    CONSTRAINT [CK_plans_code]
        CHECK (
            LEN(LTRIM(RTRIM([code]))) > 0
            AND [code] = UPPER([code])
            AND [code] NOT LIKE '%[^A-Z0-9_]%'
        ),

    CONSTRAINT [CK_plans_name]
        CHECK (LEN(LTRIM(RTRIM([name]))) > 0),

    CONSTRAINT [CK_plans_monthly_price]
        CHECK ([monthly_price] >= 0),

    CONSTRAINT [CK_plans_yearly_price]
        CHECK ([yearly_price] >= 0)
);

CREATE INDEX [IX_plans_currency_id]
    ON [plans]([currency_id]);

-- =====================================================
-- 6. PLAN FEATURES
-- =====================================================

CREATE TABLE [plan_features]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [plan_id] int NOT NULL,
    [feature_id] int NOT NULL,

    [is_enabled] bit NOT NULL DEFAULT 1,
    [limit_value] int NULL,

    CONSTRAINT [PK_plan_features]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_plan_features_plans]
        FOREIGN KEY ([plan_id])
        REFERENCES [plans]([id]),

    CONSTRAINT [FK_plan_features_features]
        FOREIGN KEY ([feature_id])
        REFERENCES [features]([id]),

    CONSTRAINT [UQ_plan_features]
        UNIQUE ([plan_id], [feature_id]),

    CONSTRAINT [CK_plan_features_limit]
        CHECK ([limit_value] IS NULL OR [limit_value] >= 0)
);

CREATE INDEX [IX_plan_features_feature_id]
    ON [plan_features]([feature_id]);


-- =====================================================
-- 7. SUBSCRIPTIONS
-- =====================================================


CREATE TABLE [subscriptions]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [tenant_id] int NOT NULL,
    [plan_id] int NOT NULL,
    [currency_id] int NOT NULL,

    [status] nvarchar(12) NOT NULL,
    [price] decimal(18,4) NOT NULL,
    [billing_cycle] nvarchar(10) NOT NULL,

    [start_date] datetime2 NOT NULL,
    [current_period_start] datetime2 NOT NULL,
    [current_period_end] datetime2 NOT NULL,
    [trial_ends_on] datetime2 NULL,

    [cancel_at_period_end] bit NOT NULL DEFAULT 0,
    [cancelled_on] datetime2 NULL,

    CONSTRAINT [PK_subscriptions]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_subscriptions_tenants]
        FOREIGN KEY ([tenant_id])
        REFERENCES [tenants]([id]),

    CONSTRAINT [FK_subscriptions_plans]
        FOREIGN KEY ([plan_id])
        REFERENCES [plans]([id]),

    CONSTRAINT [FK_subscriptions_currencies]
        FOREIGN KEY ([currency_id])
        REFERENCES [currencies]([id]),

    CONSTRAINT [CK_subscriptions_status]
        CHECK ([status] IN
        ('Trialing', 'Active', 'PastDue', 'Cancelled', 'Expired')),

    CONSTRAINT [CK_subscriptions_billing_cycle]
        CHECK ([billing_cycle] IN ('Monthly', 'Yearly')),

    CONSTRAINT [CK_subscriptions_price]
        CHECK ([price] >= 0),

    CONSTRAINT [CK_subscriptions_period]
        CHECK ([current_period_end] > [current_period_start]),

    CONSTRAINT [CK_subscriptions_period_start]
        CHECK ([current_period_start] >= [start_date]),

    CONSTRAINT [CK_subscriptions_trial_end]
        CHECK (
            [trial_ends_on] IS NULL
            OR [trial_ends_on] > [start_date]
        ),

    CONSTRAINT [CK_subscriptions_cancelled_on]
        CHECK (
            ([status] = 'Cancelled' AND [cancelled_on] IS NOT NULL)
            OR
            ([status] <> 'Cancelled' AND [cancelled_on] IS NULL)
        ),

    CONSTRAINT [CK_subscriptions_cancel_at_period_end]
        CHECK (
            [cancel_at_period_end] = 0
            OR [status] NOT IN ('Cancelled', 'Expired')
        )
);

CREATE INDEX [IX_subscriptions_tenant_id]
    ON [subscriptions]([tenant_id]);

CREATE UNIQUE INDEX [UX_subscriptions_tenant_current]
    ON [subscriptions]([tenant_id])
    WHERE [status] NOT IN ('Cancelled', 'Expired');



-- =====================================================
-- 8. COMPANY CURRENCIES
-- =====================================================

CREATE TABLE [company_currencies]
(
    [company_id] int NOT NULL,
    [currency_id] int NOT NULL,

    CONSTRAINT [PK_company_currencies]
        PRIMARY KEY ([company_id], [currency_id]),

    CONSTRAINT [FK_company_currencies_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [FK_company_currencies_currencies]
        FOREIGN KEY ([currency_id])
        REFERENCES [currencies]([id])
);

CREATE INDEX [IX_company_currencies_currency_id]
    ON [company_currencies]([currency_id]);

CREATE TABLE [account_types]
(
    [id] int IDENTITY(1,1) NOT NULL,
    [company_id] int NULL,

    [code] nvarchar(20) NOT NULL,
    [name_ar] nvarchar(120) NOT NULL,
    [name_en] nvarchar(120) NOT NULL,
    [normal_balance] nvarchar(6) NOT NULL,
    [financial_statement] nvarchar(20) NOT NULL,

    [is_system] bit NOT NULL DEFAULT 0,
    [is_active] bit NOT NULL DEFAULT 1,

    CONSTRAINT [PK_account_types]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_account_types_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [CK_account_types_code]
        CHECK (
            LEN(LTRIM(RTRIM([code]))) > 0
            AND [code] = UPPER([code])
            AND [code] NOT LIKE '%[^A-Z0-9_]%'
        ),

    CONSTRAINT [CK_account_types_name_ar]
        CHECK (LEN(LTRIM(RTRIM([name_ar]))) > 0),

    CONSTRAINT [CK_account_types_name_en]
        CHECK (LEN(LTRIM(RTRIM([name_en]))) > 0),

    CONSTRAINT [CK_account_types_normal_balance]
        CHECK ([normal_balance] IN ('Debit', 'Credit')),

    CONSTRAINT [CK_account_types_financial_statement]
        CHECK ([financial_statement] IN ('BalanceSheet', 'IncomeStatement')),

    CONSTRAINT [CK_account_types_system]
        CHECK (
            ([is_system] = 1 AND [company_id] IS NULL)
            OR
            ([is_system] = 0 AND [company_id] IS NOT NULL)
        )
);

CREATE UNIQUE INDEX [UX_account_types_system_code]
    ON [account_types]([code])
    WHERE [company_id] IS NULL;

CREATE UNIQUE INDEX [UX_account_types_company_code]
    ON [account_types]([company_id], [code])
    WHERE [company_id] IS NOT NULL;

CREATE TABLE [account_groups]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [company_id] int NOT NULL,
    [account_type_id] int NOT NULL,

    [name] nvarchar(80) NOT NULL,
    [code] nvarchar(20) NOT NULL,
    [parent_group_id] int NULL,

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NULL,

    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,

    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_account_groups]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_account_groups_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [FK_account_groups_account_types]
        FOREIGN KEY ([account_type_id])
        REFERENCES [account_types]([id]),

    CONSTRAINT [FK_account_groups_parent_groups]
        FOREIGN KEY ([parent_group_id])
        REFERENCES [account_groups]([id]),

    CONSTRAINT [UQ_account_groups_company_code]
        UNIQUE ([company_id], [code]),

    CONSTRAINT [CK_account_groups_name]
        CHECK (LEN(LTRIM(RTRIM([name]))) > 0),

    CONSTRAINT [CK_account_groups_code]
        CHECK (
            LEN(LTRIM(RTRIM([code]))) > 0
            AND [code] = UPPER([code])
            AND [code] NOT LIKE '%[^A-Z0-9_]%'
        ),

    CONSTRAINT [CK_account_groups_parent]
        CHECK ([parent_group_id] IS NULL OR [parent_group_id] <> [id])
);

CREATE INDEX [IX_account_groups_account_type_id]
    ON [account_groups]([account_type_id]);

CREATE INDEX [IX_account_groups_parent_group_id]
    ON [account_groups]([parent_group_id]);

CREATE TABLE [accounts]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [account_group_id] int NOT NULL,
    [company_id] int NOT NULL,

    [name] nvarchar(120) NOT NULL,
    [code] nvarchar(20) NOT NULL,
    [description] nvarchar(500) NULL,
    [is_active] bit NOT NULL DEFAULT 1,

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NULL,

    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,

    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_accounts]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_accounts_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [FK_accounts_account_groups]
        FOREIGN KEY ([account_group_id])
        REFERENCES [account_groups]([id]),

     -- Leftmost Prefix
    CONSTRAINT [UQ_accounts_company_code]
        UNIQUE ([company_id], [code]),

    CONSTRAINT [CK_accounts_name]
        CHECK (LEN(LTRIM(RTRIM([name]))) > 0),

    CONSTRAINT [CK_accounts_code]
        CHECK (
            LEN(LTRIM(RTRIM([code]))) > 0
            AND [code] = UPPER([code])
            AND [code] NOT LIKE '%[^A-Z0-9_]%'
        )
);

CREATE INDEX [IX_accounts_account_group_id]
    ON [accounts]([account_group_id]);

CREATE TABLE [asset_categories]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [company_id] int NOT NULL,
    [asset_account_id] int NOT NULL,
    [depreciation_account_id] int NOT NULL,
    [expense_account_id] int NOT NULL,

    [name] nvarchar(120) NOT NULL,
    [depreciation_method] nvarchar(36) NOT NULL,
    [useful_life_months] int NOT NULL,

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NULL,
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_asset_categories]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_asset_categories_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [FK_asset_categories_asset_accounts]
        FOREIGN KEY ([asset_account_id])
        REFERENCES [accounts]([id]),

    CONSTRAINT [FK_asset_categories_depreciation_accounts]
        FOREIGN KEY ([depreciation_account_id])
        REFERENCES [accounts]([id]),

    CONSTRAINT [FK_asset_categories_expense_accounts]
        FOREIGN KEY ([expense_account_id])
        REFERENCES [accounts]([id]),

    CONSTRAINT [UQ_asset_categories_company_name]
        UNIQUE ([company_id], [name]),

    CONSTRAINT [CK_asset_categories_name]
        CHECK (LEN(LTRIM(RTRIM([name]))) > 0),

    CONSTRAINT [CK_asset_categories_useful_life]
        CHECK ([useful_life_months] > 0),

    CONSTRAINT [CK_asset_categories_depreciation_method]
        CHECK ([depreciation_method] IN (
            'StraightLine',
            'DecliningBalance'
        ))
);


CREATE TABLE [bank_accounts]
(
    [id] int IDENTITY(1,1) NOT NULL,

    -- Bank Account Properties
    [account_id] int NOT NULL,
    [company_id] int NOT NULL,
    [account_number] nvarchar(36) NOT NULL,
    [bank_name] nvarchar(80) NOT NULL,
    [currency_id] int NOT NULL,
    [routing_number] nvarchar(36) NULL,

    -- BaseEntity Properties
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity Properties
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_bank_accounts]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_bank_accounts_accounts]
        FOREIGN KEY ([account_id])
        REFERENCES [accounts]([id]),

    CONSTRAINT [FK_bank_accounts_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [FK_bank_accounts_currencies]
        FOREIGN KEY ([currency_id])
        REFERENCES [currencies]([id]),

    CONSTRAINT [CK_bank_accounts_account_number]
        CHECK (LEN(LTRIM(RTRIM([account_number]))) > 0),

    CONSTRAINT [CK_bank_accounts_bank_name]
        CHECK (LEN(LTRIM(RTRIM([bank_name]))) > 0),

    CONSTRAINT [CK_bank_accounts_routing_number]
        CHECK (
            [routing_number] IS NULL
            OR LEN(LTRIM(RTRIM([routing_number]))) > 0
        )
);

CREATE INDEX [IX_bank_accounts_company_id]
    ON [bank_accounts]([company_id]);

CREATE INDEX [IX_bank_accounts_currency_id]
    ON [bank_accounts]([currency_id]);

CREATE UNIQUE INDEX [UX_bank_accounts_account_id]
    ON [bank_accounts]([account_id]);


CREATE TABLE [bank_statements]
(
    [id] int IDENTITY(1,1) NOT NULL,

    -- Bank Statement Properties
    [bank_account_id] int NOT NULL,
    [statement_number] nvarchar(36) NOT NULL,

    [start_date] date NOT NULL,
    [end_date] date NOT NULL,

    [opening_balance] decimal(18,4) NOT NULL,
    [closing_balance] decimal(18,4) NOT NULL,

    -- BaseEntity Properties
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity Properties
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),

    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,

    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_bank_statements]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_bank_statements_bank_accounts]
        FOREIGN KEY ([bank_account_id])
        REFERENCES [bank_accounts]([id]),

    CONSTRAINT [CK_bank_statements_statement_number]
        CHECK (LEN(LTRIM(RTRIM([statement_number]))) > 0),

    CONSTRAINT [CK_bank_statements_dates]
        CHECK ([end_date] >= [start_date])
);

CREATE UNIQUE INDEX [UX_bank_statements_account_number]
    ON [bank_statements]([bank_account_id], [statement_number]);


CREATE TABLE [bank_statement_lines]
(
    [id] int IDENTITY(1,1) NOT NULL,

    -- Bank Statement Line Properties
    [bank_statement_id] int NOT NULL,
    [transaction_date] date NOT NULL,
    [value_date] date NOT NULL,
    [amount] decimal(18,4) NOT NULL,
    [description] nvarchar(500) NOT NULL,
    [reference_number] nvarchar(36) NULL,

    -- BaseEntity
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_bank_statement_lines]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_bank_statement_lines_bank_statements]
        FOREIGN KEY ([bank_statement_id])
        REFERENCES [bank_statements]([id]),

    CONSTRAINT [CK_bank_statement_lines_description]
        CHECK (LEN(LTRIM(RTRIM([description]))) > 0),

    CONSTRAINT [CK_bank_statement_lines_reference_number]
        CHECK (
            [reference_number] IS NULL
            OR LEN(LTRIM(RTRIM([reference_number]))) > 0
        )
);

CREATE INDEX [IX_bank_statement_lines_bank_statement_id]
    ON [bank_statement_lines]([bank_statement_id]);



CREATE TABLE [cost_centers]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [company_id] int NOT NULL,
    [code] nvarchar(9) NOT NULL,
    [name] nvarchar(120) NOT NULL,

    -- BaseEntity
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_cost_centers]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_cost_centers_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [UQ_cost_centers_company_code]
        UNIQUE ([company_id], [code]),

    CONSTRAINT [CK_cost_centers_code]
        CHECK (
            LEN(TRIM([code])) > 0
            AND [code] = UPPER([code])
            AND [code] NOT LIKE '%[^A-Z0-9_]%'
        ),

    CONSTRAINT [CK_cost_centers_name]
        CHECK (LEN(TRIM([name])) > 0)
);


CREATE TABLE [clients]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [company_id] int NOT NULL,

    [name] nvarchar(120) NOT NULL,
    [address] nvarchar(500) NULL,
    [email] nvarchar(120) NULL,
    [phone] nvarchar(24) NULL,
    [tax_number] nvarchar(36) NULL,

    -- BaseEntity
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_clients]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_clients_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [CK_clients_name]
        CHECK (LEN(TRIM([name])) > 0),

    CONSTRAINT [CK_clients_email]
        CHECK ([email] IS NULL OR LEN(TRIM([email])) > 0),

    CONSTRAINT [CK_clients_phone]
        CHECK ([phone] IS NULL OR LEN(TRIM([phone])) > 0)
);

CREATE INDEX [IX_clients_company_id]
    ON [clients]([company_id]);




CREATE TABLE [fiscal_years]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [company_id] int NOT NULL,
    [start_date] date NOT NULL,
    [end_date] date NOT NULL,
    [is_closed] bit NOT NULL DEFAULT 0,

    -- BaseEntity
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_fiscal_years]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_fiscal_years_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [CK_fiscal_years_date_range]
        CHECK ([end_date] >= [start_date]),

    CONSTRAINT [UQ_fiscal_years_company_start_date]
        UNIQUE ([company_id], [start_date])
);



CREATE TABLE [accounting_periods] (
    [id] int IDENTITY(1,1) PRIMARY KEY,

    [fiscal_year_id] int NOT NULL,
    [period_number] int NOT NULL,
    [start_date] date NOT NULL,
    [end_date] date NOT NULL,
    [is_closed] bit NOT NULL DEFAULT 0,

    -- BaseEntity
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [FK_accounting_periods_fiscal_years]
        FOREIGN KEY ([fiscal_year_id])
        REFERENCES [fiscal_years]([id]),

    CONSTRAINT [CK_accounting_periods_period_number]
        CHECK ([period_number] > 0),

    CONSTRAINT [CK_accounting_periods_date_range]
        CHECK ([end_date] >= [start_date]),

    CONSTRAINT [UQ_accounting_periods_fiscal_year_period_number]
        UNIQUE ([fiscal_year_id], [period_number])
);


CREATE TABLE [budgets]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [company_id] int NOT NULL,
    [fiscal_year_id] int NOT NULL,
    [name] nvarchar(120) NOT NULL,

    -- BaseEntity
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_budgets]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_budgets_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [FK_budgets_fiscal_years]
        FOREIGN KEY ([fiscal_year_id])
        REFERENCES [fiscal_years]([id]),

    CONSTRAINT [CK_budgets_name]
        CHECK (LEN(TRIM([name])) > 0),

    CONSTRAINT [UQ_budgets_company_fiscal_year_name]
        UNIQUE ([company_id], [fiscal_year_id], [name])
);

CREATE INDEX [IX_budgets_fiscal_year_id]
    ON [budgets]([fiscal_year_id]);


CREATE TABLE [budget_lines]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [budget_id] int NOT NULL,
    [account_id] int NOT NULL,
    [accounting_period_id] int NOT NULL,

    [amount] decimal(18,4) NOT NULL,

    -- BaseEntity
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_budget_lines]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_budget_lines_budgets]
        FOREIGN KEY ([budget_id])
        REFERENCES [budgets]([id]),

    CONSTRAINT [FK_budget_lines_accounts]
        FOREIGN KEY ([account_id])
        REFERENCES [accounts]([id]),

    CONSTRAINT [FK_budget_lines_accounting_periods]
        FOREIGN KEY ([accounting_period_id])
        REFERENCES [accounting_periods]([id]),

    CONSTRAINT [CK_budget_lines_amount]
        CHECK ([amount] >= 0),

    CONSTRAINT [UQ_budget_lines_budget_account_period]
        UNIQUE ([budget_id], [account_id], [accounting_period_id])
);


CREATE TABLE [client_payments]
(
    [id] int IDENTITY(1,1) NOT NULL,
    [accounting_period_id] int NOT NULL,
    [client_id] int NOT NULL,

    [payment_date] date NOT NULL,
    [amount] decimal(18,4) NOT NULL,
    [reference_number] nvarchar(36) NULL,

    -- BaseEntity
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_client_payments]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_client_payments_accounting_periods]
        FOREIGN KEY ([accounting_period_id])
        REFERENCES [accounting_periods]([id]),

    CONSTRAINT [FK_client_payments_clients]
        FOREIGN KEY ([client_id])
        REFERENCES [clients]([id]),

    CONSTRAINT [CK_client_payments_amount]
        CHECK ([amount] > 0),

    CONSTRAINT [CK_client_payments_reference_number]
        CHECK (
            [reference_number] IS NULL
            OR LEN(LTRIM(RTRIM([reference_number]))) > 0
        )
);

CREATE INDEX [IX_client_payments_accounting_period_id]
    ON [client_payments]([accounting_period_id]);

CREATE INDEX [IX_client_payments_client_id]
    ON [client_payments]([client_id]);

CREATE TABLE [fixed_assets]
(
    [id] int IDENTITY(1,1) NOT NULL,

    -- Fixed Asset Properties
    [acquisition_cost] decimal(18,4) NOT NULL,
    [acquisition_date] date NOT NULL,
    [asset_category_id] int NOT NULL,
    [code] nvarchar(9) NOT NULL,
    [company_id] int NOT NULL,
    [name] nvarchar(120) NOT NULL,
    [salvage_value] decimal(18,4) NOT NULL,
    [status] nvarchar(12) NOT NULL,

    -- Base Properties
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- Audit Properties
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_fixed_assets]
        PRIMARY KEY ([id]),

    -- Foreign Keys
    CONSTRAINT [FK_fixed_assets_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [FK_fixed_assets_asset_categories]
        FOREIGN KEY ([asset_category_id])
        REFERENCES [asset_categories]([id]),

    -- Unique Constraints
    CONSTRAINT [UQ_fixed_assets_company_code]
        UNIQUE ([company_id], [code]),

    -- Check Constraints
    CONSTRAINT [CK_fixed_assets_acquisition_cost]
        CHECK ([acquisition_cost] > 0),

    CONSTRAINT [CK_fixed_assets_salvage_value]
        CHECK (
            [salvage_value] >= 0
            AND [salvage_value] <= [acquisition_cost]
        ),

    CONSTRAINT [CK_fixed_assets_name]
        CHECK (LEN(LTRIM(RTRIM([name]))) > 0),

    CONSTRAINT [CK_fixed_assets_code]
        CHECK (
            LEN(LTRIM(RTRIM([code]))) > 0
            AND [code] = UPPER([code])
            AND [code] NOT LIKE '%[^A-Z0-9_]%'
        ),

    CONSTRAINT [CK_fixed_assets_status]
        CHECK ([status] IN ('Active', 'Disposed', 'WrittenOff'))
);


CREATE TABLE [invoices]
(
    [id] int IDENTITY(1,1) NOT NULL,

    -- Relationships
    [accounting_period_id] int NOT NULL,
    [client_id] int NOT NULL,

    -- Invoice Details
    [invoice_number] nvarchar(36) NOT NULL,
    [issue_date] date NOT NULL,
    [due_date] date NOT NULL,
    [status] nvarchar(16) NOT NULL,

    -- Base Entity
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- Audit Fields
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_invoices]
        PRIMARY KEY ([id]),

    -- Foreign Keys
    CONSTRAINT [FK_invoices_accounting_periods]
        FOREIGN KEY ([accounting_period_id])
        REFERENCES [accounting_periods]([id]),

    CONSTRAINT [FK_invoices_clients]
        FOREIGN KEY ([client_id])
        REFERENCES [clients]([id]),

    -- Unique Constraints
    CONSTRAINT [UQ_invoices_period_number]
        UNIQUE ([accounting_period_id], [invoice_number]),

    -- Check Constraints
    CONSTRAINT [CK_invoices_invoice_number]
        CHECK (LEN(LTRIM(RTRIM([invoice_number]))) > 0),

    CONSTRAINT [CK_invoices_dates]
        CHECK ([due_date] >= [issue_date]),

    CONSTRAINT [CK_invoices_status]
        CHECK ([status] IN (
            'Draft',
            'Issued',
            'PartiallyPaid',
            'Paid',
            'Cancelled'
        ))
);


CREATE TABLE [invoice_lines]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [account_id] int NOT NULL,
    [invoice_id] int NOT NULL,
    [tax_rate_id] int NULL,

    [description] nvarchar(500) NOT NULL,
    [quantity] decimal(18,4) NOT NULL,
    [unit_price] decimal(18,4) NOT NULL,

    [amount] decimal(18,4) NOT NULL,
    [tax_rate_percent] decimal(7,4) NOT NULL DEFAULT 0,
    [tax_amount] decimal(18,4) NOT NULL,

    -- BaseEntity
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_invoice_lines]
        PRIMARY KEY ([id]),

    -- Foreign Keys
    CONSTRAINT [FK_invoice_lines_invoices]
        FOREIGN KEY ([invoice_id])
        REFERENCES [invoices]([id]),

    CONSTRAINT [FK_invoice_lines_accounts]
        FOREIGN KEY ([account_id])
        REFERENCES [accounts]([id]),

    CONSTRAINT [FK_invoice_lines_tax_rates]
        FOREIGN KEY ([tax_rate_id])
        REFERENCES [tax_rates]([id]),

    -- Check Constraints
    CONSTRAINT [CK_invoice_lines_description]
        CHECK (LEN(LTRIM(RTRIM([description]))) > 0),

    CONSTRAINT [CK_invoice_lines_quantity]
        CHECK ([quantity] > 0),

    CONSTRAINT [CK_invoice_lines_unit_price]
        CHECK ([unit_price] >= 0),

    CONSTRAINT [CK_invoice_lines_amount]
        CHECK ([amount] >= 0),

    CONSTRAINT [CK_invoice_lines_tax_rate_percent]
        CHECK ([tax_rate_percent] >= 0 AND [tax_rate_percent] <= 100),

    CONSTRAINT [CK_invoice_lines_tax_amount]
        CHECK ([tax_amount] >= 0)
);

CREATE INDEX [IX_invoice_lines_invoice_id]
    ON [invoice_lines]([invoice_id]);

CREATE TABLE [journals]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [company_id] int NOT NULL,
    [code] nvarchar(9) NOT NULL,
    [name] nvarchar(120) NOT NULL,

    [is_active] bit NOT NULL DEFAULT 1,

    -- BaseEntity
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_journals]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_journals_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [UQ_journals_company_code]
        UNIQUE ([company_id], [code]),

    CONSTRAINT [CK_journals_code]
        CHECK (
            LEN(LTRIM(RTRIM([code]))) > 0
            AND [code] = UPPER([code])
            AND [code] NOT LIKE '%[^A-Z0-9_]%'
        ),

    CONSTRAINT [CK_journals_name]
        CHECK (LEN(LTRIM(RTRIM([name]))) > 0)
);


CREATE TABLE [projects]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [company_id] int NOT NULL,

    [code] nvarchar(9) NOT NULL,
    [name] nvarchar(120) NOT NULL,

    [start_date] date NOT NULL,
    [end_date] date NOT NULL,

    [is_active] bit NOT NULL DEFAULT 1,

    -- BaseEntity
    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    -- AuditableEntity
    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_projects]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_projects_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [UQ_projects_company_code]
        UNIQUE ([company_id], [code]),

    CONSTRAINT [CK_projects_dates]
        CHECK ([end_date] >= [start_date]),

    CONSTRAINT [CK_projects_code]
        CHECK (
            LEN(LTRIM(RTRIM([code]))) > 0
            AND [code] = UPPER([code])
            AND [code] NOT LIKE '%[^A-Z0-9_]%'
        ),

    CONSTRAINT [CK_projects_name]
        CHECK (LEN(LTRIM(RTRIM([name]))) > 0)
);


CREATE TABLE [roles] (
    [id] int IDENTITY(1,1) PRIMARY KEY,

    [company_id] int NOT NULL,

    [name] nvarchar(120) NOT NULL,
    [description] nvarchar(500) NULL,

    [is_system] bit NOT NULL DEFAULT 0,
    [is_active] bit NOT NULL DEFAULT 1,

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [FK_roles_companies]
        FOREIGN KEY ([company_id]) REFERENCES [companies]([id]),

    CONSTRAINT [CK_roles_name]
        CHECK (LEN(TRIM([name])) > 0)
);


CREATE TABLE [tax_rates]
(
    [id] int IDENTITY(1,1) NOT NULL,
    [company_id] int NOT NULL,

    [name] nvarchar(120) NOT NULL,
    [rate] decimal(7,4) NOT NULL,
    [is_active] bit NOT NULL DEFAULT 1,

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_tax_rates]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_tax_rates_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [CK_tax_rates_rate]
        CHECK ([rate] >= 0 AND [rate] <= 100),

    CONSTRAINT [CK_tax_rates_name]
        CHECK (LEN(LTRIM(RTRIM([name]))) > 0)
);

CREATE INDEX [IX_tax_rates_company_id]
    ON [tax_rates]([company_id]);

CREATE TABLE [users] (
    [id] int IDENTITY(1,1) PRIMARY KEY,

    [tenant_id] int NOT NULL,

    [email] nvarchar(120) NOT NULL,
    [username] nvarchar(36) NOT NULL,
    [password_hash] nvarchar(256) NOT NULL,

    [is_active] bit NOT NULL DEFAULT 1,
    [email_confirmed] bit NOT NULL DEFAULT 0,

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [FK_users_tenants]
        FOREIGN KEY ([tenant_id]) REFERENCES [tenants]([id]),

    CONSTRAINT [CK_users_email]
        CHECK (LEN(TRIM([email])) > 0),

    CONSTRAINT [CK_users_username]
        CHECK (LEN(TRIM([username])) > 0)
);

CREATE TABLE [journal_entries]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [accounting_period_id] int NOT NULL,
    [journal_id] int NOT NULL,

    [entry_date] date NOT NULL,
    [posting_date] date NULL,

    [reference_number] nvarchar(36) NULL,
    [description] nvarchar(500) NOT NULL,

    [status] nvarchar(12) NOT NULL DEFAULT 'Draft',

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_journal_entries]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_journal_entries_accounting_periods]
        FOREIGN KEY ([accounting_period_id])
        REFERENCES [accounting_periods]([id]),

    CONSTRAINT [FK_journal_entries_journals]
        FOREIGN KEY ([journal_id])
        REFERENCES [journals]([id]),

    CONSTRAINT [CK_journal_entries_status]
        CHECK ([status] IN ('Draft', 'Posted', 'Reversed')),

    CONSTRAINT [CK_journal_entries_posting_date]
        CHECK
        (
            ([status] = 'Draft' AND [posting_date] IS NULL)
            OR
            ([status] IN ('Posted', 'Reversed') AND [posting_date] IS NOT NULL)
        ),

    CONSTRAINT [CK_journal_entries_description]
        CHECK (LEN(LTRIM(RTRIM([description]))) > 0),

    CONSTRAINT [CK_journal_entries_reference_number]
        CHECK (
            [reference_number] IS NULL
            OR LEN(LTRIM(RTRIM([reference_number]))) > 0
        )
);

CREATE INDEX [IX_journal_entries_accounting_period_id]
    ON [journal_entries]([accounting_period_id]);

CREATE INDEX [IX_journal_entries_journal_id]
    ON [journal_entries]([journal_id]);

CREATE TABLE [depreciations]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [fixed_asset_id] int NOT NULL,
    [journal_entry_id] int NOT NULL,

    [depreciation_date] date NOT NULL,
    [amount] decimal(18,4) NOT NULL,

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_depreciations]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_depreciations_fixed_assets]
        FOREIGN KEY ([fixed_asset_id])
        REFERENCES [fixed_assets]([id]),

    CONSTRAINT [FK_depreciations_journal_entries]
        FOREIGN KEY ([journal_entry_id])
        REFERENCES [journal_entries]([id]),

    CONSTRAINT [CK_depreciations_amount]
        CHECK ([amount] > 0)
);

CREATE INDEX [IX_depreciations_fixed_asset_id]
    ON [depreciations]([fixed_asset_id]);

CREATE UNIQUE INDEX [UX_depreciations_journal_entry_id]
    ON [depreciations]([journal_entry_id]);

CREATE TABLE [journal_lines]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [journal_entry_id] int NOT NULL,
    [account_id] int NOT NULL,

    [cost_center_id] int NULL,
    [project_id] int NULL,
    [tax_rate_id] int NULL,

    [description] nvarchar(500) NOT NULL,

    [debit] decimal(18,4) NOT NULL DEFAULT 0,
    [credit] decimal(18,4) NOT NULL DEFAULT 0,

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_journal_lines]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_journal_lines_journal_entries]
        FOREIGN KEY ([journal_entry_id])
        REFERENCES [journal_entries]([id]),

    CONSTRAINT [FK_journal_lines_accounts]
        FOREIGN KEY ([account_id])
        REFERENCES [accounts]([id]),

    CONSTRAINT [FK_journal_lines_cost_centers]
        FOREIGN KEY ([cost_center_id])
        REFERENCES [cost_centers]([id]),

    CONSTRAINT [FK_journal_lines_projects]
        FOREIGN KEY ([project_id])
        REFERENCES [projects]([id]),

    CONSTRAINT [FK_journal_lines_tax_rates]
        FOREIGN KEY ([tax_rate_id])
        REFERENCES [tax_rates]([id]),

    CONSTRAINT [CK_journal_lines_amounts]
        CHECK
        (
            ([debit] > 0 AND [credit] = 0)
            OR
            ([credit] > 0 AND [debit] = 0)
        ),

    CONSTRAINT [CK_journal_lines_description]
        CHECK (LEN(LTRIM(RTRIM([description]))) > 0)
);

CREATE INDEX [IX_journal_lines_journal_entry_id]
    ON [journal_lines]([journal_entry_id]);

CREATE INDEX [IX_journal_lines_account_id]
    ON [journal_lines]([account_id]);


CREATE TABLE [reconciliations]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [bank_statement_line_id] int NOT NULL,
    [journal_line_id] int NOT NULL,

    [reconciliation_date] date NOT NULL,

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_reconciliations]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_reconciliations_bank_statement_lines]
        FOREIGN KEY ([bank_statement_line_id])
        REFERENCES [bank_statement_lines]([id]),

    CONSTRAINT [FK_reconciliations_journal_lines]
        FOREIGN KEY ([journal_line_id])
        REFERENCES [journal_lines]([id])
);

CREATE UNIQUE INDEX [UX_reconciliations_bank_statement_line_id]
    ON [reconciliations]([bank_statement_line_id]);

CREATE UNIQUE INDEX [UX_reconciliations_journal_line_id]
    ON [reconciliations]([journal_line_id]);

CREATE TABLE [user_roles] (
    [user_id] int NOT NULL,
    [role_id] int NOT NULL,

    CONSTRAINT [PK_user_roles]
        PRIMARY KEY ([user_id], [role_id]),

    CONSTRAINT [FK_user_roles_users]
        FOREIGN KEY ([user_id]) REFERENCES [users]([id]),

    CONSTRAINT [FK_user_roles_roles]
        FOREIGN KEY ([role_id]) REFERENCES [roles]([id])
);


CREATE TABLE [suppliers]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [company_id] int NOT NULL,

    [name] nvarchar(120) NOT NULL,
    [address] nvarchar(500) NULL,
    [email] nvarchar(120) NULL,
    [phone] nvarchar(24) NULL,
    [tax_number] nvarchar(36) NULL,

    [is_active] bit NOT NULL DEFAULT 1,

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_suppliers]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_suppliers_companies]
        FOREIGN KEY ([company_id])
        REFERENCES [companies]([id]),

    CONSTRAINT [CK_suppliers_name]
        CHECK (LEN(LTRIM(RTRIM([name]))) > 0),

    CONSTRAINT [CK_suppliers_email]
        CHECK ([email] IS NULL OR LEN(LTRIM(RTRIM([email]))) > 0),

    CONSTRAINT [CK_suppliers_phone]
        CHECK ([phone] IS NULL OR LEN(LTRIM(RTRIM([phone]))) > 0)
);

CREATE INDEX [IX_suppliers_company_id]
    ON [suppliers]([company_id]);

CREATE TABLE [bills]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [accounting_period_id] int NOT NULL,
    [supplier_id] int NOT NULL,

    [bill_number] nvarchar(36) NOT NULL,
    [issue_date] date NOT NULL,
    [due_date] date NOT NULL,

    [status] nvarchar(16) NOT NULL DEFAULT 'Draft',

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_bills]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_bills_accounting_periods]
        FOREIGN KEY ([accounting_period_id])
        REFERENCES [accounting_periods]([id]),

    CONSTRAINT [FK_bills_suppliers]
        FOREIGN KEY ([supplier_id])
        REFERENCES [suppliers]([id]),

    CONSTRAINT [UQ_bills_period_number]
        UNIQUE ([accounting_period_id], [bill_number]),

    CONSTRAINT [CK_bills_bill_number]
        CHECK (LEN(LTRIM(RTRIM([bill_number]))) > 0),

    CONSTRAINT [CK_bills_dates]
        CHECK ([due_date] >= [issue_date]),

    CONSTRAINT [CK_bills_status]
        CHECK ([status] IN (
            'Draft',
            'Issued',
            'PartiallyPaid',
            'Paid',
            'Cancelled'
        ))
);

CREATE TABLE [bill_lines]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [bill_id] int NOT NULL,
    [account_id] int NOT NULL,
    [tax_rate_id] int NULL,

    [description] nvarchar(500) NOT NULL,

    [quantity] decimal(18,4) NOT NULL,
    [unit_price] decimal(18,4) NOT NULL,

    [amount] decimal(18,4) NOT NULL,
    [tax_rate_percent] decimal(7,4) NOT NULL DEFAULT 0,
    [tax_amount] decimal(18,4) NOT NULL,

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_bill_lines]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_bill_lines_bills]
        FOREIGN KEY ([bill_id])
        REFERENCES [bills]([id]),

    CONSTRAINT [FK_bill_lines_accounts]
        FOREIGN KEY ([account_id])
        REFERENCES [accounts]([id]),

    CONSTRAINT [FK_bill_lines_tax_rates]
        FOREIGN KEY ([tax_rate_id])
        REFERENCES [tax_rates]([id]),

    CONSTRAINT [CK_bill_lines_description]
        CHECK (LEN(LTRIM(RTRIM([description]))) > 0),

    CONSTRAINT [CK_bill_lines_quantity]
        CHECK ([quantity] > 0),

    CONSTRAINT [CK_bill_lines_unit_price]
        CHECK ([unit_price] >= 0),

    CONSTRAINT [CK_bill_lines_amount]
        CHECK ([amount] >= 0),

    CONSTRAINT [CK_bill_lines_tax_rate_percent]
        CHECK ([tax_rate_percent] BETWEEN 0 AND 100),

    CONSTRAINT [CK_bill_lines_tax_amount]
        CHECK ([tax_amount] >= 0)
);

CREATE INDEX [IX_bill_lines_bill_id]
    ON [bill_lines]([bill_id]);

CREATE TABLE [supplier_payments]
(
    [id] int IDENTITY(1,1) NOT NULL,

    [accounting_period_id] int NOT NULL,
    [supplier_id] int NOT NULL,

    [amount] decimal(18,4) NOT NULL,
    [payment_date] date NOT NULL,
    [reference_number] nvarchar(36) NULL,

    [is_deleted] bit NOT NULL DEFAULT 0,
    [row_version] rowversion NOT NULL,

    [created_by_id] int NULL,
    [created_on] datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [updated_by_id] int NULL,
    [updated_on] datetime2 NULL,
    [deleted_by_id] int NULL,
    [deleted_on] datetime2 NULL,

    CONSTRAINT [PK_supplier_payments]
        PRIMARY KEY ([id]),

    CONSTRAINT [FK_supplier_payments_accounting_periods]
        FOREIGN KEY ([accounting_period_id])
        REFERENCES [accounting_periods]([id]),

    CONSTRAINT [FK_supplier_payments_suppliers]
        FOREIGN KEY ([supplier_id])
        REFERENCES [suppliers]([id]),

    CONSTRAINT [CK_supplier_payments_amount]
        CHECK ([amount] > 0),

    CONSTRAINT [CK_supplier_payments_reference_number]
        CHECK (
            [reference_number] IS NULL
            OR LEN(LTRIM(RTRIM([reference_number]))) > 0
        )
);

CREATE INDEX [IX_supplier_payments_accounting_period_id]
    ON [supplier_payments]([accounting_period_id]);

CREATE INDEX [IX_supplier_payments_supplier_id]
    ON [supplier_payments]([supplier_id]);