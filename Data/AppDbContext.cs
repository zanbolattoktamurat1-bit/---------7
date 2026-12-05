using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CampusCapstone.Models;
namespace CampusCapstone.Data;
public class AppDbContext(DbContextOptions<AppDbContext> o) : IdentityDbContext<AppUser>(o) { public DbSet<Student> Students=>Set<Student>(); public DbSet<TestRun> TestRuns=>Set<TestRun>(); public DbSet<Activity> Activities=>Set<Activity>(); }
