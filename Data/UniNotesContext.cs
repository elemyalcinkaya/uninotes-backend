using Microsoft.EntityFrameworkCore;
using UniNotes_backend.Models;

namespace UniNotes_backend.Data
{
    public class UniNotesContext : DbContext
    {
        public UniNotesContext(DbContextOptions<UniNotesContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Note> Notes { get; set; }
        public DbSet<Models.File> Files { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<NoteTag> NoteTags { get; set; }
        public DbSet<Download> Downloads { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<ReportReason> ReportReasons { get; set; }
        public DbSet<Report> Reports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
                entity.Property(e => e.Password).HasMaxLength(200).IsRequired();
            });

            // Note configuration
            modelBuilder.Entity<Note>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
                entity.Property(e => e.CourseCode).HasMaxLength(50);
                entity.Property(e => e.Summary).HasColumnType("nvarchar(max)");

                entity.HasOne(e => e.User)
                    .WithMany(u => u.Notes)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // File configuration
            modelBuilder.Entity<Models.File>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
                entity.Property(e => e.FileUrl).HasMaxLength(500).IsRequired();

                entity.HasOne(e => e.Note)
                    .WithMany(n => n.Files)
                    .HasForeignKey(e => e.NoteId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.Files)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ContactMessage configuration
            modelBuilder.Entity<ContactMessage>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
                entity.Property(e => e.Subject).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Message).HasColumnType("nvarchar(max)").IsRequired();
                entity.Property(e => e.IsRead).HasDefaultValue(false);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            // Course configuration
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.CourseCode).IsUnique();
                entity.Property(e => e.CourseCode).HasMaxLength(50).IsRequired();
                entity.Property(e => e.CourseName).HasMaxLength(200);
            });

            // Seed Course Data
            var courses = new List<Course>();
            int courseId = 1;
            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // 1st Year - 1st Semester
            var year1sem1 = new[] { "COM1001", "COM1013", "PHY0101", "PHY0151", "MTH0141", "TUR101", "HIS101", "OUL101", "ENG101", "GENELSOSSEC" };
            foreach (var code in year1sem1)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 1, Semester = 1, IsElective = code == "GENELSOSSEC", CreatedAt = seedDate });
            }

            // 1st Year - 2nd Semester
            var year1sem2 = new[] { "COM1002", "PHY0102", "PHY0152", "MTH0142", "MTH0120", "TUR102", "HIS102", "OUL102", "ENG102" };
            foreach (var code in year1sem2)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 1, Semester = 2, CreatedAt = seedDate });
            }

            // 2nd Year - 1st Semester
            var year2sem1Required = new[] { "COM2039", "COM2043", "COM2067", "COM2077", "ENG201" };
            var year2sem1Elective = new[] { "COMTE02", "UNVSEC" };
            foreach (var code in year2sem1Required)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 2, Semester = 1, CreatedAt = seedDate });
            }
            foreach (var code in year2sem1Elective)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 2, Semester = 1, IsElective = true, CreatedAt = seedDate });
            }

            // 2nd Year - 2nd Semester
            var year2sem2Group1 = new[] { "COM2501", "COM2537", "COM2553" };
            var year2sem2Group2 = new[] { "COM2044", "COM2058", "STA250", "MTH0210", "ENG202" };
            var year2sem2Group3 = new[] { "COM2502", "COM2534", "COM2536", "PEN218" };
            foreach (var code in year2sem2Group1)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 2, Semester = 2, IsElective = true, CreatedAt = seedDate });
            }
            foreach (var code in year2sem2Group2)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 2, Semester = 2, CreatedAt = seedDate });
            }
            foreach (var code in year2sem2Group3)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 2, Semester = 2, IsElective = true, CreatedAt = seedDate });
            }

            // 3rd Year - 1st Semester
            var year3sem1Required = new[] { "COM3025", "COM3035", "COM3067", "COM3071", "SCS301" };
            var year3sem1Elective1 = new[] { "COMTE03" };
            var year3sem1Elective2 = new[] { "COM3537", "COM3533", "COM3549", "COM3551", "COM3557", "EEE317", "ENE355" };
            foreach (var code in year3sem1Required)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 3, Semester = 1, CreatedAt = seedDate });
            }
            foreach (var code in year3sem1Elective1)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 3, Semester = 1, IsElective = true, CreatedAt = seedDate });
            }
            foreach (var code in year3sem1Elective2)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 3, Semester = 1, IsElective = true, CreatedAt = seedDate });
            }

            // 3rd Year - 2nd Semester
            var year3sem2Required = new[] { "COM3032", "COM3064", "COM3068", "COM3076", "COM3072", "PPL302" };
            var year3sem2Elective = new[] { "COM3536", "COM3542", "COM3548", "COM3576", "COM3596" };
            foreach (var code in year3sem2Required)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 3, Semester = 2, CreatedAt = seedDate });
            }
            foreach (var code in year3sem2Elective)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 3, Semester = 2, IsElective = true, CreatedAt = seedDate });
            }

            // 4th Year - 1st Semester
            var year4sem1Required = new[] { "COM4061", "COM4099" };
            var year4sem1Elective1 = new[] { "COMTE04" };
            var year4sem1Elective2 = new[] { "COM4501", "COM4503", "COM4505", "COM4507", "COM4509", "COM4511", "COM4513" };
            foreach (var code in year4sem1Required)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 4, Semester = 1, CreatedAt = seedDate });
            }
            foreach (var code in year4sem1Elective1)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 4, Semester = 1, IsElective = true, CreatedAt = seedDate });
            }
            foreach (var code in year4sem1Elective2)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 4, Semester = 1, IsElective = true, CreatedAt = seedDate });
            }

            // 4th Year - 2nd Semester
            var year4sem2Elective1 = new[] { "COM4521", "COM4523", "COM4525", "COM4527", "COM4529", "COM4531", "COM4533", "COM4535", "COM4537" };
            var year4sem2Required = new[] { "COM4062" };
            var year4sem2Elective2 = new[] { "COM4502" };
            foreach (var code in year4sem2Elective1)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 4, Semester = 2, IsElective = true, CreatedAt = seedDate });
            }
            foreach (var code in year4sem2Required)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 4, Semester = 2, CreatedAt = seedDate });
            }
            foreach (var code in year4sem2Elective2)
            {
                courses.Add(new Course { Id = courseId++, CourseCode = code, ClassLevel = 4, Semester = 2, IsElective = true, CreatedAt = seedDate });
            }

            modelBuilder.Entity<Course>().HasData(courses);

            // Tag configuration
            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // NoteTag configuration (Many-to-Many)
            modelBuilder.Entity<NoteTag>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.HasOne(e => e.Note)
                    .WithMany()
                    .HasForeignKey(e => e.NoteId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Tag)
                    .WithMany(t => t.NoteTags)
                    .HasForeignKey(e => e.TagId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.NoteId, e.TagId }).IsUnique();
            });

            // Download configuration
            modelBuilder.Entity<Download>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Note)
                    .WithMany()
                    .HasForeignKey(e => e.NoteId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.File)
                    .WithMany()
                    .HasForeignKey(e => e.FileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Favorite configuration
            modelBuilder.Entity<Favorite>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Note)
                    .WithMany()
                    .HasForeignKey(e => e.NoteId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.UserId, e.NoteId }).IsUnique();
            });

            // Seed Tag Data
            var tags = new[]
            {
                new Tag { Id = 1, Name = "Midterm Exam", CreatedAt = seedDate },
                new Tag { Id = 2, Name = "Final Exam", CreatedAt = seedDate },
                new Tag { Id = 3, Name = "Summary Notes", CreatedAt = seedDate },
                new Tag { Id = 4, Name = "Lecture Notes", CreatedAt = seedDate },
                new Tag { Id = 5, Name = "Lab Notes", CreatedAt = seedDate },
                new Tag { Id = 6, Name = "Assignment", CreatedAt = seedDate },
                new Tag { Id = 7, Name = "Project", CreatedAt = seedDate },
                new Tag { Id = 8, Name = "Quiz", CreatedAt = seedDate }
            };

            modelBuilder.Entity<Tag>().HasData(tags);

            // ReportReason configuration
            modelBuilder.Entity<ReportReason>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ReasonText).HasMaxLength(100).IsRequired();
            });

            // Seed ReportReason Data
            var reportReasons = new[]
            {
                new ReportReason { Id = 1, ReasonText = "Inappropriate Content", CreatedAt = seedDate },
                new ReportReason { Id = 2, ReasonText = "Copyright Violation", CreatedAt = seedDate },
                new ReportReason { Id = 3, ReasonText = "Incorrect Information", CreatedAt = seedDate },
                new ReportReason { Id = 4, ReasonText = "Spam or Misleading", CreatedAt = seedDate },
                new ReportReason { Id = 5, ReasonText = "Other", CreatedAt = seedDate }
            };

            modelBuilder.Entity<ReportReason>().HasData(reportReasons);

            // Report configuration
            modelBuilder.Entity<Report>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Note)
                    .WithMany()
                    .HasForeignKey(e => e.NoteId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.ReportReason)
                    .WithMany(r => r.Reports)
                    .HasForeignKey(e => e.ReportReasonId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
