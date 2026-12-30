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
                    Name = "Maintenance",
                    Description = "Responsible for facility maintenance, repairs and technical inspections."
                },
                new Department
                {
                    Name = "IT",
                    Description = "Responsible for information systems, infrastructure and technical support."
                },
                new Department
                {
                    Name = "Logistics",
                    Description = "Responsible for transportation, inventory and distribution."
                },
                new Department
                {
                    Name = "Administration",
                    Description = "Responsible for administrative and organizational operations."
                }
            ];
        }
    }
}