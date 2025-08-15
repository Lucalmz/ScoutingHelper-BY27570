using System.Windows.Controls;
using ScoutingHelper.Services;
using ScoutingHelper.Models;
using System.Linq;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Controls.Primitives;

namespace ScoutingHelper.Views
{
    public partial class RecordsPage : Page
    {
        private readonly Match _match;
        private readonly User _currentUser;
        private readonly RecordService _recordService;
        private readonly MatchService _matchService;

        public RecordsPage(Match match, User currentUser)
        {
            InitializeComponent();
            _match = match;
            _currentUser = currentUser;
            _recordService = new RecordService();
            _matchService = new MatchService();

            for (int i = 1; i <= match.TotalRounds; i++) RoundFilter.Items.Add(i);
            RoundFilter.SelectedIndex = -1;

            LoadAll();
        }

        private void LoadAll()
        {
            var views = _recordService.GetRecordViews(_match.Id, _currentUser.Id);
            RecordsGrid.ItemsSource = views;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAll();
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            int? round = null;
            if (RoundFilter.SelectedItem is int r) round = r;
            else if (int.TryParse(RoundFilter.Text, out var rv)) round = rv;

            int? team = null;
            if (int.TryParse(TeamFilter.Text, out var t)) team = t;

            var q = _recordService.QueryViews(_match.Id, round, team, _currentUser.Id);
            RecordsGrid.ItemsSource = q;
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is int id)
            {
                var rec = _recordService.GetRecordById(id);
                if (rec == null)
                {
                    MessageBox.Show("Record not found.");
                    return;
                }

                bool allowed = (rec.RecorderUserId == _currentUser.Id) || _matchService.IsOwner(rec.MatchId, _currentUser.Id);
                if (!allowed)
                {
                    MessageBox.Show("You are not allowed to edit this record. Only the recorder or a match owner may edit.");
                    return;
                }

                var dlg = new EditRecordWindow(id, _currentUser.Id) { Owner = Window.GetWindow(this) };
                var res = dlg.ShowDialog();
                if (res == true)
                {
                    LoadAll();
                }
            }
            else
            {
                MessageBox.Show("Cannot determine selected record.");
            }
        }
    }
}
