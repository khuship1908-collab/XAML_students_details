using MauiXAML.Services;
using MauiXAML.ViewModels;
using MauiXAML.Views;
using Microsoft.Extensions.Logging;

namespace MauiXAML
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            //services
            builder.Services.AddSingleton<IstudentServices,StudentService>();

            //views registration
            builder.Services.AddSingleton<StudentListPage>();
            builder.Services.AddTransient<AddUpdateStudentsListDetails>();

            //viewmodels
            builder.Services.AddSingleton<StudentListPageviewModel>();
            builder.Services.AddTransient<AddUpdateStudentDetailsViewModel>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
