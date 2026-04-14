using Microsoft.EntityFrameworkCore;
using Task_13_ToDoListApp_.Models;

namespace Task_13_ToDoListApp_.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Todoitem> ToDoItems { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog =TaskApp13;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }


    }
}
