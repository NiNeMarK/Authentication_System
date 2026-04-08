using Authentication_System.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Authentication_System.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // กำหนด Table ในฐานข้อมูล
        public DbSet<UserLogin> UserLogin { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // สำหรับ .NET 10 คุณสามารถกำหนดค่าตั้งต้นแบบ Global ได้ที่นี่
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ตัวอย่างการทำ Index ให้ Username ห้ามซ้ำ
            modelBuilder.Entity<UserLogin>()
                .HasIndex(u => u.Username)
                .IsUnique();
        }
    }
}
