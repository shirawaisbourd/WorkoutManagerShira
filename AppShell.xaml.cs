using WorkoutManagerShira.ViewModels;
using WorkoutManagerShira.Views;

namespace WorkoutManagerShira
{
    public partial class AppShell : Shell
    {
        public AppShell(AppShellViewModel vm)
        {
            InitializeComponent();

            BindingContext = vm;

            Routing.RegisterRoute(nameof(UserDetailsPage), typeof(UserDetailsPage));
            Routing.RegisterRoute(nameof(UsersListPage), typeof(UsersListPage));
        }
    }
}
