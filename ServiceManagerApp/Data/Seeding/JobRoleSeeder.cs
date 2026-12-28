using ServiceManagerApp.Models.Entities;

namespace ServiceManagerApp.Data.Seeding
{
    public static class JobRoleSeeder
    {
        public static JobRole[] GetData()
        {
            return
            [
                new JobRole
                {
                    Id = 1,
                    Name = "Electrician",
                    Description = "Installs, maintains and repairs electrical systems.",
                    DepartmentId = 1
                },
                new JobRole
                {
                    Id = 2,
                    Name = "Plumber",
                    Description = "Installs and maintains water supply and drainage systems.",
                    DepartmentId = 1
                },
                new JobRole
                {
                    Id = 3,
                    Name = "Technician",
                    Description = "Performs equipment inspections, maintenance and repairs.",
                    DepartmentId = 1
                },
                new JobRole
                {
                    Id = 4,
                    Name = "Software Developer",
                    Description = "Develops and maintains software applications.",
                    DepartmentId = 2
                },
                new JobRole
                {
                    Id = 5,
                    Name = "System Administrator",
                    Description = "Manages servers, networks and IT infrastructure.",
                    DepartmentId = 2
                },
                new JobRole
                {
                    Id = 6,
                    Name = "Driver",
                    Description = "Transports equipment, materials and goods.",
                    DepartmentId = 3
                },
                new JobRole
                {
                    Id = 7,
                    Name = "Warehouse Worker",
                    Description = "Manages inventory, storage and incoming shipments.",
                    DepartmentId = 3
                },
                new JobRole
                {
                    Id = 8,
                    Name = "Administrator",
                    Description = "Coordinates administrative tasks and documentation.",
                    DepartmentId = 4
                }
            ];
        }
    }
}