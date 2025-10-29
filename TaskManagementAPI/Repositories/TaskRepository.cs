using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbcontext _context;
        private readonly IMapper _mapper;

        public TaskRepository(AppDbcontext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<UserTaskResponseDto>> GetUserTasks(int userId)
        {
            var Tasks = await _context.Tasks.Where(t => t.UserId == userId).ToListAsync();
            return _mapper.Map<List<UserTaskResponseDto>>(Tasks);

        }

        public async Task<UserTaskResponseDto?> GetTaskById(int id,int userId)
        {
            var Task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            return Task == null ? null : _mapper.Map<UserTaskResponseDto>(Task);
        }
        public async Task<UserTaskResponseDto> AddTask(int userId, UserTaskDto dto)
        {
            var Task = _mapper.Map<UserTask>(dto);
            Task.UserId = userId;

            _context.Tasks.Add(Task);
            await _context.SaveChangesAsync();
            return _mapper.Map<UserTaskResponseDto>(Task);
        }

        public async Task<bool> UpdataTask(int id, int userId,UserTaskDto dto)
        {
            var Task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id ==id && t.UserId == userId);
            if (Task == null) 
                return false;

            Task.Title = dto.Title;
            Task.Description = dto.Description;
            Task.IsCompleted = dto.IsCompleted;

            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<bool> DeleteTask(int id,int userId)
        {
            var Task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id ==id && t.UserId == userId);
          if (Task == null)  
                return false;
          _context.Tasks.Remove(Task);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
