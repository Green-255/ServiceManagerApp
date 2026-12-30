using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using ServiceManagerApp.Models.Entities;

namespace ServiceManagerApp.Data.Seeding;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        string password)
    {
        var context = services
            .GetRequiredService<ApplicationDbContext>();

        var userManager = services
            .GetRequiredService<UserManager<ApplicationUser>>();

        var departments = new Dictionary<string, Department>();
        var jobRoles = new Dictionary<(string, string), JobRole>();
        var accounts = new Dictionary<string, ApplicationUser>();
        var requests = new Dictionary<string, ServiceRequest>();
        var serviceRecords = new Dictionary<string, Service>();
        var workers = new Dictionary<string, Worker>();

        // 1. Departments
        foreach (var seed in DemoSeedData.Departments)
        {
            var department = await GetOrAddAsync(
                context.Departments,
                d => d.Name == seed.Name,
                seed);

            departments.Add(seed.Name, department);
        }

        await context.SaveChangesAsync();

        // 2. Job roles
        foreach (var seed in DemoSeedData.JobRoles)
        {
            var department = departments[seed.DepartmentName];

            seed.Entity.Department = department;

            var jobRole = await GetOrAddAsync(
                context.JobRoles,
                jr => jr.Name == seed.Entity.Name
                    && jr.DepartmentId == department.Id,
                seed.Entity);

            jobRoles.Add(
                (seed.DepartmentName, seed.Entity.Name),
                jobRole);
        }

        await context.SaveChangesAsync();

        // 3. Identity accounts
        foreach (var seed in DemoSeedData.Accounts)
        {
            var user = await GetOrCreateUserAsync(
                userManager,
                seed.Email,
                seed.Role,
                password);

            accounts.Add(seed.Email, user);
        }

        // 4. Service requests
        foreach (var seed in DemoSeedData.Requests)
        {
            var customer = accounts[seed.CustomerEmail];

            seed.Entity.CustomerUserId = customer.Id;

            var request = await GetOrAddAsync(
                context.ServiceRequests,
                r => r.ReferenceNumber == seed.Entity.ReferenceNumber,
                seed.Entity);

            request.CustomerUserId ??= customer.Id;

            requests.Add(seed.Entity.ReferenceNumber, request);
        }

        // 5. Services
        var serviceSeeds = DemoSeedData.Services;

        foreach (var seed in serviceSeeds)
        {
            seed.Entity.ServiceRequest =
                requests[seed.RequestReference];

            var service = await GetOrAddAsync(
                context.Services,
                s => s.ReferenceNumber == seed.Entity.ReferenceNumber,
                seed.Entity);

            serviceRecords.Add(
                seed.Entity.ReferenceNumber, service);
        }

        // 6. Workers
        foreach (var seed in DemoSeedData.Workers)
        {
            var duplicateAccount = DemoSeedData.Workers
                .Where(w => w.AccountEmail != null)
                .GroupBy(w => w.AccountEmail, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault(group => group.Count() > 1);

            if (duplicateAccount != null)
            {
                throw new InvalidOperationException(
                    $"Multiple demo workers are assigned to account " +
                    $"'{duplicateAccount.Key}'.");
            }

            seed.Entity.Department =
                departments[seed.DepartmentName];

            seed.Entity.JobRole =
                jobRoles[(seed.DepartmentName, seed.JobRoleName)];

            var worker = await GetOrAddAsync(
                context.Workers,
                w => w.ReferenceNumber == seed.Entity.ReferenceNumber,
                seed.Entity);

            if (seed.AccountEmail != null
                && worker.ApplicationUserId == null)
            {
                var account = accounts[seed.AccountEmail];

                bool alreadyLinked = await context.Workers.AnyAsync(
                    w => w.ApplicationUserId == account.Id);

                if (!alreadyLinked)
                {
                    worker.ApplicationUserId = account.Id;
                }
            }

            workers.Add(seed.Entity.ReferenceNumber, worker);
        }

        // 7. Assign workers to newly created services
        foreach (var seed in serviceSeeds)
        {
            var service =
                serviceRecords[seed.Entity.ReferenceNumber];

            if (context.Entry(service).State == EntityState.Added)
            {
                service.Workers = seed.WorkerReferences
                    .Select(reference => workers[reference])
                    .ToList();
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task<TEntity> GetOrAddAsync<TEntity>(
        DbSet<TEntity> dbSet,
        Expression<Func<TEntity, bool>> predicate,
        TEntity seed)
        where TEntity : class
    {
        var existing = await dbSet.FirstOrDefaultAsync(predicate);

        if (existing != null)
        {
            return existing;
        }

        dbSet.Add(seed);

        return seed;
    }

    private static async Task<ApplicationUser> GetOrCreateUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string role,
        string password)
    {
        var user = await userManager.FindByNameAsync(email);

        if (user != null)
        {
            if (!await userManager.IsInRoleAsync(user, role))
            {
                throw new InvalidOperationException(
                    $"Account {email} does not have the expected demo role.");
            }

            return user;
        }

        user = new ApplicationUser
        {
            Email = email,
            UserName = email,
            EmailConfirmed = true
        };

        EnsureSuccess(
            await userManager.CreateAsync(user, password));

        EnsureSuccess(
            await userManager.AddToRoleAsync(user, role));

        return user;
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ",
                    result.Errors.Select(e => e.Description)));
        }
    }
}