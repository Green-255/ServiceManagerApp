using ServiceManagerApp.Models.Entities;

namespace ServiceManagerApp.Data.Seeding
{
    public static class DepartmentSeeder
    {
        public static Department[] GetData()
        {
            return
            [
                new Department
                {
                    Id = 1,
                    Name = "Maintenance",
                    Description = "Responsible for facility maintenance, repairs and technical inspections."
                },
                new Department
                {
                    Id = 2,
                    Name = "IT",
                    Description = "Responsible for information systems, infrastructure and technical support."
                },
                new Department
                {
                    Id = 3,
                    Name = "Logistics",
                    Description = "Responsible for transportation, inventory and distribution."
                },
                new Department
                {
                    Id = 4,
                    Name = "Administration",
                    Description = "Responsible for administrative and organizational operations."
                }
            ];
        }
    }
}