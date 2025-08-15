using System.Windows.Controls;
using ScoutingHelper.Services;
using ScoutingHelper.Models;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Media;

namespace ScoutingHelper.Views
{
    public partial class LeaderboardPage : Page
    {
        private readonly Match _match;
        private readonly RecordService _recordService;
        // current sort state
        private string _currentSort = "Total";
        private bool _descending = true;

        public LeaderboardPage(Match match)
        {
            InitializeComponent();
            _match = match;
            _recordService = new RecordService();
            LoadLeaderboard(_currentSort, _descending);
            UpdateButtonHighlights();
        }

        private void LoadLeaderboard(string sortBy, bool descending)
        {
            try
            {
                List<LeaderboardEntry> data = _recordService.GetLeaderboard(_match.Id, sortBy, descending);
                LeaderboardGrid.ItemsSource = data;
                _currentSort = sortBy;
                _descending = descending;
                UpdateButtonHighlights();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Failed to load leaderboard: {ex.Message}");
            }
        }

        private void Sort_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is string tag)
            {
                // if clicking the same sort key, toggle direction; otherwise default to descending
                if (tag == _currentSort)
                    _descending = !_descending;
                else
                    _descending = true;

                LoadLeaderboard(tag, _descending);
            }
        }
        private void UpdateButtonHighlights()
        {
            // 安全地读取资源，若不存在则回退到常量 Brush
            var activeBrush = Application.Current.TryFindResource("Brush.PrimaryDark") as Brush ?? Brushes.DarkBlue;
            var normalBrush = Application.Current.TryFindResource("Brush.Primary") as Brush ?? Brushes.DodgerBlue;

            // 将排序 key 转换为显示文本（集中管理）
            static string LabelFor(string key) => key switch
            {
                "Total" => "Total",
                "AvgAuto1" => "Avg Auto1",
                "AvgAuto2" => "Avg Auto2",
                "AvgTele1" => "Avg Tele1",
                "AvgTele2" => "Avg Tele2",
                "AvgClimb" => "Avg Climb",
                _ => key
            };

            // 局部函数：设置单个按钮状态
            void SetButtonState(Button btn, string key)
            {
                if (btn == null) return;

                // 如果按钮的原始 Content 不是字符串，建议事先在 XAML 的 Tag 保存显示文本
                // 我们优先使用 Tag 作为基准文本（如果有），否则用 LabelFor
                string baseLabel = btn.Tag as string ?? LabelFor(key);

                if (key == _currentSort)
                {
                    // active
                    btn.Background = activeBrush;
                    var arrow = _descending ? "▼" : "▲";
                    btn.Content = $"{baseLabel} {arrow}";
                }
                else
                {
                    // normal
                    btn.Background = normalBrush;
                    btn.Content = baseLabel;
                }
            }

            // 调用每个按钮（确保这些字段在 XAML 中命名存在）
            SetButtonState(BtnTotal, "Total");
            SetButtonState(BtnAvgAuto1, "AvgAuto1");
            SetButtonState(BtnAvgAuto2, "AvgAuto2");
            SetButtonState(BtnAvgTele1, "AvgTele1");
            SetButtonState(BtnAvgTele2, "AvgTele2");
            SetButtonState(BtnAvgClimb, "AvgClimb");
        }

    }
}
