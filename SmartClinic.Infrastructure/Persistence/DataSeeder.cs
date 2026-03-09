using Microsoft.AspNetCore.Identity;
using SmartClinic.Domain.Entities;

namespace SmartClinic.Infrastructure.Persistence
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context,
                                           UserManager<AppUser> userManager)
        {
           
            if (!context.Specialties.Any())
            {
                context.Specialties.AddRange(
                    new Specialty { Name = "طب عام" },
                    new Specialty { Name = "قلب وأوعية دموية" },
                    new Specialty { Name = "أطفال" },
                    new Specialty { Name = "عظام" }
                );
                await context.SaveChangesAsync();
            }

            
            if (!context.Doctors.Any())
            {
                var specialty1 = context.Specialties.First(s => s.Name == "طب عام");
                var specialty2 = context.Specialties.First(s => s.Name == "قلب وأوعية دموية");

                context.Doctors.AddRange(
                    new Doctor
                    {
                        FullName = "د. أحمد محمد علي",
                        Email = "ahmed@smartclinic.com",
                        PhoneNumber = "01012345678",
                        SpecialtyId = specialty1.Id
                    },
                    new Doctor
                    {
                        FullName = "د. سارة خالد",
                        Email = "sara@smartclinic.com",
                        PhoneNumber = "01098765432",
                        SpecialtyId = specialty2.Id
                    }
                );
                await context.SaveChangesAsync();
            }

            if (!context.Patients.Any())
            {
                context.Patients.AddRange(
                    new Patient
                    {
                        FullName = "محمد عبدالله",
                        PhoneNumber = "01111111111",
                        Address = "القاهرة، مدينة نصر",
                        DateOfBirth = new DateTime(1985, 6, 15)
                    },
                    new Patient
                    {
                        FullName = "فاطمة حسن",
                        PhoneNumber = "01222222222",
                        Address = "الإسكندرية، سموحة",
                        DateOfBirth = new DateTime(1990, 3, 20)
                    },
                    new Patient
                    {
                        FullName = "خالد إبراهيم",
                        PhoneNumber = "01333333333",
                        Address = "الجيزة، الدقي",
                        DateOfBirth = new DateTime(1978, 11, 5)
                    }
                );
                await context.SaveChangesAsync();
            }

            if (!context.Appointments.Any())
            {
                var doctor1 = context.Doctors.First();
                var doctor2 = context.Doctors.Skip(1).First();
                var patient1 = context.Patients.First();
                var patient2 = context.Patients.Skip(1).First();
                var patient3 = context.Patients.Skip(2).First();

                var app1 = new Appointment
                {
                    AppointmentDate = DateTime.Now.AddDays(-30),
                    Status = "Completed",
                    PatientId = patient1.Id,
                    DoctorId = doctor1.Id,
                    Diagnosis = new Diagnosis
                    {
                        Description = "التهاب في الحلق مع ارتفاع في الحرارة",
                        Notes = "حرارة 38.5 وألم عند البلع"
                    },
                    Prescriptions = new List<Prescription>
                    {
                        new Prescription
                        {
                            MedicationName = "أموكسيسيلين",
                            Dosage         = "500mg",
                            Instructions   = "3 مرات يومياً لمدة 7 أيام"
                        },
                        new Prescription
                        {
                            MedicationName = "باراسيتامول",
                            Dosage         = "500mg",
                            Instructions   = "عند الحاجة كل 6 ساعات"
                        }
                    }
                };

                var app2 = new Appointment
                {
                    AppointmentDate = DateTime.Now.AddDays(-15),
                    Status = "Completed",
                    PatientId = patient1.Id,
                    DoctorId = doctor1.Id,
                    Diagnosis = new Diagnosis
                    {
                        Description = "صداع شديد مع دوخة",
                        Notes = "ضغط الدم مرتفع قليلاً"
                    },
                    Prescriptions = new List<Prescription>
                    {
                        new Prescription
                        {
                            MedicationName = "إيبوبروفين",
                            Dosage         = "400mg",
                            Instructions   = "مرتين يومياً بعد الأكل"
                        }
                    }
                };

                var app3 = new Appointment
                {
                    AppointmentDate = DateTime.Today.AddDays(1).AddHours(10),
                    Status = "Scheduled",
                    PatientId = patient2.Id,
                    DoctorId = doctor2.Id
                };

                var app4 = new Appointment
                {
                    AppointmentDate = DateTime.Now.AddDays(-7),
                    Status = "Completed",
                    PatientId = patient3.Id,
                    DoctorId = doctor1.Id,
                    Diagnosis = new Diagnosis
                    {
                        Description = "آلام في الظهر والمفاصل",
                        Notes = "ألم مزمن في أسفل الظهر"
                    },
                    Prescriptions = new List<Prescription>
                    {
                        new Prescription
                        {
                            MedicationName = "فولتارين",
                            Dosage         = "75mg",
                            Instructions   = "مرة يومياً لمدة 5 أيام"
                        }
                    }
                };

                context.Appointments.AddRange(app1, app2, app3, app4);
                await context.SaveChangesAsync();
            }

            
            if (!userManager.Users.Any())
            {
                var admin = new AppUser
                {
                    UserName = "admin@smartclinic.com",
                    Email = "admin@smartclinic.com",
                    FullName = "مدير النظام"
                };
                await userManager.CreateAsync(admin, "Admin@123");
            }
        }
    }
}