using Microsoft.EntityFrameworkCore;
using TodoServwerApp.Data.Interfaces;

namespace TodoServwerApp.Data.Services
{
    public class MSSQLDataServices(ApplicationDbContext context) : IDataService
    {
        public async Task<IEnumerable<TaskItem>> GetTaskItemsAsync()
        {
            return await context.TaskItems.ToArrayAsync();
        }
    }
}
