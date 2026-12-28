using Microsoft.EntityFrameworkCore;
using ServiceManagerApp.Models.Entities;

namespace ServiceManagerApp.Data.Seeding
{
    public static class DatabaseSeeder
    {
        public static void Seed(ModelBuilder builder)
        {
            builder.Entity<Department>()
                .HasData(DepartmentSeeder.GetData());

            builder.Entity<JobRole>()
                .HasData(JobRoleSeeder.GetData());

            //builder.Entity<Worker>()
            //    .HasData(WorkerSeeder.GetData());

            //builder.Entity<ServiceRequest>()
            //    .HasData(ServiceRequestSeeder.GetData());

            //builder.Entity<Service>()
            //    .HasData(ServiceSeeder.GetData());
        }
    }
}