using GetMovin.ViewModels;

namespace GetMovin.Views
{
    public partial class ChallengePage : ContentPage
    {
        public ChallengePage(ChallengeViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is ChallengeViewModel vm)
            {
                await vm.LoadChallengesCommand.ExecuteAsync(null);
            }
        }
    }
}