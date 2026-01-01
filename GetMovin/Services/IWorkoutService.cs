using GetMovin.Models;

namespace GetMovin.Services
{
    public interface IWorkoutService
    {
        Task<int> AddWorkoutAsync(Workout workout);
        Task DeleteWorkoutAsync(int id);
        Task<List<Workout>> GetAllWorkoutsAsync();
        Task<List<Workout>> GetTodayWorkoutsAsync();
        Task<List<Workout>> GetWeekWorkoutsAsync();
        Task<Workout> GetWorkoutByIdAsync(int id);
        Task<List<Workout>> GetWorkoutsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<Workout>> GetWorkoutsBySportTypeAsync(string sportType);
        Task UpdateWorkoutAsync(Workout workout);
    }
}