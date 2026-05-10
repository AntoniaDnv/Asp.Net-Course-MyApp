using Microsoft.EntityFrameworkCore;
using MyAppCourse.Data.Entities;

namespace MyAppCourse.Data
{
    public class MyAppContext:DbContext
    {
        public MyAppContext(DbContextOptions<MyAppContext> options): base(options)
        {
            
        }
        public DbSet<Item> Items { get; set; } 
    }
}
