using BusinessLogicLayer.Models;
using System.Collections.Generic;

namespace BusinessLogicLayer.Repositories
{
    public interface ITaskRepository
    {
        IEnumerable<Tasks> GetAllTasks();
        Tasks GetTaskById(int id);
        void AddTask(Tasks task);
        void UpdateTask(Tasks task);
        void DeleteTask(int id);
    }
}
