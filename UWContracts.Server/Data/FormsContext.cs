using Microsoft.EntityFrameworkCore;
using UWContracts.Server.Models;

namespace UWContracts.Server.Data;

public class FormsContext : DbContext
{
    public FormsContext(DbContextOptions<FormsContext> options) : base(options) { }

    public DbSet<UWContractRecord> UWContractRecord { get; set; }
}