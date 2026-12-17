using IT_services2;
using IT_services2.Reports;
using IT_services2.Repositories;
using IT_services2.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Unity;
using Unity.Injection;

namespace IT_services
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .Enrich.FromLogContext()
                .CreateLogger();

            try
            {
                Log.Information("=== Приложение IT_services2 запущено ===");

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                var container = CreateContainer(configuration);

                Application.Run(container.Resolve<Form1>());
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Приложение завершилось с критической ошибкой");
                MessageBox.Show(ex.Message, "Критическая ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static IUnityContainer CreateContainer(IConfiguration configuration)
        {
            var container = new UnityContainer();

            // --- DataContext ---
            container.RegisterType<DataContext>(
                new Unity.Lifetime.TransientLifetimeManager(),
                new InjectionFactory(c =>
                {
                    var optionsBuilder = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<DataContext>();
                    var connectionString = configuration.GetConnectionString("DefaultConnection");
                    optionsBuilder.UseNpgsql(connectionString);
                    return new DataContext(optionsBuilder.Options);
                }));

            // --- Логгеры ---
            ILoggerFactory loggerFactory;
            try
            {
                loggerFactory = LoggerFactory.Create(builder =>
                {
                    builder.AddSerilog(Log.Logger);
                });
            }
            catch (TypeInitializationException ex)
                when (ex.InnerException is MissingMethodException mme
                      && mme.Message.Contains("NameResolutionMetrics"))
            {
                // ⭐ Игнорируем именно эту ошибку совместимости в .NET 9
                // Приложение продолжит работать, логирование через Serilog остаётся
                loggerFactory = LoggerFactory.Create(builder =>
                {
                    builder.AddSerilog(Log.Logger);
                    builder.SetMinimumLevel(LogLevel.Information);
                });
            }
            catch (Exception ex)
            {
                // Все остальные ошибки — показываем как обычно
                Log.Error(ex, "Ошибка при создании LoggerFactory");
                throw;
            }

            container.RegisterInstance<ILoggerFactory>(loggerFactory);

            container.RegisterType(typeof(ILogger<>), typeof(Logger<>),
                new Unity.Lifetime.TransientLifetimeManager(),
                new InjectionConstructor(loggerFactory));

            // --- Репозитории ---
            container.RegisterType<IOrganizationRepository, OrganizationRepository>(
                new Unity.Lifetime.TransientLifetimeManager());

            container.RegisterType<IEmployeeRepository, EmployeeRepository>(
                new Unity.Lifetime.TransientLifetimeManager());

            container.RegisterType<ISystemRepository, SystemRepository>(
                new Unity.Lifetime.TransientLifetimeManager());

            container.RegisterType<IContractRepository, ContractRepository>(
                new Unity.Lifetime.TransientLifetimeManager());

            container.RegisterType<IContractSystemRepository, ContractSystemRepository>(
                new Unity.Lifetime.TransientLifetimeManager());

            container.RegisterType<Form1>(new Unity.Lifetime.TransientLifetimeManager());
            container.RegisterType<OrganizationsForm>(new Unity.Lifetime.TransientLifetimeManager());
            container.RegisterType<OrganizationForm>(new Unity.Lifetime.TransientLifetimeManager());
            container.RegisterType<EmployeesForm>(new Unity.Lifetime.TransientLifetimeManager());
            container.RegisterType<EmployeeForm>(new Unity.Lifetime.TransientLifetimeManager());
            container.RegisterType<SystemsForm>(new Unity.Lifetime.TransientLifetimeManager());
            container.RegisterType<SystemForm>(new Unity.Lifetime.TransientLifetimeManager());
            container.RegisterType<ContractsForm>(new Unity.Lifetime.TransientLifetimeManager());
            container.RegisterType<ContractForm>(new Unity.Lifetime.TransientLifetimeManager());

            // Регистрация отчетов
            container.RegisterType<DirectoryReport>();
            container.RegisterType<OperationsReport>();
            container.RegisterType<ChartReport>();

            // Регистрация форм отчетов
            container.RegisterType<DirectoryReportForm>();
            container.RegisterType<OperationsReportForm>();
            container.RegisterType<ChartReportForm>();

            return container;
        }
    }
}