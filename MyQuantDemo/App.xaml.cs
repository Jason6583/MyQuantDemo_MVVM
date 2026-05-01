using Autofac;
using System.Windows;
using MyQuantDemo.Views;
using MyQuantDemo.Services;
using MyQuantDemo.Interfaces;
using MyQuantDemo.ViewModels;

namespace MyQuantDemo
{
    public partial class App : Application
    {
        public static IContainer Container { get; private set; }
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ConfigureContainer();
            var mainWindow = Container.Resolve<MainWindow>();
            mainWindow.Show();
        }
        private void ConfigureContainer()
        {
            var builder = new ContainerBuilder();
            // 注册ViewModels
            builder.RegisterType<MainWindowViewModel>().AsSelf().SingleInstance();
            builder.RegisterType<DbQueryDialogViewModel>().AsSelf();
            // 注册Services
            builder.RegisterType<GMSDKService>().As<IGMSDKService>().SingleInstance();
            builder.RegisterType<DatabaseService>().As<IDatabaseService>().SingleInstance();
            builder.RegisterType<ExportService>().As<IExportService>().SingleInstance();
            // 注册Views
            builder.RegisterType<MainWindow>().AsSelf();
            builder.RegisterType<DbQueryDialog>().AsSelf();
            Container = builder.Build();
        }
        private void OnExit(object sender, ExitEventArgs e)
        {
            Container?.Dispose();
        }
    }
}