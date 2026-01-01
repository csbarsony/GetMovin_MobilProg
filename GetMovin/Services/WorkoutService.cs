using GetMovin.Models;

namespace GetMovin.Services
{
    public class WorkoutService : IWorkoutService
    {
        private readonly IJsonStorageService _storageService;
        private const string WorkoutsFileName = "workouts.json";
        private List<Workout> _workouts;

        public WorkoutService(IJsonStorageService jsonStorageService)
        {
            _storageService = jsonStorageService;
            _workouts = new List<Workout>();
        }

        private async Task LoadWorkoutsAsync()
        {
            var data = await _storageService.LoadAsync<WorkoutData>(WorkoutsFileName);
            _workouts = data.Workouts ?? new List<Workout>();
        }

        private async Task SaveWorkoutsAsync()
        {
            var data = new WorkoutData { Workouts = _workouts };
            await _storageService.SaveAsync(WorkoutsFileName, data);
        }

        // CRUD műveletek
        public async Task<List<Workout>> GetAllWorkoutsAsync()
        {
            await LoadWorkoutsAsync();
            return _workouts.OrderByDescending(w => w.DateTime).ToList();
        }

        public async Task<Workout> GetWorkoutByIdAsync(int id)
        {
            await LoadWorkoutsAsync();
            return _workouts.FirstOrDefault(w => w.Id == id);
        }

        public async Task<int> AddWorkoutAsync(Workout workout)
        {
            await LoadWorkoutsAsync();

            workout.Id = _workouts.Any() ? _workouts.Max(w => w.Id) + 1 : 1;

            _workouts.Add(workout);
            await SaveWorkoutsAsync();

            return workout.Id;
        }

        public async Task UpdateWorkoutAsync(Workout workout)
        {
            await LoadWorkoutsAsync();

            var existingWorkout = _workouts.FirstOrDefault(w => w.Id == workout.Id);
            if (existingWorkout != null)
            {
                var index = _workouts.IndexOf(existingWorkout);
                _workouts[index] = workout;
                await SaveWorkoutsAsync();
            }
        }

        public async Task DeleteWorkoutAsync(int id)
        {
            await LoadWorkoutsAsync();

            var workout = _workouts.FirstOrDefault(w => w.Id == id);
            if (workout != null)
            {
                _workouts.Remove(workout);
                await SaveWorkoutsAsync();
            }
        }

        // Szűrés
        public async Task<List<Workout>> GetWorkoutsBySportTypeAsync(string sportType)
        {
            await LoadWorkoutsAsync();
            return _workouts
                .Where(w => w.SportType == sportType)
                .OrderByDescending(w => w.DateTime)
                .ToList();
        }

        public async Task<List<Workout>> GetWorkoutsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            await LoadWorkoutsAsync();
            return _workouts
                .Where(w => w.DateTime >= startDate && w.DateTime <= endDate)
                .OrderByDescending(w => w.DateTime)
                .ToList();
        }

        public async Task<List<Workout>> GetTodayWorkoutsAsync()
        {
            var today = DateTime.Today;
            return await GetWorkoutsByDateRangeAsync(today, today.AddDays(1));
        }

        public async Task<List<Workout>> GetWeekWorkoutsAsync()
        {
            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
            return await GetWorkoutsByDateRangeAsync(startOfWeek, DateTime.Now);
        }
    }


    public class WorkoutData
    {
        public List<Workout> Workouts { get; set; } = new();
    }
}