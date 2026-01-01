using GetMovin.ViewModels;

namespace GetMovin.Views
{
    public partial class TimerPage : ContentPage
    {
        public TimerPage(TimerViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}