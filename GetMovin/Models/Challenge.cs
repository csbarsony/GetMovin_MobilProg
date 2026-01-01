using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GetMovin.Models
{
    public partial class Challenge : ObservableObject
    {
        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string sportType;

        [ObservableProperty]
        private int rounds;

        [ObservableProperty]
        private int workSeconds;

        [ObservableProperty]
        private int restSeconds;

        [ObservableProperty]
        private string exercises;

        [ObservableProperty]
        private bool isAccepted;

        [ObservableProperty]
        private bool isCompleted;

        [ObservableProperty]
        private DateTime? completedDate;

        public string DisplayText => $"{Name} - {Rounds} kör";
        public string StatusText => IsCompleted ? "✓ Teljesítve" : IsAccepted ? "Folyamatban" : "Új kihívás";
    }
}
