using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using GymManagementSystem.Controls;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    /// <summary>Add / Edit member window. Pass null to add a new member, or a copy of a member to edit.</summary>
    public class MemberDialog : DarkDialog
    {
        private readonly Member _original;
        private readonly TextBox _name = new TextBox();
        private readonly TextBox _phone = new TextBox();
        private readonly NumericUpDown _age = new NumericUpDown();
        private readonly ComboBox _gender = new ComboBox();
        private readonly ComboBox _plan = new ComboBox();
        private readonly DarkDatePicker _join = new DarkDatePicker();
        private readonly DarkDatePicker _expiry = new DarkDatePicker();
        private bool _ready;

        public Member Result { get; private set; }

        public MemberDialog(Member existing)
            : base(existing == null ? "Add New Member" : "Edit Member",
                   existing == null ? "Enter the member details below." : "Update the member details below.",
                   345,
                   existing == null ? "Add Member" : "Save Changes")
        {
            _original = existing;

            AddField("FULL NAME", _name, 0, 0, BodyWidth);
            AddField("PHONE NUMBER", _phone, 0, 70, BodyWidth);

            _age.Minimum = 12;
            _age.Maximum = 90;
            _age.Value = 25;
            AddField("AGE", _age, 0, 140, 210);

            _gender.Items.AddRange(new object[] { "Male", "Female" });
            AddField("GENDER", _gender, 230, 140, 210);

            foreach (MembershipPlan plan in DataStore.Instance.Plans)
                _plan.Items.Add(plan.Name);
            AddField("MEMBERSHIP TYPE", _plan, 0, 210, BodyWidth);

            AddField("JOIN DATE", _join, 0, 280, 210);
            AddField("EXPIRY DATE", _expiry, 230, 280, 210);

            if (existing != null)
            {
                _name.Text = existing.FullName;
                _phone.Text = existing.Phone;
                _age.Value = Math.Max(_age.Minimum, Math.Min(_age.Maximum, existing.Age));
                _gender.SelectedItem = existing.Gender;
                if (!_plan.Items.Contains(existing.MembershipType))
                    _plan.Items.Add(existing.MembershipType);
                _plan.SelectedItem = existing.MembershipType;
                _join.Value = existing.JoinDate;
                _expiry.Value = existing.ExpiryDate;
            }
            else
            {
                _gender.SelectedIndex = 0;
                if (_plan.Items.Count > 0) _plan.SelectedIndex = 0;
                _join.Value = DateTime.Today;
                UpdateExpiry();
            }

            _ready = true;
            _plan.SelectedIndexChanged += (s, e) => UpdateExpiry();
            _join.ValueChanged += (s, e) => UpdateExpiry();
            Shown += (s, e) => _name.Focus();
        }

        /// <summary>Expiry date = join date + plan duration (the user can still change it afterwards).</summary>
        private void UpdateExpiry()
        {
            if (!_ready && _original != null) return;
            MembershipPlan plan = DataStore.Instance.GetPlanByName(_plan.Text);
            if (plan != null)
                _expiry.Value = _join.Value.AddMonths(plan.DurationMonths);
        }

        protected override bool TrySave()
        {
            string name = _name.Text.Trim();
            string phone = _phone.Text.Trim();

            if (name.Length < 3 || !name.Any(char.IsLetter))
            {
                Invalid("Please enter the member's full name (at least 3 characters).", _name);
                return false;
            }

            int digits = phone.Count(char.IsDigit);
            if (!Regex.IsMatch(phone, @"^[0-9+()\-\s]+$") || digits < 7 || digits > 15)
            {
                Invalid("Please enter a valid phone number (7 to 15 digits, e.g. +20 100 123 4567).", _phone);
                return false;
            }

            if (_gender.SelectedIndex < 0)
            {
                Invalid("Please select the member's gender.", _gender);
                return false;
            }

            if (_plan.SelectedIndex < 0)
            {
                Invalid("Please select a membership type.", _plan);
                return false;
            }

            if (_expiry.Value.Date < _join.Value.Date)
            {
                Invalid("The expiry date cannot be earlier than the join date.", _expiry);
                return false;
            }

            Result = new Member
            {
                Id = _original != null ? _original.Id : 0,
                FullName = name,
                Phone = phone,
                Age = (int)_age.Value,
                Gender = _gender.Text,
                MembershipType = _plan.Text,
                JoinDate = _join.Value,
                ExpiryDate = _expiry.Value
            };
            return true;
        }

        /// <summary>Shows the "Add member" dialog and stores the new member. Returns true if one was added.</summary>
        public static bool ShowAdd(IWin32Window owner)
        {
            if (DataStore.Instance.Plans.Count == 0)
            {
                Ui.Warn(owner, "There are no membership plans yet.\nPlease create a plan first (Membership Plans page).", "Add Member");
                return false;
            }

            using (MemberDialog dialog = new MemberDialog(null))
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK) return false;
                DataStore.Instance.AddMember(dialog.Result);
                Ui.Info(owner, "Member \"" + dialog.Result.FullName + "\" was added successfully.", "Member Added");
                return true;
            }
        }
    }
}
