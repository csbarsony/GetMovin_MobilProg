using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GetMovin.Models;
using GetMovin.Services;
using System.Collections.ObjectModel;

namespace GetMovin.ViewModels
{
    public partial class ChallengeViewModel : ObservableObject
    {
        private readonly IChallengeService _challengeService;

        [ObservableProperty]
        private ObservableCollection<Challenge> challenges;

        [ObservableProperty]
        private bool isRefreshing;

        public ChallengeViewModel(IChallengeService challengeService)
        {
            _challengeService = challengeService;
            Challenges = new ObservableCollection<Challenge>();
        }

        [RelayCommand]
        public async Task LoadChallengesAsync()
        {
            try
            {
                IsRefreshing = true;
                var challenges = await _challengeService.GetAllChallengesAsync();
                Challenges.Clear();
                foreach (var challenge in challenges)
                {
                    Challenges.Add(challenge);
                }
            }
            finally
            {
                IsRefreshing = false;
            }
        }

        [RelayCommand]
        public async Task AddChallengeAsync()
        {
            await Shell.Current.GoToAsync("addchallenge");
        }

        [RelayCommand]
        public async Task EditChallengeAsync(Challenge challenge)
        {
            await Shell.Current.GoToAsync($"addchallenge?id={challenge.Id}");
        }

        [RelayCommand]
        public async Task StartChallengeAsync(Challenge challenge)
        {
            await Shell.Current.GoToAsync($"timer?challengeId={challenge.Id}");
        }

        [RelayCommand]
        public async Task AcceptChallengeAsync(Challenge challenge)
        {
            await _challengeService.AcceptChallengeAsync(challenge.Id);
            await LoadChallengesAsync();
        }

        [RelayCommand]
        public async Task CompleteChallengeAsync(Challenge challenge)
        {
            await _challengeService.CompleteChallengeAsync(challenge.Id);
            await LoadChallengesAsync();
        }

        [RelayCommand]
        public async Task DeleteChallengeAsync(Challenge challenge)
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Törlés megerősítése",
                $"Biztosan törölni szeretnéd ezt a kihívást: {challenge.Name}?",
                "Igen",
                "Nem");

            if (confirm)
            {
                await _challengeService.DeleteChallengeAsync(challenge.Id);
                await LoadChallengesAsync();
            }
        }
    }
}
