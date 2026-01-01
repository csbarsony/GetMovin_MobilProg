using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetMovin.Models
{
    public partial class IntervalTimer : ObservableObject
    {
        [ObservableProperty]
        private int currentRound;

        [ObservableProperty]
        private int totalRounds;

        [ObservableProperty]
        private int secondsRemaining;

        [ObservableProperty]
        private bool isWorkPhase;

        [ObservableProperty]
        private bool isRunning;

        [ObservableProperty]
        private string currentExercise;

        public string PhaseText => IsWorkPhase ? "EDZÉS" : "PIHENŐ";
        public string TimeDisplay => $"{SecondsRemaining / 60:00}:{SecondsRemaining % 60:00}";
        public string RoundDisplay => $"Kör: {CurrentRound}/{TotalRounds}";
    }
}
