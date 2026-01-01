namespace GetMovin
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Regisztráljuk a route-okat
            Routing.RegisterRoute("addworkout", typeof(Views.AddWorkoutPage));
            Routing.RegisterRoute("challenges", typeof(Views.ChallengePage));
            Routing.RegisterRoute("addchallenge", typeof(Views.AddChallengePage));
            Routing.RegisterRoute("timer", typeof(Views.TimerPage));
        }
    }
}
