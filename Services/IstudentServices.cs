using MauiXAML.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiXAML.Services
{
    public interface IstudentServices
    {
        Task<List<StudentModel>> GetStudentsAsync();
        Task<int> AddStudentAsync(StudentModel studentModel);
        Task<int> UpdateStudentAsync(StudentModel studentModel);

        Task<int> DeleteStudentAsync(StudentModel studentModel);
    }
}
