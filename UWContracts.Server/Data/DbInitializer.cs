using System;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UWContracts.Server.Models;

namespace UWContracts.Server.Data;

public class DbInitializer : IDbInitializer
{
    private readonly FormsContext _db;
    private readonly RoleManager<IdentityRole> _roleManager;

    private readonly UserManager<ApplicationUser> _userManager;

    public DbInitializer(UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        FormsContext db)
    {
        _db = db;
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public void Initialize()
    {
        try
        {
            if (_db.Database.GetPendingMigrations().Any()) _db.Database.Migrate();

            if (!_roleManager.RoleExistsAsync(SD.Role_Admin).GetAwaiter().GetResult())
            {
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Admin)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Customer)).GetAwaiter().GetResult();
            }
            else
            {
                return;
            }

            ApplicationUser user = new()
            {
                Name = "Katy Kat",
                Email = "katykat@mamasita.com",
                EmailConfirmed = true
            };

            _userManager.CreateAsync(user, "Lcm5cc17").GetAwaiter().GetResult();

            _userManager.AddToRoleAsync(user, SD.Role_Admin).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
        }
    }
}