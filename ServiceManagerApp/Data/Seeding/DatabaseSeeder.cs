using Microsoft.EntityFrameworkCore;

namespace ServiceManagerApp.Data.Seeding;

public static class DatabaseSeeder
{
    public static void Seed(DbContext context)
    {
        DepartmentAndJobRoleSeeder.Seed(context);
        DemoDataSeeder.Seed(context);
    }

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        await DepartmentAndJobRoleSeeder.SeedAsync(
            context, cancellationToken);

        await DemoDataSeeder.SeedAsync(
            context, cancellationToken);
    }
}