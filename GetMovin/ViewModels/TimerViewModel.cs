using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GetMovin.Models;
using GetMovin.Services;
using System.Timers;

namespace GetMovin.ViewModels
{
    [QueryProperty(nameof(ChallengeId), "challengeId")]
    public partial class TimerViewModel : ObservableObject
    {
        private readonly IChallengeService _challengeService;
        private readonly IWorkoutService _workoutService;
        private System.Timers.Timer _timer;
        private Challenge _currentChallenge;
        private string[] _exerciseList;
        private int _exerciseIndex;

        [ObservableProperty]
        private int challengeId;

        [ObservableProperty]
        private IntervalTimer intervalTimer;

        [ObservableProperty]
        private string challengeName;

        [ObservableProperty]
        private bool canStart = true;

        [ObservableProperty]
        private bool canPause;

        [ObservableProperty]
        private bool canReset;

        public TimerViewModel(IChallengeService challengeService, IWorkoutService workoutService)
        {
            _challengeService = challengeService;
            _workoutService = workoutService;
            IntervalTimer = new IntervalTimer();
        }

        partial void OnChallengeIdChanged(int value)
        {
            if (value > 0)
            {
                LoadChallenge(value);
            }
        }

        private async void LoadChallenge(int id)
        {
            _currentChallenge = await _challengeService.GetChallengeByIdAsync(id);
            if (_currentChallenge != null)
            {
                ChallengeName = _currentChallenge.Name;
                IntervalTimer.TotalRounds = _currentChallenge.Rounds;
                IntervalTimer.CurrentRound = 1;
                IntervalTimer.SecondsRemaining = _currentChallenge.WorkSeconds;
                IntervalTimer.IsWorkPhase = true;

                _exerciseList = _currentChallenge.Exercises.Split(',').Select(e => e.Trim()).ToArray();
                _exerciseIndex = 0;
                IntervalTimer.CurrentExercise = _exerciseList.Length > 0 ? _exerciseList[0] : "Edzés";
            }
        }

        [RelayCommand]
        public void StartTimer()
        {
            if (_timer == null)
            {
                _timer = new System.Timers.Timer(1000);
                _timer.Elapsed += OnTimerTick;
            }

            _timer.Start();
            IntervalTimer.IsRunning = true;
            CanStart = false;
            CanPause = true;
            CanReset = true;
        }

        [RelayCommand]
        public void PauseTimer()
        {
            _timer?.Stop();
            IntervalTimer.IsRunning = false;
            CanStart = true;
            CanPause = false;
        }

        [RelayCommand]
        public void ResetTimer()
        {
            _timer?.Stop();
            IntervalTimer.IsRunning = false;
            IntervalTimer.CurrentRound = 1;
            IntervalTimer.SecondsRemaining = _currentChallenge?.WorkSeconds ?? 45;
            IntervalTimer.IsWorkPhase = true;
            _exerciseIndex = 0;
            IntervalTimer.CurrentExercise = _exerciseList?.Length > 0 ? _exerciseList[0] : "Edzés";
            CanStart = true;
            CanPause = false;
            CanReset = false;
        }

        private void OnTimerTick(object sender, ElapsedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (IntervalTimer == null || _currentChallenge == null)
                    return;

                IntervalTimer.SecondsRemaining--;

                OnPropertyChanged(nameof(IntervalTimer));

                if (IntervalTimer.SecondsRemaining <= 0)
                {
                    if (IntervalTimer.IsWorkPhase)
                    {
                        IntervalTimer.IsWorkPhase = false;
                        IntervalTimer.SecondsRemaining = _currentChallenge.RestSeconds;
                    }
                    else
                    {
                        IntervalTimer.CurrentRound++;

                        if (IntervalTimer.CurrentRound > IntervalTimer.TotalRounds)
                        {
                            CompleteWorkout();
                            return;
                        }

                        _exerciseIndex = (IntervalTimer.CurrentRound - 1) % _exerciseList.Length;
                        IntervalTimer.CurrentExercise = _exerciseList[_exerciseIndex];
                        IntervalTimer.IsWorkPhase = true;
                        IntervalTimer.SecondsRemaining = _currentChallenge.WorkSeconds;
                    }
                }
            });
        }

        private async void CompleteWorkout()
        {
            _timer?.Stop();
            IntervalTimer.IsRunning = false;

            bool saveAsWorkout = await Application.Current.MainPage.DisplayAlert(
                "Gratulálunk!",
                "Befejezted az edzést! Szeretnéd elmenteni edzésként?",
                "Igen",
                "Nem");

            if (saveAsWorkout)
            {
                var workout = new Workout
                {
                    Name = _currentChallenge.Name,
                    SportType = _currentChallenge.SportType,
                    DateTime = DateTime.Now,
                    DurationMinutes = (_currentChallenge.Rounds * (_currentChallenge.WorkSeconds + _currentChallenge.RestSeconds)) / 60,
                    Notes = $"Kihívás teljesítve: {_currentChallenge.Name}",
                    IsChallenge = true
                };

                await _workoutService.AddWorkoutAsync(workout);
                await _challengeService.CompleteChallengeAsync(_currentChallenge.Id);
            }

            await Shell.Current.GoToAsync("..");
        }
    }
}
