using GetMovin.ViewModels;

namespace GetMovin.Views
{
    public partial class AddWorkoutPage : ContentPage
    {
        public AddWorkoutPage(AddWorkoutViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}