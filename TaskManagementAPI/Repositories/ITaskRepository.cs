using TaskManagementAPI.DTOs;

namespace TaskManagementAPI.Repositories
{
    public interface ITaskRepository
    {
        Task<List<UserTaskResponseDto>> GetUserTasks(int userId);
        Task<UserTaskResponseDto?> GetTaskById(int id, int userId);
        Task<UserTaskResponseDto> AddTask(int userId, UserTaskDto dto);
        Task<bool> UpdataTask(int id, int userId, UserTaskDto dto);
        Task<bool> DeleteTask(int id, int userId); 
    }
}
