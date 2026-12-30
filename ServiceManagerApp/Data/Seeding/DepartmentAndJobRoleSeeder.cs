using Microsoft.EntityFrameworkCore;
using ServiceManagerApp.Models.Entities;

namespace ServiceManagerApp.Data.Seeding;
public class DepartmentAndJobRoleSeeder
{
    public static void Seed(DbContext context)
    {
        var departments = context.Set<Department>()
            .Include(d => d.JobRoles)
            .ToList();

        AddMissingData(context, departments);

        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        var departments = await context.Set<Department>()
            .Include(d => d.JobRoles)
            .ToListAsync(cancellationToken);

        AddMissingData(context, departments);

        await context.SaveChangesAsync(cancellationToken);
    }

    private static void AddMissingData(DbContext context, List<Department> departments)
    {
        // Departments
        foreach (var department in DepartmentSeeder.GetData())
        {
            if (!departments.Any(d => d.Name == department.Name))
            {
                context.Set<Department>().Add(department);
                departments.Add(department);
            }
        }

        // Job roles
        foreach (var role in JobRoleSeeder.GetData())
        {
            var department = departments.First(
                d => d.Name == role.DepartmentName);

            if (!department.JobRoles.Any(jr => jr.Name == role.Name))
            {
                department.JobRoles.Add(new JobRole
                {
                    Name = role.Name,
                    Description = role.Description
                });
            }
        }
    }
}

