using Microsoft.EntityFrameworkCore;
using ToDoListApi.Models;

namespace ToDoListApi.DataAccessLayer
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) 
        { 
        }
     
        public DbSet<TaskItem> TaskItems { get; set; }


    }
}
