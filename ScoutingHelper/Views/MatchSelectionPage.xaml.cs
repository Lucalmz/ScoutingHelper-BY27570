using System.Windows.Controls;
using System.Windows;
using ScoutingHelper.Models;
using ScoutingHelper.Services;
using System.Linq;

namespace ScoutingHelper.Views
{
    public partial class MatchSelectionPage : Page
    {
        private readonly User _user;
        private readonly MatchService _matchService;

        public MatchSelectionPage(User user)
        {
            InitializeComponent();
            _user = user;
            _matchService = new MatchService();
            ReloadLists();
        }

        private void ReloadLists()
        {
            MyMatchesList.ItemsSource = _matchService.GetMatches().ToList();
            OwnedMatchesList.ItemsSource = _matchService.GetOwnedMatches(_user.Id).ToList();
        }

        private void CreateMatch_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewMatchName.Text) || !int.TryParse(NewMatchRounds.Text, out var rounds) || rounds <= 0)
            {
                MessageBox.Show("Please input a valid name and a positive number of rounds.");
                return;
            }
            _matchService.CreateMatch(NewMatchName.Text.Trim(), rounds, _user.Id);
            NewMatchName.Text = ""; NewMatchRounds.Text = "";
            ReloadLists();
            MessageBox.Show("Match created.");
        }

        private void JoinMatch_Click(object sender, RoutedEventArgs e)
        {
            var m = MyMatchesList.SelectedItem as Match;
            if (m == null) { MessageBox.Show("Select a match in 'My Matches' to request join."); return; }
            _matchService.RequestJoin(m.Id, _user.Id, "Please approve my request.");
            MessageBox.Show("Join request sent. Waiting for approval.");
        }

        private void OpenMatch_Click(object sender, RoutedEventArgs e)
        {
            var m = MyMatchesList.SelectedItem as Match;
            if (m == null) { MessageBox.Show("Select a match first."); return; }
            // Only allow open if member
            var my = _matchService.GetMatchesForUser(_user.Id).FirstOrDefault(x => x.Id == m.Id);
            if (my == null) { MessageBox.Show("Not approved yet."); return; }
            NavigationService?.Navigate(new MatchShellPage(m, _user));
        }

        private void OpenOwned_Click(object sender, RoutedEventArgs e)
        {
            var m = OwnedMatchesList.SelectedItem as Match;
            if (m == null) { MessageBox.Show("Select an owned match."); return; }
            NavigationService?.Navigate(new MatchShellPage(m, _user));
        }

        private void ManageOwned_Click(object sender, RoutedEventArgs e)
        {
            var m = OwnedMatchesList.SelectedItem as Match;
            if (m == null) { MessageBox.Show("Select an owned match."); return; }
            var w = new ManageMatchWindow(m, _user);
            w.Owner = Window.GetWindow(this);
            w.ShowDialog();
            ReloadLists();
        }
    }
}
