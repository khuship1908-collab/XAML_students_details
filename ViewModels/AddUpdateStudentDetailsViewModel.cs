using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiXAML.Models;
using MauiXAML.Services;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MauiXAML.ViewModels
{
    [QueryProperty(nameof(StudentDetail), "StudentDetail")]
    public partial class AddUpdateStudentDetailsViewModel : ObservableObject
    {
        private readonly IstudentServices _studentService;

        [ObservableProperty]
        private StudentModel studentDetail = new();

        [ObservableProperty]
        private string saveButtonText = "Save";

        [ObservableProperty]
        private string pageTitle;

        // Observable properties for field errors
        [ObservableProperty]
        private string firstNameError;

        [ObservableProperty]
        private string lastNameError;

        [ObservableProperty]
        private string emailError;
        [ObservableProperty]
        private string phoneError;

        public AddUpdateStudentDetailsViewModel(IstudentServices studentService)
        {
            _studentService = studentService;
        }

        partial void OnStudentDetailChanged(StudentModel value)
        {
            SaveButtonText = value != null && value.StudentId > 0 ? "Update" : "Save";
        }
        public void Initialize(StudentModel? student = null)
        {
            if (student != null && student.StudentId > 0)
            {
                StudentDetail = student;
                PageTitle = "✏️ Edit Student";
                SaveButtonText = "Update";
            }
            else
            {
                StudentDetail = new StudentModel();
                PageTitle = "➕ Add New Student";
                SaveButtonText = "Add";
            }
        }
        [RelayCommand]
        public async Task AddUpdateStudentAsync()
        {
            if (!ValidateStudent())
                return;
            var existingStudents = await _studentService.GetStudentsAsync();

            bool emailExists = existingStudents.Any(s =>
                s.Email.Equals(StudentDetail.Email, StringComparison.OrdinalIgnoreCase)
                && s.StudentId != StudentDetail.StudentId);

            bool phoneExists = existingStudents.Any(s =>
                s.PhoneNumber == StudentDetail.PhoneNumber
                && s.StudentId != StudentDetail.StudentId);

            if (emailExists || phoneExists)
            {
                string duplicateField = emailExists ? "Email" : "Phone number";
                await Shell.Current.DisplayAlert("Warning",
                    $"A student with this {duplicateField} already exists.",
                    "OK");
                return;
            }
            int response = StudentDetail.StudentId > 0
                ? await _studentService.UpdateStudentAsync(StudentDetail)
                : await _studentService.AddStudentAsync(StudentDetail);

            if (response > 0)
            {
                await Shell.Current.DisplayAlert("Success", "Student info saved successfully!", "OK");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", "Something went wrong.", "OK");
            }
        }


        private bool ValidateStudent()
        {
            bool isValid = true;

            // Reset previous errors
            FirstNameError = LastNameError = EmailError = PhoneError = string.Empty;

            if (string.IsNullOrWhiteSpace(StudentDetail.FirstName))
            {
                FirstNameError = "First name is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(StudentDetail.LastName))
            {
                LastNameError = "Last name is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(StudentDetail.Email) ||
                !new EmailAddressAttribute().IsValid(StudentDetail.Email))
            {
                EmailError = "Invalid email address";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(StudentDetail.PhoneNumber))
            {
                PhoneError = "Phone number is required";
                isValid = false;
            }
            else if (!Regex.IsMatch(StudentDetail.PhoneNumber, @"^\d{10}$"))
            {
                PhoneError = "Enter a valid 10-digit phone number";
                isValid = false;
            }

            return isValid;
        }

    }
}
