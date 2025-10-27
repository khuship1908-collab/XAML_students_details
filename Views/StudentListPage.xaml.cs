using MauiXAML.ViewModels;

namespace MauiXAML.Views;

public partial class StudentListPage : ContentPage
{
    private readonly StudentListPageviewModel _viewModel;

    public StudentListPage(StudentListPageviewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
         _viewModel.GetStudentList();
    }
}
