using MauiXAML.Views;

namespace MauiXAML
{
   public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(AddUpdateStudentsListDetails), typeof(AddUpdateStudentsListDetails));
    }
}

}
