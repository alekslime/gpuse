using Microsoft.EntityFrameworkCore; 

public class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> options) : base(options)
    {   
    } 

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // dy perdorues nuk mund te ken te njejtin handle ose email

        modelBuilder.Entity<User>().HasIndex(u=> u.Email).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u=> u.Handle).IsUnique();

    }
 
}