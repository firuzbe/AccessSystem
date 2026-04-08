using AccessSystem.Data;
using AccessSystem.Helpers;
using AccessSystem.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace AccessSystem
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            // Инициализация БД и миграции
            using (var scope = ServiceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                context.Database.EnsureCreated(); // Создаст БД, если её нет
                EnsureAdminUser(context);
            }

            Application.Run(new Forms.LoginForm());
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            var connectionString = "Data Source=accesscontrol.db";
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
            services.AddScoped<AuthService>();
            services.AddScoped<UserService>();
            services.AddScoped<LogService>();
        }

        private static void EnsureAdminUser(AppDbContext context)
        {
            if (!context.Users.Any(u => u.Role.Name == "Administrator" && !u.IsDeleted))
            {
                var adminRole = context.Roles.First(r => r.Name == "Administrator");
                var admin = new Models.User
                {
                    Username = "admin",
                    FullName = "Главный администратор",
                    PasswordHash = PasswordHelper.HashPassword("Admin123"),
                    RoleId = adminRole.Id,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                context.Users.Add(admin);
                context.SaveChanges();
            }
        }
    }
}