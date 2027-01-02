namespace SmartCount.Domain.Constants;

public static class Permissions
{
    public static class Platform
    {
        public static class Tenants
        {
            public const string View = "PLATFORM.TENANTS.VIEW";
            public const string Create = "PLATFORM.TENANTS.CREATE";
            public const string Update = "PLATFORM.TENANTS.UPDATE";
            public const string Suspend = "PLATFORM.TENANTS.SUSPEND";
            public const string Activate = "PLATFORM.TENANTS.ACTIVATE";
            public const string Delete = "PLATFORM.TENANTS.DELETE";
        }

        public static class Subscriptions
        {
            public const string View = "PLATFORM.SUBSCRIPTIONS.VIEW";
            public const string Create = "PLATFORM.SUBSCRIPTIONS.CREATE";
            public const string Update = "PLATFORM.SUBSCRIPTIONS.UPDATE";
            public const string Activate = "PLATFORM.SUBSCRIPTIONS.ACTIVATE";
            public const string Renew = "PLATFORM.SUBSCRIPTIONS.RENEW";
            public const string Cancel = "PLATFORM.SUBSCRIPTIONS.CANCEL";
            public const string Suspend = "PLATFORM.SUBSCRIPTIONS.SUSPEND";
        }

        public static class Plans
        {
            public const string View = "PLATFORM.PLANS.VIEW";
            public const string Create = "PLATFORM.PLANS.CREATE";
            public const string Update = "PLATFORM.PLANS.UPDATE";
            public const string Activate = "PLATFORM.PLANS.ACTIVATE";
            public const string Deactivate = "PLATFORM.PLANS.DEACTIVATE";
            public const string Delete = "PLATFORM.PLANS.DELETE";
        }

        public static class Features
        {
            public const string View = "PLATFORM.FEATURES.VIEW";
            public const string Create = "PLATFORM.FEATURES.CREATE";
            public const string Update = "PLATFORM.FEATURES.UPDATE";
            public const string Activate = "PLATFORM.FEATURES.ACTIVATE";
            public const string Deactivate = "PLATFORM.FEATURES.DEACTIVATE";
            public const string Delete = "PLATFORM.FEATURES.DELETE";
        }

        public static class Currencies
        {
            public const string View = "PLATFORM.CURRENCIES.VIEW";
            public const string Create = "PLATFORM.CURRENCIES.CREATE";
            public const string Update = "PLATFORM.CURRENCIES.UPDATE";
            public const string Activate = "PLATFORM.CURRENCIES.ACTIVATE";
            public const string Deactivate = "PLATFORM.CURRENCIES.DEACTIVATE";
            public const string Delete = "PLATFORM.CURRENCIES.DELETE";
        }
    }

    public static class Identity
    {
        public static class Roles
        {
            public const string View = "IDENTITY.ROLES.VIEW";
            public const string Create = "IDENTITY.ROLES.CREATE";
            public const string Update = "IDENTITY.ROLES.UPDATE";
            public const string Delete = "IDENTITY.ROLES.DELETE";
            public const string AssignPermissions = "IDENTITY.ROLES.ASSIGN_PERMISSIONS";
            public const string RemovePermissions = "IDENTITY.ROLES.REMOVE_PERMISSIONS";
        }

        public static class Users
        {
            public const string View = "IDENTITY.USERS.VIEW";
            public const string Create = "IDENTITY.USERS.CREATE";
            public const string Update = "IDENTITY.USERS.UPDATE";
            public const string Activate = "IDENTITY.USERS.ACTIVATE";
            public const string Deactivate = "IDENTITY.USERS.DEACTIVATE";
            public const string Delete = "IDENTITY.USERS.DELETE";
            public const string ManageRoles = "IDENTITY.USERS.MANAGE_ROLES";
        }
    }

    public static class Organization
    {
        public static class Companies
        {
            public const string View = "ORGANIZATION.COMPANIES.VIEW";
            public const string Create = "ORGANIZATION.COMPANIES.CREATE";
            public const string Update = "ORGANIZATION.COMPANIES.UPDATE";
            public const string ChangeDefaultCurrency = "ORGANIZATION.COMPANIES.CHANGE_DEFAULT_CURRENCY";
            public const string Activate = "ORGANIZATION.COMPANIES.ACTIVATE";
            public const string Deactivate = "ORGANIZATION.COMPANIES.DEACTIVATE";
            public const string Delete = "ORGANIZATION.COMPANIES.DELETE";
        }
    }

    public static string[] All =
    [
        // Platform - Tenants
        Platform.Tenants.View,
        Platform.Tenants.Create,
        Platform.Tenants.Update,
        Platform.Tenants.Suspend,
        Platform.Tenants.Activate,
        Platform.Tenants.Delete,

        // Platform - Subscriptions
        Platform.Subscriptions.View,
        Platform.Subscriptions.Create,
        Platform.Subscriptions.Update,
        Platform.Subscriptions.Activate,
        Platform.Subscriptions.Renew,
        Platform.Subscriptions.Cancel,
        Platform.Subscriptions.Suspend,

        // Platform - Plans
        Platform.Plans.View,
        Platform.Plans.Create,
        Platform.Plans.Update,
        Platform.Plans.Activate,
        Platform.Plans.Deactivate,
        Platform.Plans.Delete,

        // Platform - Features
        Platform.Features.View,
        Platform.Features.Create,
        Platform.Features.Update,
        Platform.Features.Activate,
        Platform.Features.Deactivate,
        Platform.Features.Delete,

        // Platform - Currencies
        Platform.Currencies.View,
        Platform.Currencies.Create,
        Platform.Currencies.Update,
        Platform.Currencies.Activate,
        Platform.Currencies.Deactivate,
        Platform.Currencies.Delete,

        // Identity - Roles
        Identity.Roles.View,
        Identity.Roles.Create,
        Identity.Roles.Update,
        Identity.Roles.AssignPermissions,
        Identity.Roles.RemovePermissions,
        Identity.Roles.Delete,

       // Identity - Users

        Identity.Users.View,
        Identity.Users.Create,
        Identity.Users.Update,
        Identity.Users.Activate,
        Identity.Users.Deactivate,
        Identity.Users.Delete,
        Identity.Users.ManageRoles,

        // Organization - Companies
        Organization.Companies.View,
        Organization.Companies.Create,
        Organization.Companies.Update,
        Organization.Companies.ChangeDefaultCurrency,
        Organization.Companies.Activate,
        Organization.Companies.Deactivate,
        Organization.Companies.Delete,

    ];
}