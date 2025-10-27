using MauiXAML.Data;
using MauiXAML.Models;
using Microsoft.EntityFrameworkCore;
using SQLite;

namespace MauiXAML.Services
{
    public class StudentService : IstudentServices
    {
        private readonly AppDbContext _context;
        private SQLiteAsyncConnection _dbConnection;

       public StudentService()
        {
            _ = SetupDb(); // fire and forget initialization
        }
        private async Task SetupDb()
        {
            if (_dbConnection == null)
            {
                string dbPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "students.db3");

                _dbConnection = new SQLiteAsyncConnection(dbPath);
                await _dbConnection.CreateTableAsync<StudentModel>();

                System.Diagnostics.Debug.WriteLine("✅ Local SQLite DB setup done at: " + dbPath);
            }
        }
         public async Task<int> AddStudentAsync(StudentModel student)
        {
            return await _dbConnection.InsertAsync(student);
        }

        public async Task<int> UpdateStudentAsync(StudentModel student)
        {
            return await _dbConnection.UpdateAsync(student);
        }

        public async Task<int> DeleteStudentAsync(StudentModel student)
        {
            return await _dbConnection.DeleteAsync(student);
        }

        public async Task<List<StudentModel>> GetStudentsAsync()
        {
            return await _dbConnection.Table<StudentModel>().ToListAsync();
        }
    }
}
