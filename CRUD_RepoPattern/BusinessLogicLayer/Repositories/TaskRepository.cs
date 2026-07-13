using BusinessLogicLayer.Models;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDb _context;

        public TaskRepository(AppDb context)
        {
            _context = context;
        }

        public IEnumerable<Tasks> GetAllTasks() => _context.Tasks.ToList();

        public Tasks GetTaskById(int id) => _context.Tasks.Find(id);

        public void AddTask(Tasks task)
        {
            _context.Tasks.Add(task);
            _context.SaveChanges();
        }

        public void UpdateTask(Tasks task)
        {
            _context.Tasks.Update(task);
            _context.SaveChanges();
        }

        public void DeleteTask(int id)
        {
            var task = _context.Tasks.Find(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                _context.SaveChanges();
            }
        }
    }
}
