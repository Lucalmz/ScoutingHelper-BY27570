using System.Windows.Controls;
using ScoutingHelper.Models;

namespace ScoutingHelper.Views
{
    public partial class MatchShellPage : Page
    {
        private readonly Match _match;
        private readonly User _user;
        public MatchShellPage(Match match, User user)
        {
            InitializeComponent();
            _match = match;
            _user = user;
            InnerFrame.Navigate(new RecordMatchPage(_match, _user));
        }

        private void Nav_Record(object sender, System.Windows.RoutedEventArgs e)
            => InnerFrame.Navigate(new RecordMatchPage(_match, _user));

        private void Nav_Leaderboard(object sender, System.Windows.RoutedEventArgs e)
            => InnerFrame.Navigate(new LeaderboardPage(_match));

        private void Nav_Records(object sender, System.Windows.RoutedEventArgs e)
            => InnerFrame.Navigate(new RecordsPage(_match, _user)); // pass current user

        private void Nav_About(object sender, System.Windows.RoutedEventArgs e)
            => InnerFrame.Navigate(new AboutUsPage(_match, _user)); 
    }
}