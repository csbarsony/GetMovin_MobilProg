using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GetMovin.Models;
using GetMovin.Services;
using System.Collections.ObjectModel;

namespace GetMovin.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IWorkoutService _workoutService;

        [ObservableProperty]
        private ObservableCollection<Workout> workouts;

        [ObservableProperty]
        private ObservableCollection<Workout> filteredWorkouts;

        [ObservableProperty]
        private string selectedSportFilter;

        [ObservableProperty]
        private string searchText;

        [ObservableProperty]
        private bool isRefreshing;

        public MainViewModel(IWorkoutService workoutService)
        {
            _workoutService = workoutService;
            Workouts = new ObservableCollection<Workout>();
            FilteredWorkouts = new ObservableCollection<Workout>();
        }

        [RelayCommand]
        public async Task LoadWorkoutsAsync()
        {
            try
            {
                IsRefreshing = true;
                var workouts = await _workoutService.GetAllWorkoutsAsync();
                Workouts.Clear();
                foreach (var workout in workouts)
                {
                    Workouts.Add(workout);
                }
                ApplyFilters();
            }
            finally
            {
                IsRefreshing = false;
            }
        }

        [RelayCommand]
        public async Task AddWorkoutAsync()
        {
            await Shell.Current.GoToAsync("addworkout");
        }

        [RelayCommand]
        public async Task EditWorkoutAsync(Workout workout)
        {
            await Shell.Current.GoToAsync($"addworkout?id={workout.Id}");
        }

        [RelayCommand]
        public async Task DeleteWorkoutAsync(Workout workout)
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Törlés megerősítése",
                $"Biztosan törölni szeretnéd ezt az edzést: {workout.Name}?",
                "Igen",
                "Nem");

            if (confirm)
            {
                await _workoutService.DeleteWorkoutAsync(workout.Id);
                await LoadWorkoutsAsync();
            }
        }

        [RelayCommand]
        public async Task NavigateToChallengesAsync()
        {
            await Shell.Current.GoToAsync("challenges");
        }

        [RelayCommand]
        public void FilterBySportType(string sportType)
        {
            SelectedSportFilter = sportType;
            ApplyFilters();
        }

        [RelayCommand]
        public async Task ShowTodayWorkoutsAsync()
        {
            var todayWorkouts = await _workoutService.GetTodayWorkoutsAsync();
            FilteredWorkouts.Clear();
            foreach (var workout in todayWorkouts)
            {
                FilteredWorkouts.Add(workout);
            }
        }

        [RelayCommand]
        public async Task ShowWeekWorkoutsAsync()
        {
            var weekWorkouts = await _workoutService.GetWeekWorkoutsAsync();
            FilteredWorkouts.Clear();
            foreach (var workout in weekWorkouts)
            {
                FilteredWorkouts.Add(workout);
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = Workouts.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SelectedSportFilter))
            {
                filtered = filtered.Where(w => string.Equals(w.SportType, SelectedSportFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(w =>
                    w.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    w.Notes.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            FilteredWorkouts.Clear();
            foreach (var workout in filtered)
            {
                FilteredWorkouts.Add(workout);
            }
        }
    }
}