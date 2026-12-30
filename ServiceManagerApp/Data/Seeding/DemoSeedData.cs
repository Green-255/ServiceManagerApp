using ServiceManagerApp.Models.Entities;
using ServiceManagerApp.Models.Enums;
using ServiceManagerApp.Authorization;

namespace ServiceManagerApp.Data.Seeding;

public static class DemoSeedData
{
    // Identity accounts
    public const string AdminEmail = "admin@demo.example";

    public const string Worker1Email = "worker@demo.example";
    public const string Worker2Email = "worker2@demo.example";

    public const string Customer1Email = "customer@demo.example";
    public const string Customer2Email = "customer2@demo.example";

    public static (string Email, string Role)[] Accounts =>
    [
        (AdminEmail, AppRoles.Administrator),
        (Worker1Email, AppRoles.Worker),
        (Worker2Email, AppRoles.Worker),
        (Customer1Email, AppRoles.Customer),
        (Customer2Email, AppRoles.Customer)
    ];

    // Departments
    public static Department[] Departments =>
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

    // Job roles and their departments
    public static (JobRole Entity, string DepartmentName)[] JobRoles =>
    [
        (
            new JobRole
            {
                Name = "Electrician",
                Description = "Installs, maintains and repairs electrical systems."
            },
            "Maintenance"
        ),
        (
            new JobRole
            {
                Name = "Plumber",
                Description = "Installs and maintains water supply and drainage systems."
            },
            "Maintenance"
        ),
        (
            new JobRole{
                Name = "Technician",
                Description = "Performs equipment inspections, maintenance and repairs."
            },
            "Maintenance"
        ),
        (
            new JobRole{
                Name = "Software Developer",
                Description = "Develops and maintains software applications."
            },
            "IT"
        ),
        (
            new JobRole
            {
                Name = "System Administrator",
                Description = "Manages servers, networks and IT infrastructure."
            },
            "IT"
        ),
        (
            new JobRole
            {
                Name = "Driver",
                Description = "Transports equipment, materials and goods."
            },
            "Logistics"
        ),
        (
            new JobRole{
                Name = "Warehouse Worker",
                Description = "Manages inventory, storage and incoming shipments."
            },
            "Logistics"
        ),
        (
            new JobRole
            {
                Name = "Administrator",
                Description = "Coordinates administrative tasks and documentation."
            },
            "Administration"
        )
    ];

    // Service requests and their customer accounts
    public static (ServiceRequest Entity, string CustomerEmail)[] Requests =>
    [
        (
            new ServiceRequest
            {
                ReferenceNumber = "REQ-DEMO-000001",
                Title = "Electrical system inspection",
                Description = "Inspect the building's electrical installations.",
                Status = ServiceRequestStatus.Accepted,
                RequestedDueUtc = DateTime.UtcNow.AddDays(7)
            },
            Customer1Email
        ),
        (
            new ServiceRequest
            {
                ReferenceNumber = "REQ-DEMO-000002",
                Title = "Server maintenance",
                Description = "Investigate server performance issues.",
                Status = ServiceRequestStatus.Accepted,
                RequestedDueUtc = DateTime.UtcNow.AddDays(3)
            },
            Customer2Email
        ),
        (
            new ServiceRequest
            {
                ReferenceNumber = "REQ-DEMO-000003",
                Title = "Water leakage",
                Description = "Investigate a water leak in the second floor bathroom.",
                Status = ServiceRequestStatus.Pending
            },
            Customer1Email
        )
    ];

    // Services, their requests and assigned workers
    public static (
        Service Entity,
        string RequestReference,
        string[] WorkerReferences)[] Services =>
    [
        (
            new Service
            {
                ReferenceNumber = "WO-DEMO-000001",
                Title = "Building electrical inspection",
                Description = "Inspect electrical installations and report faults.",
                Status = ServiceStatus.Scheduled,
                Priority = ServicePriority.Medium,
                Location = "Building A",
                Duration = TimeSpan.FromHours(2),
                DueAtUtc = DateTime.UtcNow.AddDays(7),
                Cost = 150m
            },
            "REQ-DEMO-000001",
            ["WIT-DEMO-000001"]
        ),
        (
            new Service
            {
                ReferenceNumber = "WO-DEMO-000002",
                Title = "Server diagnostics",
                Description = "Investigate server performance and identify faults.",
                Status = ServiceStatus.Scheduled,
                Priority = ServicePriority.High,
                Location = "Server room",
                Duration = TimeSpan.FromHours(3),
                DueAtUtc = DateTime.UtcNow.AddDays(3),
                Cost = 250m
            },
            "REQ-DEMO-000002",
            ["WIT-DEMO-000002"]
        ),
        (
            new Service
            {
                ReferenceNumber = "WO-DEMO-000003",
                Title = "Plumbing inspection",
                Description = "Investigate the reported water leak.",
                Status = ServiceStatus.NeedsReview,
                Priority = ServicePriority.High
            },
            "REQ-DEMO-000003",
            []
        )
    ];

    // Workers, departments, job roles and optional Identity accounts
    public static (
        Worker Entity,
        string DepartmentName,
        string JobRoleName,
        string? AccountEmail)[] Workers =>
    [
        (
            new Worker
            {
                ReferenceNumber = "WIT-DEMO-000001",
                Name = "John Smith",
                Email = Worker1Email,
                SkillLevel = SkillLevel.Advanced,
                AvailabilityStatus = AvailabilityStatus.Available
            },
            "Maintenance",
            "Electrician",
            Worker1Email
        ),
        (
            new Worker
            {
                ReferenceNumber = "WIT-DEMO-000002",
                Name = "Emma Wilson",
                Email = Worker2Email,
                SkillLevel = SkillLevel.Expert,
                AvailabilityStatus = AvailabilityStatus.Vacation
            },
            "IT",
            "Software Developer",
            Worker2Email
        ),
        (
            new Worker
            {
                ReferenceNumber = "WIT-DEMO-000003",
                Name = "Harry Brown Dumbledore",
                Email = "daniel@demo.example",
                SkillLevel = SkillLevel.Expert,
                AvailabilityStatus = AvailabilityStatus.Unavailable
            },
            "Maintenance",
            "Plumber",
            null
        ),
        (
            new Worker
            {
                ReferenceNumber = "WIT-DEMO-000004",
                Name = "Sophia Taylor",
                Email = "worker3@demo.example",
                SkillLevel = null,
                AvailabilityStatus = AvailabilityStatus.Available
            },
            "Maintenance",
            "Technician",
            null
        ),
        (
            new Worker
            {
                ReferenceNumber = "WIT-DEMO-000005",
                Name = "Liam Martinez",
                Email = "worker4@demo.example",
                SkillLevel = SkillLevel.Intermediate,
                AvailabilityStatus = AvailabilityStatus.Vacation
            },
            "IT",
            "Software Developer",
            null
        ),
        (
            new Worker
            {
                ReferenceNumber = "WIT-DEMO-000006",
                Name = "Olivia Anderson",
                Email = "olivia@demo.example",
                SkillLevel = SkillLevel.Beginner,
                AvailabilityStatus = AvailabilityStatus.Available
            },
            "IT",
            "System Administrator",
            null
        ),
        (
            new Worker
            {
                ReferenceNumber = "WIT-DEMO-000007",
                Name = "Noah Thomas",
                Email = "noah@demo.example",
                SkillLevel = SkillLevel.Beginner,
                AvailabilityStatus = AvailabilityStatus.OnCall
            },
            "Logistics",
            "Warehouse Worker",
            null
        )
    ];
}