using System.Net.Http.Json;
using MauiXAML.Models;

namespace MauiXAML.Services
{
    public class StudentService : IstudentServices
    {
        private readonly HttpClient _httpClient;

        public StudentService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7050/api/")
            };
        }

        public async Task<List<StudentModel>> GetStudentsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<StudentModel>>("student");
        }

        public async Task<int> AddStudentAsync(StudentModel student)
        {
            var response = await _httpClient.PostAsJsonAsync("student", student);
            return response.IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateStudentAsync(StudentModel student)
        {
            var response = await _httpClient.PutAsJsonAsync($"student/{student.StudentId}", student);
            return response.IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteStudentAsync(StudentModel student)
        {
            var response = await _httpClient.DeleteAsync($"student/{student.StudentId}");
            return response.IsSuccessStatusCode ? 1 : 0;
        }
    }
}
