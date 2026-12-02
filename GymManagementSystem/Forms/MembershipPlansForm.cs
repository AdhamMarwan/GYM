using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GymManagementSystem.Controls;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    public class MembershipPlansForm : ShellForm
    {
        private static readonly Color[] Accents = { Theme.Info, Theme.Primary, Theme.Warning, Theme.Success };

        private readonly FlowLayoutPanel _flow = new FlowLayoutPanel();
        private readonly Label _subtitle;

        public MembershipPlansForm() : base(AppPage.Plans, "Membership Plans")
        {
            FlowLayoutPanel actions;
            Panel header = CreateHeader("Membership Plans", "", out actions, out _subtitle);

            RoundButton add = CreateButton("+  Add Plan", ButtonKind.Primary, 150);
            add.Click += (s, e) => AddPlan();
            actions.Controls.Add(add);

            _flow.Dock = DockStyle.Fill;
            _flow.Margin = Padding.Empty;
            _flow.BackColor = Theme.Background;
            _flow.AutoScroll = true;
            _flow.WrapContents = true;
            _flow.FlowDirection = FlowDirection.LeftToRight;
            _flow.Padding = new Padding(0, 4, 0, 0);

            TableLayoutPanel root = CreateLayout(
                new RowStyle(SizeType.Absolute, 78),
                new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(header, 0, 0);
            root.Controls.Add(_flow, 0, 1);
            Content.Controls.Add(root);

            LoadCards();
        }

        private void LoadCards()
        {
            DataStore data = DataStore.Instance;

            _flow.SuspendLayout();
            Control[] old = _flow.Controls.Cast<Control>().ToArray();
            _flow.Controls.Clear();
            foreach (Control c in old) c.Dispose();

            int maxMembers = data.Plans.Count == 0 ? 0 : data.Plans.Max(p => data.MemberCountForPlan(p.Name));
            bool popularMarked = false;

            for (int i = 0; i < data.Plans.Count; i++)
            {
                MembershipPlan plan = data.Plans[i];
                int count = data.MemberCountForPlan(plan.Name);
                bool popular = !popularMarked && maxMembers > 0 && count == maxMembers;
                if (popular) popularMarked = true;

                PlanCard card = new PlanCard(plan, count, popular, Accents[i % Accents.Length], EditPlan, DeletePlan);
                card.Margin = new Padding(0, 0, 24, 24);
                _flow.Controls.Add(card);
            }

            if (data.Plans.Count == 0)
            {
                Label empty = Ui.CreateLabel("No membership plans yet. Click \"+ Add Plan\" to create your first one.",
                    Theme.Body, Theme.Muted);
                empty.Margin = new Padding(4, 20, 0, 0);
                _flow.Controls.Add(empty);
            }

            _flow.ResumeLayout(true);
            _subtitle.Text = data.Plans.Count + (data.Plans.Count == 1 ? " plan available" : " plans available");
        }

        // Rebuild after the click handler has finished (the clicked card is disposed during the rebuild).
        private void ReloadLater()
        {
            BeginInvoke(new Action(LoadCards));
        }

        private void AddPlan()
        {
            using (PlanDialog dialog = new PlanDialog(null))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                DataStore.Instance.AddPlan(dialog.Result);
                LoadCards();
                Ui.Info(this, "Plan \"" + dialog.Result.Name + "\" was added successfully.", "Plan Added");
            }
        }

        private void EditPlan(MembershipPlan plan)
        {
            using (PlanDialog dialog = new PlanDialog(plan.Clone()))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                DataStore.Instance.UpdatePlan(dialog.Result);
                ReloadLater();
                Ui.Info(this, "Plan \"" + dialog.Result.Name + "\" was updated successfully.", "Plan Updated");
            }
        }

        private void DeletePlan(MembershipPlan plan)
        {
            int members = DataStore.Instance.MemberCountForPlan(plan.Name);
            string message = "Are you sure you want to delete the \"" + plan.Name + "\" plan?";
            if (members > 0)
                message += "\n\n" + members + (members == 1 ? " member is" : " members are") +
                           " currently on this plan. They will keep their membership, but the plan will no longer be available.";

            if (!Ui.Confirm(this, message, "Delete Plan")) return;

            DataStore.Instance.DeletePlan(plan.Id);
            ReloadLater();
            Ui.Info(this, "Plan deleted successfully.", "Plan Deleted");
        }
    }
}
