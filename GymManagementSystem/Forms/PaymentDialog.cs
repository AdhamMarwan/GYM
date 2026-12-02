using System;
using System.Windows.Forms;
using GymManagementSystem.Controls;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    /// <summary>Window used to record a new payment.</summary>
    public class PaymentDialog : DarkDialog
    {
        private sealed class MemberItem
        {
            public Member Member;
            public override string ToString()
            {
                return "#" + Member.Id + "   " + Member.FullName;
            }
        }

        private readonly ComboBox _member = new ComboBox();
        private readonly NumericUpDown _amount = new NumericUpDown();
        private readonly DarkDatePicker _date = new DarkDatePicker();
        private readonly ComboBox _method = new ComboBox();
        private readonly ComboBox _status = new ComboBox();

        public Payment Result { get; private set; }

        public PaymentDialog()
            : base("Add Payment", "Record a payment received from a member.", 215, "Save Payment")
        {
            foreach (Member m in DataStore.Instance.Members)
                _member.Items.Add(new MemberItem { Member = m });
            AddField("MEMBER", _member, 0, 0, BodyWidth);

            _amount.Minimum = 0;
            _amount.Maximum = 100000;
            _amount.DecimalPlaces = 2;
            _amount.Increment = 5;
            _amount.ThousandsSeparator = true;
            AddField("AMOUNT ($)", _amount, 0, 70, 210);

            AddField("PAYMENT DATE", _date, 230, 70, 210);

            _method.Items.AddRange(Payment.Methods);
            AddField("PAYMENT METHOD", _method, 0, 140, 210);

            _status.Items.AddRange(Payment.Statuses);
            AddField("STATUS", _status, 230, 140, 210);

            _method.SelectedIndex = 0;
            _status.SelectedIndex = 0;
            _date.Value = DateTime.Today;

            // Convenience: choosing a member pre-fills the price of their membership plan.
            _member.SelectedIndexChanged += (s, e) =>
            {
                MemberItem item = _member.SelectedItem as MemberItem;
                if (item == null) return;
                MembershipPlan plan = DataStore.Instance.GetPlanByName(item.Member.MembershipType);
                if (plan != null && plan.Price <= _amount.Maximum)
                    _amount.Value = plan.Price;
            };
        }

        protected override bool TrySave()
        {
            MemberItem item = _member.SelectedItem as MemberItem;
            if (item == null)
            {
                Invalid("Please select the member who made the payment.", _member);
                return false;
            }

            if (_amount.Value <= 0)
            {
                Invalid("The amount must be greater than zero.", _amount);
                return false;
            }

            Result = new Payment
            {
                MemberId = item.Member.Id,
                MemberName = item.Member.FullName,
                Amount = _amount.Value,
                PaymentDate = _date.Value,
                Method = _method.Text,
                Status = _status.Text
            };
            return true;
        }

        /// <summary>Shows the "Add payment" dialog and stores the payment. Returns true if one was added.</summary>
        public static bool ShowAdd(IWin32Window owner)
        {
            if (DataStore.Instance.Members.Count == 0)
            {
                Ui.Warn(owner, "There are no members yet.\nPlease add a member before recording a payment.", "Add Payment");
                return false;
            }

            using (PaymentDialog dialog = new PaymentDialog())
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK) return false;
                DataStore.Instance.AddPayment(dialog.Result);
                Ui.Info(owner, "Payment of " + Ui.Money(dialog.Result.Amount) + " from " + dialog.Result.MemberName + " was recorded.", "Payment Added");
                return true;
            }
        }
    }
}
