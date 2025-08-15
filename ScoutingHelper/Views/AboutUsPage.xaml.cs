using System.Windows;
using System.Windows.Controls;
using ScoutingHelper.Models;
using ScoutingHelper.Services;

namespace ScoutingHelper.Views
{
    public partial class AboutUsPage : Page
    {
        private readonly Match _match;
        private readonly User _user;
        private readonly MatchService _matchService;

        public AboutUsPage(Match match, User user)
        {
            InitializeComponent();
            _match = match;
            _user = user;
            _matchService = new MatchService();
            Load();
        }

        private void Load()
        {
            // show existing about text (from _match.About)
            AboutBox.Text = _match.About ?? "";
            // set Save button enabled only if current user is owner
            var isOwner = _matchService.IsOwner(_match.Id, _user.Id);
            SaveBtn.IsEnabled = isOwner;
            if (!isOwner)
            {
                SaveBtn.ToolTip = "Only match owners may edit About info.";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // permission check (server-side change requires DB update)
            if (!_matchService.IsOwner(_match.Id, _user.Id))
            {
                MessageBox.Show("Only match owners can save About info.");
                return;
            }

            // update Match.About in DB
            using var db = new ScoutingHelper.Data.ScoutingContext();
            var m = db.Matches.FirstOrDefault(x => x.Id == _match.Id);
            if (m == null)
            {
                MessageBox.Show("Match not found.");
                return;
            }
            m.About = AboutBox.Text;
            db.SaveChanges();

            // also update local _match object so other pages show new About immediately
            _match.About = AboutBox.Text;
            MessageBox.Show("About info saved.");
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            // simply navigate back to Record page (or leave frame as-is)
            var nav = NavigationService;
            if (nav.CanGoBack) nav.GoBack();
        }
    }
}
