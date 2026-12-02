using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TheOffice.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace TheOffice.Infrastructure.Data
{
    public class TestData
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await context.Database.MigrateAsync();

            if (!await context.Employees.AnyAsync())
            {
                var employees = new List<Employee>
                {
                    new Employee { FullName = "Anna Lindqvist", SocialNumber = "19880412-4321", Title = "Systems Developer", Email = "anna.lindqvist@theoffice.com", Number = "+46 70-123 45 67", Address = "12 Main Street, Gothenburg", EmploymentDate = new DateTime(2021, 3, 15), Salary = 48500m, BankAccount = "8105-9, 123 456 789-0" },
                    new Employee { FullName = "Erik Bergström", SocialNumber = "19821103-8765", Title = "Project Manager", Email = "erik.bergstrom@theoffice.com", Number = "+46 73-987 65 43", Address = "45 King Street, Gothenburg", EmploymentDate = new DateTime(2019, 9, 1), Salary = 54000m, BankAccount = "5001-12 345 67" },
                    new Employee { FullName = "Sara Nyström", SocialNumber = "19950622-1122", Title = "UX/UI Designer", Email = "sara.nystrom@theoffice.com", Number = "+46 76-555 44 33", Address = "8 Linné Street, Gothenburg", EmploymentDate = new DateTime(2023, 1, 10), Salary = 42000m, BankAccount = "6123-456 789 012" },
                    new Employee { FullName = "Johan Ek", SocialNumber = "19790218-9988", Title = "Finance Manager", Email = "johan.ek@theoffice.com", Number = "+46 70-222 33 44", Address = "21 The Avenue, Gothenburg", EmploymentDate = new DateTime(2018, 5, 20), Salary = 51500m, BankAccount = "9020-11 223 34" },
                    new Employee { FullName = "Maja Holm", SocialNumber = "19990930-5544", Title = "HR Specialist", Email = "maja.holm@theoffice.com", Number = "+46 72-888 77 66", Address = "33 Vasa Street, Gothenburg", EmploymentDate = new DateTime(2024, 8, 12), Salary = 39000m, BankAccount = "3300-9909305544" },
                    new Employee { FullName = "Oskar Sjöberg", SocialNumber = "19910314-6677", Title = "Backend Developer", Email = "oskar.sjoberg@theoffice.com", Number = "+46 70-444 55 66", Address = "17 Haga Nygata, Gothenburg", EmploymentDate = new DateTime(2022, 4, 1), Salary = 47000m, BankAccount = "8105-9, 987 654 321-0" },
                    new Employee { FullName = "Lina Pettersson", SocialNumber = "19860825-3344", Title = "Account Manager", Email = "lina.pettersson@theoffice.com", Number = "+46 73-111 22 33", Address = "54 Korsvägen, Gothenburg", EmploymentDate = new DateTime(2020, 11, 15), Salary = 45500m, BankAccount = "5002-45 678 90" },
                    new Employee { FullName = "Viktor Dahl", SocialNumber = "19941207-7788", Title = "Frontend Developer", Email = "viktor.dahl@theoffice.com", Number = "+46 76-999 88 77", Address = "9 Majorna Street, Gothenburg", EmploymentDate = new DateTime(2023, 6, 5), Salary = 44000m, BankAccount = "6124-789 012 345" },
                    new Employee { FullName = "Emma Lundin", SocialNumber = "19900519-2233", Title = "QA Engineer", Email = "emma.lundin@theoffice.com", Number = "+46 70-666 77 88", Address = "28 Lindholmen Allé, Gothenburg", EmploymentDate = new DateTime(2021, 10, 18), Salary = 43500m, BankAccount = "9021-33 445 56" },
                    new Employee { FullName = "Ali Hassan", SocialNumber = "19850129-4455", Title = "DevOps Engineer", Email = "ali.hassan@theoffice.com", Number = "+46 72-333 44 55", Address = "14 Johanneberg Street, Gothenburg", EmploymentDate = new DateTime(2022, 2, 14), Salary = 52000m, BankAccount = "3300-8501294455" }
                };

                await context.Employees.AddRangeAsync(employees);
                await context.SaveChangesAsync();
            }

            if (!await context.Customers.AnyAsync())
            {
                var customers = new List<Customer>
                {
                    new Customer { Name = "Nordic Tech Corp", Email = "contact@nordictech.com", PhoneNumber = "+46 31-12 34 56", Address = "5 Lindholmspiren, Gothenburg", Notes = "Priority IT client with an ongoing support agreement." },
                    new Customer { Name = "West Coast Construction & Real Estate", Email = "info@westcoastbuild.com", PhoneNumber = "+46 31-98 76 54", Address = "14 Export Street, Hisings Backa", Notes = "Always billed upon completion of each project milestone." },
                    new Customer { Name = "Sunflower Café Ltd", Email = "hello@sunflowercafe.com", PhoneNumber = "+46 70-444 55 66", Address = "18 Haga New Street, Gothenburg", Notes = "Needs a new website and table booking system by spring." },
                    new Customer { Name = "Gothenburg Logistics Partner", Email = "finance@gbglogistics.com", PhoneNumber = "+46 31-55 66 77", Address = "22 Arendal Road, Gothenburg", Notes = "Point of contact is Anders; prefers email communication." },
                    new Customer { Name = "Studio Green Design", Email = "hello@studiogreen.com", PhoneNumber = "+46 73-111 22 33", Address = "10 Magazine Street, Gothenburg", Notes = "Partner agency for branding and graphic design." },
                    new Customer { Name = "Scandinavian Maritime Solutions", Email = "admin@scanmaritime.com", PhoneNumber = "+46 31-44 55 88", Address = "3 Amerikaskjulet, Gothenburg", Notes = "Requires quarterly fleet tracking system updates and 30-day payment terms." },
                    new Customer { Name = "Vasa Dental Clinic", Email = "reception@vasadental.se", PhoneNumber = "+46 31-77 88 99", Address = "25 Vasagatan, Gothenburg", Notes = "Booked recurring conference room sessions for staff training." },
                    new Customer { Name = "Avenyn Law Group", Email = "billing@avenynlaw.se", PhoneNumber = "+46 31-23 45 67", Address = "16 Kungsportsavenyen, Gothenburg", Notes = "High-security compliance requirements; direct invoicing to accounting." },
                    new Customer { Name = "Mölndal BioTech Innovations", Email = "projects@molndalbiotech.com", PhoneNumber = "+46 70-888 99 00", Address = "8 GoCo Health Innovation City, Mölndal", Notes = "Expanding internal portal with custom time-reporting modules." },
                    new Customer { Name = "Harbor City Retail Group", Email = "support@harborretail.se", PhoneNumber = "+46 31-66 77 88", Address = "40 Nordstadstorget, Gothenburg", Notes = "Point of contact is Sofia; interested in migrating legacy spreadsheets." }
                };

                await context.Customers.AddRangeAsync(customers);
                await context.SaveChangesAsync();
            }

            if (!await context.Projects.AnyAsync())
            {
                var projects = new List<Project>
                {
                    new Project { Name = "Cloud Migration & Security Upgrade", Description = "Migrating cloud infrastructure and upgrading security protocols.", IsCompleted = false, CustomerId = 1 },
                    new Project { Name = "New Project Management Portal", Description = "Developing a new portal for managing projects efficiently.", IsCompleted = true, CustomerId = 2 },
                    new Project { Name = "Website & Table Booking System", Description = "Creating a website with an integrated table booking system.", IsCompleted = false, CustomerId = 3 },
                    new Project { Name = "Automated Inventory Sync", Description = "Implementing automated synchronization for inventory management.", IsCompleted = false, CustomerId = 4 },
                    new Project { Name = "Brand Identity & Design System", Description = "Designing a new brand identity and comprehensive design system.", IsCompleted = true, CustomerId = 5 },
                    new Project { Name = "Fleet Telemetry & Route Dashboard", Description = "Developing a dashboard for fleet telemetry and route optimization.", IsCompleted = false, CustomerId = 6 },
                    new Project { Name = "Patient Booking & Reminder Integration", Description = "Integrating patient booking and reminder systems for improved healthcare management.", IsCompleted = true, CustomerId = 7 },
                    new Project { Name = "Encrypted Document Vault", Description = "Creating a secure vault for storing and managing encrypted documents.", IsCompleted = false, CustomerId = 8 },
                    new Project { Name = "Custom Time-Reporting & Lab Portal", Description = "Developing a custom time-reporting system and lab portal for efficient operations.", IsCompleted = false, CustomerId = 9 },
                    new Project { Name = "ERP & Legacy Data Migration", Description = "Migrating legacy data to a new ERP system for improved business processes.", IsCompleted = true, CustomerId = 10 }
                };

                await context.Projects.AddRangeAsync(projects);
                await context.SaveChangesAsync();
            }

            if (!await context.WorkSchedules.AnyAsync())
            {
                var workschedules = new List<WorkSchedule>
                {
                    new WorkSchedule { StartDate = new DateTime(2026, 11, 23, 8, 0, 0), EndDate = new DateTime(2026, 11, 23, 17, 0, 0), EmployeeId = 1 },
                    new WorkSchedule { StartDate = new DateTime(2026, 11, 23, 9, 0, 0), EndDate = new DateTime(2026, 11, 23, 18, 0, 0), EmployeeId = 2 },
                    new WorkSchedule { StartDate = new DateTime(2026, 11, 24, 8, 30, 0), EndDate = new DateTime(2026, 11, 24, 17, 30, 0), EmployeeId = 3 },
                    new WorkSchedule { StartDate = new DateTime(2026, 11, 24, 7, 30, 0), EndDate = new DateTime(2026, 11, 24, 16, 30, 0), EmployeeId = 4 },
                    new WorkSchedule { StartDate = new DateTime(2026, 11, 25, 8, 0, 0), EndDate = new DateTime(2026, 11, 25, 16, 0, 0), EmployeeId = 5 },
                    new WorkSchedule { StartDate = new DateTime(2026, 11, 25, 9, 0, 0), EndDate = new DateTime(2026, 11, 25, 17, 30, 0), EmployeeId = 6 },
                    new WorkSchedule { StartDate = new DateTime(2026, 11, 26, 8, 0, 0), EndDate = new DateTime(2026, 11, 26, 17, 0, 0), EmployeeId = 7 },
                    new WorkSchedule { StartDate = new DateTime(2026, 11, 26, 8, 30, 0), EndDate = new DateTime(2026, 11, 26, 17, 0, 0), EmployeeId = 8 },
                    new WorkSchedule { StartDate = new DateTime(2026, 11, 27, 7, 30, 0), EndDate = new DateTime(2026, 11, 27, 16, 0, 0), EmployeeId = 9 },
                    new WorkSchedule { StartDate = new DateTime(2026, 11, 27, 9, 0, 0), EndDate = new DateTime(2026, 11, 27, 18, 0, 0), EmployeeId = 10 }
                };

                await context.WorkSchedules.AddRangeAsync(workschedules);
                await context.SaveChangesAsync();
            }

            if (!await context.Invoices.AnyAsync())
            {
                var invoices = new List<Invoice>
{
                    new Invoice { InvoiceNumber = "INV-2026-001", DeadLine = new DateOnly(2026, 12, 31), DateSent = new DateOnly(2026, 12, 1), TotalAmount = 45000m, IsPaid = false, HourlyRate = 900m, ProjectId = 1, CustomerId = 1 },
                    new Invoice { InvoiceNumber = "INV-2026-002", DeadLine = new DateOnly(2027, 1, 1), DateSent = new DateOnly(2026, 12, 2), TotalAmount = 85000m, IsPaid = true, HourlyRate = 850m, ProjectId = 2, CustomerId = 2 },
                    new Invoice { InvoiceNumber = "INV-2026-003", DeadLine = new DateOnly(2027, 1, 2), DateSent = new DateOnly(2026, 12, 3), TotalAmount = 22500m, IsPaid = false, HourlyRate = 750m, ProjectId = 3, CustomerId = 3 },
                    new Invoice { InvoiceNumber = "INV-2026-004", DeadLine = new DateOnly(2027, 1, 3), DateSent = new DateOnly(2026, 12, 4), TotalAmount = 66500m, IsPaid = false, HourlyRate = 950m, ProjectId = 4, CustomerId = 4 },
                    new Invoice { InvoiceNumber = "INV-2026-005", DeadLine = new DateOnly(2027, 1, 4), DateSent = new DateOnly(2026, 12, 5), TotalAmount = 32000m, IsPaid = true, HourlyRate = 800m, ProjectId = 5, CustomerId = 5 },
                    new Invoice { InvoiceNumber = "INV-2026-006", DeadLine = new DateOnly(2027, 1, 5), DateSent = new DateOnly(2026, 12, 6), TotalAmount = 54000m, IsPaid = false, HourlyRate = 900m, ProjectId = 6, CustomerId = 6 },
                    new Invoice { InvoiceNumber = "INV-2026-007", DeadLine = new DateOnly(2027, 1, 6), DateSent = new DateOnly(2026, 12, 7), TotalAmount = 34000m, IsPaid = true, HourlyRate = 850m, ProjectId = 7, CustomerId = 7 },
                    new Invoice { InvoiceNumber = "INV-2026-008", DeadLine = new DateOnly(2027, 1, 7), DateSent = new DateOnly(2026, 12, 8), TotalAmount = 76000m, IsPaid = false, HourlyRate = 950m, ProjectId = 8, CustomerId = 8 },
                    new Invoice { InvoiceNumber = "INV-2026-009", DeadLine = new DateOnly(2027, 1, 8), DateSent = new DateOnly(2026, 12, 9), TotalAmount = 48000m, IsPaid = false, HourlyRate = 800m, ProjectId = 9, CustomerId = 9 },
                    new Invoice { InvoiceNumber = "INV-2026-010", DeadLine = new DateOnly(2027, 1, 9), DateSent = new DateOnly(2026, 12, 10), TotalAmount = 63750m, IsPaid = true, HourlyRate = 850m, ProjectId = 10, CustomerId = 10 }
                };

                await context.Invoices.AddRangeAsync(invoices);
                await context.SaveChangesAsync();
            }

            if (!await context.TimeReports.AnyAsync())
            {
                var timeReports = new List<TimeReport>
                {
                    new TimeReport { Description = "Configured Azure cloud environment and firewall rules", Hours = 8.0m, Date = new DateOnly(2026, 11, 23), ProjectId = 1, EmployeeId = 1 },
                    new TimeReport { Description = "Sprint planning and client stakeholder alignment", Hours = 6.5m, Date = new DateOnly(2026, 11, 23), ProjectId = 2, EmployeeId = 2 },
                    new TimeReport { Description = "Designed wireframes for table reservation flow", Hours = 7.5m, Date = new DateOnly(2026, 11, 24), ProjectId = 3, EmployeeId = 3 },
                    new TimeReport { Description = "Reviewed warehouse API billing and cost estimates", Hours = 4.0m, Date = new DateOnly(2026, 11, 24), ProjectId = 4, EmployeeId = 4 },
                    new TimeReport { Description = "Prepared onboarding guidelines for design team", Hours = 5.0m, Date = new DateOnly(2026, 11, 25), ProjectId = 5, EmployeeId = 5 },
                    new TimeReport { Description = "Built REST API endpoints for real-time GPS vessel tracking", Hours = 7.5m, Date = new DateOnly(2026, 11, 25), ProjectId = 6, EmployeeId = 6 },
                    new TimeReport { Description = "Coordinated SMS reminder testing with clinic staff", Hours = 6.0m, Date = new DateOnly(2026, 11, 26), ProjectId = 7, EmployeeId = 7 },
                    new TimeReport { Description = "Implemented client-side encryption for uploaded legal files", Hours = 8.0m, Date = new DateOnly(2026, 11, 26), ProjectId = 8, EmployeeId = 8 },
                    new TimeReport { Description = "Executed automated regression tests on lab time-logging forms", Hours = 6.5m, Date = new DateOnly(2026, 11, 27), ProjectId = 9, EmployeeId = 9 },
                    new TimeReport { Description = "Set up CI/CD deployment pipeline and validated legacy CSV import", Hours = 8.0m, Date = new DateOnly(2026, 11, 27), ProjectId = 10, EmployeeId = 10 }
                };

                await context.TimeReports.AddRangeAsync(timeReports);
                await context.SaveChangesAsync();
            }

            if (!await context.ConferenceRooms.AnyAsync())
            {
                var conferenceRooms = new List<ConferenceRoom>
                {
                    new ConferenceRoom { Name = "The Boardroom" },
                    new ConferenceRoom { Name = "Innovation Lab" },
                    new ConferenceRoom { Name = "Harbor View" },
                    new ConferenceRoom { Name = "Focus Pod A" },
                    new ConferenceRoom { Name = "Skyline Lounge" },
                    new ConferenceRoom { Name = "Executive Suite" },
                    new ConferenceRoom { Name = "Brainstorm Studio" },
                    new ConferenceRoom { Name = "Gothenburg Pier" },
                    new ConferenceRoom { Name = "Focus Pod B" },
                    new ConferenceRoom { Name = "The Atrium" }
                };

                await context.ConferenceRooms.AddRangeAsync(conferenceRooms);
                await context.SaveChangesAsync();
            }

            if (!await context.EmployeeAbsences.AnyAsync())
            {
                var employeeAbsences = new List<EmployeeAbsence>
                {
                    new EmployeeAbsence { Type = "Sick Leave", StartDate = new DateTime(2026, 11, 2, 8, 0, 0), EndDate = new DateTime(2026, 11, 4, 17, 0, 0), Description = "Seasonal flu recovery", EmployeeId = 1 },
                    new EmployeeAbsence { Type = "Vacation", StartDate = new DateTime(2026, 12, 21, 8, 0, 0), EndDate = new DateTime(2026, 12, 31, 17, 0, 0), Description = "Christmas and New Year holiday", EmployeeId = 2 },
                    new EmployeeAbsence { Type = "Parental Leave", StartDate = new DateTime(2026, 11, 16, 8, 0, 0), EndDate = new DateTime(2026, 11, 20, 17, 0, 0), Description = "Scheduled parental leave with newborn", EmployeeId = 3 },
                    new EmployeeAbsence { Type = "Care Of Sick Child", StartDate = new DateTime(2026, 11, 26, 13, 0, 0), EndDate = new DateTime(2026, 11, 26, 15, 0, 0), Description = "Pediatrician visit with sick child", EmployeeId = 4 },
                    new EmployeeAbsence { Type = "Vacation", StartDate = new DateTime(2026, 12, 4, 8, 0, 0), EndDate = new DateTime(2026, 12, 4, 17, 0, 0), Description = "Day off for moving to a new apartment", EmployeeId = 5 },
                    new EmployeeAbsence { Type = "Sick Leave", StartDate = new DateTime(2026, 11, 10, 8, 0, 0), EndDate = new DateTime(2026, 11, 11, 17, 0, 0), Description = "Migraine and fever", EmployeeId = 6 },
                    new EmployeeAbsence { Type = "Vacation", StartDate = new DateTime(2026, 12, 23, 8, 0, 0), EndDate = new DateTime(2026, 12, 30, 17, 0, 0), Description = "Winter ski trip in Sälen", EmployeeId = 7 },
                    new EmployeeAbsence { Type = "Care Of Sick Child", StartDate = new DateTime(2026, 11, 18, 8, 0, 0), EndDate = new DateTime(2026, 11, 19, 17, 0, 0), Description = "Preschool closed due to stomach flu outbreak", EmployeeId = 8 },
                    new EmployeeAbsence { Type = "Parental Leave", StartDate = new DateTime(2026, 12, 7, 8, 0, 0), EndDate = new DateTime(2026, 12, 18, 17, 0, 0), Description = "Two-week scheduled parental leave", EmployeeId = 9 },
                    new EmployeeAbsence { Type = "Vacation", StartDate = new DateTime(2026, 12, 11, 12, 0, 0), EndDate = new DateTime(2026, 12, 11, 17, 0, 0), Description = "Half-day off for personal errands", EmployeeId = 10 }
                };

                await context.EmployeeAbsences.AddRangeAsync(employeeAbsences);
                await context.SaveChangesAsync();
            }

            if (!await context.Bookings.AnyAsync())
            {
                var bookings = new List<Booking>
{
                    new Booking { Description = "Cloud migration architecture review", StartTime = new DateTime(2026, 12, 1, 10, 0, 0), EndTime = new DateTime(2026, 12, 1, 11, 30, 0), EmployeeId = 1, CustomerId = 1, ConferenceRoomId = 1 },
                    new Booking { Description = "Project portal kickoff and sprint demo", StartTime = new DateTime(2026, 12, 1, 13, 0, 0), EndTime = new DateTime(2026, 12, 1, 14, 30, 0), EmployeeId = 2, CustomerId = 2, ConferenceRoomId = 2 },
                    new Booking { Description = "UI/UX wireframe presentation for booking flow", StartTime = new DateTime(2026, 12, 2, 9, 30, 0), EndTime = new DateTime(2026, 12, 2, 11, 0, 0), EmployeeId = 3, CustomerId = 3, ConferenceRoomId = 3 },
                    new Booking { Description = "Q4 budget and inventory sync contract review", StartTime = new DateTime(2026, 12, 2, 14, 0, 0), EndTime = new DateTime(2026, 12, 2, 15, 0, 0), EmployeeId = 4, CustomerId = 4, ConferenceRoomId = 4 },
                    new Booking { Description = "Brand identity workshop and creative alignment", StartTime = new DateTime(2026, 12, 3, 10, 0, 0), EndTime = new DateTime(2026, 12, 3, 12, 0, 0), EmployeeId = 5, CustomerId = 5, ConferenceRoomId = 5 },
                    new Booking { Description = "Fleet telemetry dashboard technical scoping", StartTime = new DateTime(2026, 12, 3, 13, 30, 0), EndTime = new DateTime(2026, 12, 3, 15, 0, 0), EmployeeId = 6, CustomerId = 6, ConferenceRoomId = 6 },
                    new Booking { Description = "Dental clinic SMS integration onboarding session", StartTime = new DateTime(2026, 12, 4, 10, 0, 0), EndTime = new DateTime(2026, 12, 4, 11, 30, 0), EmployeeId = 7, CustomerId = 7, ConferenceRoomId = 7 },
                    new Booking { Description = "Legal document vault security audit and demo", StartTime = new DateTime(2026, 12, 4, 14, 0, 0), EndTime = new DateTime(2026, 12, 4, 15, 30, 0), EmployeeId = 8, CustomerId = 8, ConferenceRoomId = 8 },
                    new Booking { Description = "BioTech lab portal QA review and sign-off", StartTime = new DateTime(2026, 12, 7, 9, 0, 0), EndTime = new DateTime(2026, 12, 7, 10, 30, 0), EmployeeId = 9, CustomerId = 9, ConferenceRoomId = 9 },
                    new Booking { Description = "ERP migration go-live readiness meeting", StartTime = new DateTime(2026, 12, 7, 13, 0, 0), EndTime = new DateTime(2026, 12, 7, 14, 30, 0), EmployeeId = 10, CustomerId = 10, ConferenceRoomId = 10 }
};

                await context.Bookings.AddRangeAsync(bookings);
                await context.SaveChangesAsync();
            }
        }
    }
}