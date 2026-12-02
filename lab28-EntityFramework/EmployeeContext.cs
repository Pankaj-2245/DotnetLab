using Microsoft.EntityFrameworkCore;

namespace lab28_EntityFramework;

public class EmployeeContext : DbContext
{
    public DbSet<Employee> Employees { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString =
            "Server=localhost;Port=3306;Database=EmployeeDB;Uid=root;Pwd=Idon'tcare;";

        optionsBuilder.UseMySql(
            connectionString,
            ServerVersion.AutoDetect(connectionString)
        );
    }
}