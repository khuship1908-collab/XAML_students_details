using MauiXAML.Models;
using MauiXAML.ViewModels;

namespace MauiXAML.Views;

public partial class AddUpdateStudentsListDetails : ContentPage
{
    private readonly AddUpdateStudentDetailsViewModel _viewModel;

    public AddUpdateStudentsListDetails(AddUpdateStudentDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_viewModel.StudentDetail != null && _viewModel.StudentDetail.StudentId > 0)
            _viewModel.Initialize(_viewModel.StudentDetail);
        else
            _viewModel.Initialize();
    }
}
