

// using System.Data.Common;
// using MasterNet.Domain;
// using MasterNet.Persistence;
// using MasterNet.Persistence.Models;
// using Microsoft.AspNetCore.Identity;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.DependencyInjection;
// using Microsoft.Extensions.Logging;

// var services = new ServiceCollection();

// services.AddLogging(l => 
// {
//     l.ClearProviders();
// });

// services.AddDbContext<MasteNetDbContext>();

// services.AddIdentityCore<AppUser>(options => 
// {
//     options.Password.RequiredLength = 6;
//     options.Password.RequireNonAlphanumeric = false;
//     options.Password.RequireDigit = true;
//     options.Password.RequireUppercase = true;
//     options.Password.RequireLowercase = true;
//     options.User.RequireUniqueEmail = true;
// }).AddRoles<IdentityRole>()
// .AddEntityFrameworkStores<MasteNetDbContext>();

// var provider = services.BuildServiceProvider();

// try
// {
//     using var scope = provider.CreateScope();
//     var context = scope.ServiceProvider.GetRequiredService<MasteNetDbContext>();
//     await context.Database.MigrateAsync();
//     Console.WriteLine("Database migrated successfully.");

// var userManager = scope.ServiceProvider
//                     .GetRequiredService<UserManager<AppUser>>();

// var roleManager = scope.ServiceProvider
//                             .GetRequiredService<RoleManager<IdentityRole>>();

// var logger = scope.ServiceProvider.
// GetRequiredService<ILoggerFactory>()
// .CreateLogger("SeedIdentity");

// await SeedDatabase.SeedRolesAndUsersAsync(
//     userManager, 
//     roleManager, 
//     logger,
//     CancellationToken.None
//     );
 

   

// }catch(Exception ex)
// {
//     Console.WriteLine($"Error during main execution: {ex.Message}");
// }
