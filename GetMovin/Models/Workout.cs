using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetMovin.Models
{

    public partial class Workout : ObservableObject
    {
        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string sportType;

        [ObservableProperty]
        private DateTime dateTime;

        [ObservableProperty]
        private double? latitude;

        [ObservableProperty]
        private double? longitude;

        [ObservableProperty]
        private string imagePath;

        [ObservableProperty]
        private int durationMinutes;

        [ObservableProperty]
        private string notes;

        [ObservableProperty]
        private bool isChallenge;

        public string DisplayText => $"{Name} - {SportType} ({DurationMinutes} perc)";
        public string DateDisplay => DateTime.ToString("yyyy.MM.dd HH:mm");
    }
}
