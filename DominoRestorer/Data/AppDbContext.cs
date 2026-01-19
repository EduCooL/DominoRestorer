using DominoRestorer.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DominoRestorer.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<TestTask> TestTasks { get; set; }
        public DbSet<TestHistory> TestHistories { get; set; }
        public DbSet<TestCase> TestCases { get; set; }
    }
}
