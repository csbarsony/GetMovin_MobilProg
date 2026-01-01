using GetMovin.ViewModels;

namespace GetMovin.Views
{
    public partial class AddChallengePage : ContentPage
    {
        public AddChallengePage(AddChallengeViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}