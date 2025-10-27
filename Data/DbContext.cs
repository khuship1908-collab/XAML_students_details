using MauiXAML.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace MauiXAML.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<StudentModel> Students { get; set; }

        public AppDbContext()
        {
            try
            {
                // Test SQL Connection
                var conn = new SqlConnection(
                    "Data Source=DESKTOP-R02066R;Initial Catalog=StudentsDB;Integrated Security=True;TrustServerCertificate=True;");
                conn.Open();
                System.Diagnostics.Debug.WriteLine("✅ SQL Connection Successful!");
                conn.Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("❌ SQL ERROR: " + ex.Message);
                throw;
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=DDESKTOP-R02066R;Initial Catalog=StudentsDB;Integrated Security=True;TrustServerCertificate=True;");
            }
        }
    }
}
