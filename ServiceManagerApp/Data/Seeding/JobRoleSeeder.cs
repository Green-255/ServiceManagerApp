using ServiceManagerApp.Models.Entities;

namespace ServiceManagerApp.Data.Seeding
{
    public static class JobRoleSeeder
    {
        public static (string Name, string Description, string DepartmentName)[] GetData()
        {
            return
            [
                (
                    "Electrician",
                    "Installs, maintains and repairs electrical systems.",
                    "Maintenance"
                ),
                (
                    "Plumber",
                    "Installs and maintains water supply and drainage systems.",
                    "Maintenance"
                ),
                (
                    "Technician",
                    "Performs equipment inspections, maintenance and repairs.",
                    "Maintenance"
                ),
                (
                    "Software Developer",
                    "Develops and maintains software applications.",
                    "IT"
                ),
                (
                    "System Administrator",
                    "Manages servers, networks and IT infrastructure.",
                    "IT"
                ),
                (
                    "Driver",
                    "Transports equipment, materials and goods.",
                    "Logistics"
                ),
                (
                    "Warehouse Worker",
                    "Manages inventory, storage and incoming shipments.",
                    "Logistics"
                ),
                (
                    "Administrator",
                    "Coordinates administrative tasks and documentation.",
                    "Administration"
                )
            ];
        }
    }
}