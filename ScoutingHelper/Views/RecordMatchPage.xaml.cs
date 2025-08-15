using System.Windows.Controls;
using System.Windows;
using ScoutingHelper.Models;
using ScoutingHelper.Services;

namespace ScoutingHelper.Views
{
    public partial class RecordMatchPage : Page
    {
        private readonly Match _match;
        private readonly User _user;
        private readonly RecordService _recordService;

        public RecordMatchPage(Match match, User user)
        {
            InitializeComponent();
            _match = match;
            _user = user;
            _recordService = new RecordService();
            // Fill round numbers
            for (int i = 1; i <= _match.TotalRounds; i++) RoundBox.Items.Add(i);
            RoundBox.SelectedIndex = 0;
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            // Read fields for both teams
            var round = (int)RoundBox.SelectedItem;
            String alliance;
            try
            {
                alliance = ((ComboBoxItem)AllianceBox.SelectedItem).Content.ToString();
            }
            catch (NullReferenceException)
            {
                MessageBox.Show("Please select a valid alliance");
                return;
            }

            try
            {
                var recordA = new MatchRecord
                {
                    MatchId = _match.Id,
                    Round = round,
                    Alliance = alliance,
                    TeamNumber = int.TryParse(TeamABox.Text, out var tA) ? tA : 0,
                    MainAutoTask = (TeamAMainAuto.SelectedIndex == 0 ? 1 : 2),
                    MainTeleOpTask = (TeamAMainTele.SelectedIndex == 0 ? 1 : 2),
                    AutoTask1 = A_Auto1.Value ?? 0,
                    AutoTask2 = A_Auto2.Value ?? 0,
                    TeleOpTask1 = A_Tele1.Value ?? 0,
                    TeleOpTask2 = A_Tele2.Value ?? 0,
                    ClimbLevel = A_Climb.Value ?? 0,
                    Notes = NotesBox.Text,
                    RecorderUserId = _user.Id
                };

                var recordB = new MatchRecord
                {
                    MatchId = _match.Id,
                    Round = round,
                    Alliance = alliance,
                    TeamNumber = int.TryParse(TeamBBox.Text, out var tB) ? tB : 0,
                    MainAutoTask = (TeamBMainAuto.SelectedIndex == 0 ? 1 : 2),
                    MainTeleOpTask = (TeamBMainTele.SelectedIndex == 0 ? 1 : 2),
                    AutoTask1 = B_Auto1.Value ?? 0,
                    AutoTask2 = B_Auto2.Value ?? 0,
                    TeleOpTask1 = B_Tele1.Value ?? 0,
                    TeleOpTask2 = B_Tele2.Value ?? 0,
                    ClimbLevel = B_Climb.Value ?? 0,
                    Notes = NotesBox.Text,
                    RecorderUserId = _user.Id
                };
                _recordService.SaveRecord(recordA);
                _recordService.SaveRecord(recordB);
                MessageBox.Show("Records saved.");
            }
            catch (NullReferenceException)
            {
                MessageBox.Show("Please submit a valid record");
            }
        }
    }
}