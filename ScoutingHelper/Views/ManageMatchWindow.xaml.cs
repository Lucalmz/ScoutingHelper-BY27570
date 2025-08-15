using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ScoutingHelper.Models;
using ScoutingHelper.Services;
using System.Collections.Generic;

namespace ScoutingHelper.Views
{
    public partial class ManageMatchWindow : Window
    {
        private readonly Match _match;
        private readonly User _owner;
        private readonly MatchService _matchService;

        public ManageMatchWindow(Match match, User owner)
        {
            InitializeComponent();
            _match = match;
            _owner = owner;
            _matchService = new MatchService();
            Reload();
        }

        private void Reload()
        {
            // Pending requests (only owner can view/manage them)
            var pending = _matchService.GetPendingRequestsWithUsername(_owner.Id, _match.Id).ToList();
            RequestsList.ItemsSource = pending;

            // Members: map to anonymous objects { user, member } so XAML binding {Binding user.Username} works reliably
            var membersRaw = _matchService.GetMembers(_owner.Id, _match.Id);
            var members = membersRaw.Select(x => new { user = x.user, member = x.member }).ToList();
            MembersList.ItemsSource = members;
        }

        private void Approve_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is int reqId)
            {
                var result = MessageBox.Show("Approve this join request?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    _matchService.ApproveRequest(_owner.Id, reqId);
                    Reload();
                }
            }
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is int reqId)
            {
                var result = MessageBox.Show("Reject this join request?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    _matchService.RejectRequest(_owner.Id, reqId);
                    Reload();
                }
            }
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is int memberId)
            {
                var result = MessageBox.Show("Remove this member from the match?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    _matchService.RemoveMember(_owner.Id, memberId);
                    Reload();
                }
            }
        }

        private void Promote_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is int memberId)
            {
                var result = MessageBox.Show("Promote this member to Owner?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    _matchService.PromoteToOwner(_owner.Id, memberId);
                    Reload();
                }
            }
        }
    }
}
