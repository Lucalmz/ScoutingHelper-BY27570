using System.Windows;
using ScoutingHelper.Services;
using ScoutingHelper.Models;

namespace ScoutingHelper.Views
{
    public partial class EditRecordWindow : Window
    {
        private readonly RecordService _recordService;
        private MatchRecord? _record;
        private readonly int _currentUserId;

        public int RecordId { get; }

        public EditRecordWindow(int recordId, int currentUserId)
        {
            InitializeComponent();
            RecordId = recordId;
            _recordService = new RecordService();
            _currentUserId = currentUserId;
            LoadRecord();
        }

        private void LoadRecord()
        {
            _record = _recordService.GetRecordById(RecordId);
            if (_record == null)
            {
                MessageBox.Show("Record not found.");
                DialogResult = false;
                Close();
                return;
            }

            RoundBox.Text = _record.Round.ToString();
            AllianceBox.SelectedIndex = _record.Alliance == "Blue" ? 1 : 0;
            TeamBox.Text = _record.TeamNumber.ToString();
            MainAutoBox.SelectedIndex = (_record.MainAutoTask == 2) ? 1 : 0;
            MainTeleBox.SelectedIndex = (_record.MainTeleOpTask == 2) ? 1 : 0;
            Auto1Box.Value = _record.AutoTask1;
            Auto2Box.Value = _record.AutoTask2;
            Tele1Box.Value = _record.TeleOpTask1;
            Tele2Box.Value = _record.TeleOpTask2;
            ClimbBox.Value = _record.ClimbLevel;
            NotesBox.Text = _record.Notes ?? "";

            // display recorder username
            var recorder = _recordService.GetUserById(_record.RecorderUserId);
            RecorderLabel.Text = recorder?.Username ?? $"ID:{_record.RecorderUserId}";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_record == null) return;

            if (!int.TryParse(RoundBox.Text, out var round)) { MessageBox.Show("Invalid round."); return; }
            if (!int.TryParse(TeamBox.Text, out var team)) { MessageBox.Show("Invalid team number."); return; }

            _record.Round = round;
            _record.Alliance = ((AllianceBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString()) ?? _record.Alliance;
            _record.TeamNumber = team;
            _record.MainAutoTask = (MainAutoBox.SelectedIndex == 1) ? 2 : 1;
            _record.MainTeleOpTask = (MainTeleBox.SelectedIndex == 1) ? 2 : 1;
            _record.AutoTask1 = Auto1Box.Value ?? 0;
            _record.AutoTask2 = Auto2Box.Value ?? 0;
            _record.TeleOpTask1 = Tele1Box.Value ?? 0;
            _record.TeleOpTask2 = Tele2Box.Value ?? 0;
            _record.ClimbLevel = ClimbBox.Value ?? 0;
            _record.Notes = NotesBox.Text;

            // 权限检查并更新（RecordService 内部也会再次校验）
            var ok = _recordService.UpdateRecordWithPermission(_record, _currentUserId);
            if (!ok)
            {
                MessageBox.Show("Update failed: you are not authorized to edit this record.");
                return;
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
