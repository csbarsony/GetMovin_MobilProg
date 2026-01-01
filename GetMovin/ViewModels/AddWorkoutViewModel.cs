using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GetMovin.Models;
using GetMovin.Services;

namespace GetMovin.ViewModels
{
    [QueryProperty(nameof(WorkoutId), "id")]
    public partial class AddWorkoutViewModel : ObservableObject
    {
        private readonly IWorkoutService _workoutService;

        [ObservableProperty]
        private int workoutId;

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string selectedSportType;

        [ObservableProperty]
        private DateTime selectedDate = DateTime.Now;

        [ObservableProperty]
        private TimeSpan selectedTime = DateTime.Now.TimeOfDay;

        [ObservableProperty]
        private int durationMinutes = 30;

        [ObservableProperty]
        private string notes;

        [ObservableProperty]
        private string imagePath;

        [ObservableProperty]
        private double? latitude;

        [ObservableProperty]
        private double? longitude;

        [ObservableProperty]
        private bool hasLocation;

        [ObservableProperty]
        private string pageTitle = "Új edzés";

        public AddWorkoutViewModel(IWorkoutService workoutService)
        {
            _workoutService = workoutService;
        }

        partial void OnWorkoutIdChanged(int value)
        {
            if (value > 0)
            {
                LoadWorkout(value);
            }
        }

        public List<string> SportTypes { get; set; }

        private async void LoadWorkout(int id)
        {
            var workout = await _workoutService.GetWorkoutByIdAsync(id);
            if (workout != null)
            {
                PageTitle = "Edzés szerkesztése";
                Name = workout.Name;
                SelectedSportType = workout.SportType;
                SelectedDate = workout.DateTime.Date;
                SelectedTime = workout.DateTime.TimeOfDay;
                DurationMinutes = workout.DurationMinutes;
                Notes = workout.Notes;
                ImagePath = workout.ImagePath;
                Latitude = workout.Latitude;
                Longitude = workout.Longitude;
                HasLocation = Latitude.HasValue && Longitude.HasValue;
            }
        }

        [RelayCommand]
        public async Task TakePhotoAsync()
        {
            try
            {
                if (MediaPicker.Default.IsCaptureSupported)
                {
                    var photo = await MediaPicker.Default.CapturePhotoAsync();
                    if (photo != null)
                    {
                        var newFile = Path.Combine(FileSystem.AppDataDirectory, photo.FileName);
                        using (var stream = await photo.OpenReadAsync())
                        using (var newStream = File.OpenWrite(newFile))
                        {
                            await stream.CopyToAsync(newStream);
                        }
                        ImagePath = newFile;
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Hiba", $"Nem sikerült fotót készíteni: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        public async Task GetLocationAsync()
        {
            try
            {
                var location = await Geolocation.Default.GetLastKnownLocationAsync();

                if (location == null)
                {
                    location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest
                    {
                        DesiredAccuracy = GeolocationAccuracy.Medium,
                        Timeout = TimeSpan.FromSeconds(30)
                    });
                }

                if (location != null)
                {
                    Latitude = location.Latitude;
                    Longitude = location.Longitude;
                    HasLocation = true;
                    await Application.Current.MainPage.DisplayAlert("Siker", "Helyzet mentve!", "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Hiba", $"Nem sikerült lekérni a helyzetet: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        public async Task SaveWorkoutAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Application.Current.MainPage.DisplayAlert("Hiba", "Az edzés neve kötelező!", "OK");
                return;
            }

            var workout = new Workout
            {
                Id = WorkoutId,
                Name = Name,
                SportType = SelectedSportType,
                DateTime = SelectedDate.Date + SelectedTime,
                DurationMinutes = DurationMinutes,
                Notes = Notes ?? string.Empty,
                ImagePath = ImagePath,
                Latitude = Latitude,
                Longitude = Longitude
            };

            if (WorkoutId > 0)
            {
                await _workoutService.UpdateWorkoutAsync(workout);
            }
            else
            {
                await _workoutService.AddWorkoutAsync(workout);
            }

            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        public async Task CancelAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}