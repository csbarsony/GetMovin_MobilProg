using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GetMovin.Models;
using GetMovin.Services;

namespace GetMovin.ViewModels
{
    [QueryProperty(nameof(ChallengeId), "id")]
    public partial class AddChallengeViewModel : ObservableObject
    {
        private readonly IChallengeService _challengeService;

        [ObservableProperty]
        private int challengeId;

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string selectedSportType;

        [ObservableProperty]
        private int rounds = 5;

        [ObservableProperty]
        private int workSeconds = 45;

        [ObservableProperty]
        private int restSeconds = 15;

        [ObservableProperty]
        private string exercises;

        [ObservableProperty]
        private string pageTitle = "Új kihívás";

        public AddChallengeViewModel(IChallengeService challengeService)
        {
            _challengeService = challengeService;
        }

        partial void OnChallengeIdChanged(int value)
        {
            if (value > 0)
            {
                LoadChallenge(value);
            }
        }

        public List<string> SportTypes { get; set; }

        private async void LoadChallenge(int id)
        {
            var challenge = await _challengeService.GetChallengeByIdAsync(id);
            if (challenge != null)
            {
                PageTitle = "Kihívás szerkesztése";
                Name = challenge.Name;
                SelectedSportType = challenge.SportType;
                Rounds = challenge.Rounds;
                WorkSeconds = challenge.WorkSeconds;
                RestSeconds = challenge.RestSeconds;
                Exercises = challenge.Exercises;
            }
        }

        [RelayCommand]
        public async Task SaveChallengeAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Application.Current.MainPage.DisplayAlert("Hiba", "A kihívás neve kötelező!", "OK");
                return;
            }

            if (Rounds <= 0 || WorkSeconds <= 0 || RestSeconds < 0)
            {
                await Application.Current.MainPage.DisplayAlert("Hiba", "Érvénytelen értékek!", "OK");
                return;
            }

            var challenge = new Challenge
            {
                Id = ChallengeId,
                Name = Name,
                SportType = SelectedSportType,
                Rounds = Rounds,
                WorkSeconds = WorkSeconds,
                RestSeconds = RestSeconds,
                Exercises = Exercises ?? string.Empty,
                IsAccepted = false,
                IsCompleted = false
            };

            if (ChallengeId > 0)
            {
                await _challengeService.UpdateChallengeAsync(challenge);
            }
            else
            {
                await _challengeService.AddChallengeAsync(challenge);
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
