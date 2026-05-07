using Lab9MK.Services;
using Lab9MK.Services.Navigation;

using Lab9MK.ViewModels;
using Lab9MK.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Lab9MK
{
    public partial class App : Application
    {

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<INavigationService, NavigationService>();

            services.AddTransient<ContactsListViewModel>();
            services.AddTransient<AboutViewModel>();
            services.AddSingleton<ShellViewModel>();

            services.AddSingleton<ShellWindow>(sp =>
            {
                var window = new ShellWindow();
                window.DataContext = sp.GetRequiredService<ShellViewModel>();
                return window;
            });

            var provider = services.BuildServiceProvider();

            provider.GetRequiredService<ShellWindow>().Show();
        }
    }
}