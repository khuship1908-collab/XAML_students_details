using Azure;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiXAML.Models;
using MauiXAML.Services;
using MauiXAML.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiXAML.ViewModels
{
    public partial class StudentListPageviewModel : ObservableObject
    {
        public ObservableCollection<StudentModel> Students { get; set; } = new ObservableCollection<StudentModel>();

        private readonly IstudentServices _studentServices;
        public StudentListPageviewModel(IstudentServices studentServices)
        {
            _studentServices = studentServices;
        }

        [RelayCommand]
        public async void AddUpdateStudent()
        {
            await AppShell.Current.GoToAsync(nameof(AddUpdateStudentsListDetails));
        }
        [RelayCommand]
        public async void GetStudentList()
        {
            var studentList = await _studentServices.GetStudentsAsync();
            if (studentList.Count > 0)
            {
                Students.Clear();

                foreach (var student in studentList)
                {
                    Students.Add(student);
                }
            }
        }
        [RelayCommand]
        public async void DisplayAction(StudentModel studentModel)
        {
            var responce = await AppShell.Current.DisplayActionSheet("Select an Option", "cancel", null, "Edit", "Delete");
            if (responce == "Edit")
            {
                var param = new Dictionary<string, object>
                {
                    { "StudentDetail", studentModel } // Pass student to Add/Edit page
                               };
                await Shell.Current.GoToAsync(nameof(AddUpdateStudentsListDetails), param);
            }
            else if (responce == "Delete")
            {
                bool confirmDelete = await App.Current.MainPage.DisplayAlert(
                    "Confirm Delete",
                    $"Are you sure you want to delete {studentModel.FirstName} {studentModel.LastName}?",
                    "Yes", "No");

                if (confirmDelete)
                {
                    var deleteResponse = await _studentServices.DeleteStudentAsync(studentModel);
                    if (deleteResponse > 0)
                    {
                        await App.Current.MainPage.DisplayAlert("Deleted", "Student record deleted successfully.", "OK");
                        GetStudentList();
                    }
                }
            }

        }
    }
}
