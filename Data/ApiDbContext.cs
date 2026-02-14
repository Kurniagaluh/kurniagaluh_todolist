using Microsoft.EntityFrameworkCore;
using kurniagaluh_todolist.Models;

namespace kurniagaluh_todolist.Data
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) { }
        public DbSet<Todo> Todos { get; set; }
    }
}