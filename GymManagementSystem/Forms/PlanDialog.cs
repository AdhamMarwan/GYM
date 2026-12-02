using System;
using System.Linq;
using System.Windows.Forms;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    /// <summary>Add / Edit membership plan window.</summary>
    public class PlanDialog : DarkDialog
    {
        private readonly MembershipPlan _original;
        private readonly TextBox _name = new TextBox();
        private readonly NumericUpDown _months = new NumericUpDown();
        private readonly NumericUpDown _price = new NumericUpDown();
        private readonly TextBox _description = new TextBox();

        public MembershipPlan Result { get; private set; }

        public PlanDialog(MembershipPlan existing)
            : base(existing == null ? "Add Membership Plan" : "Edit Membership Plan",
                   existing == null ? "Create a new plan for your members." : "Update the plan details below.",
                   272,
                   existing == null ? "Add Plan" : "Save Changes")
        {
            _original = existing;

            AddField("PLAN NAME", _name, 0, 0, BodyWidth);

            _months.Minimum = 1;
            _months.Maximum = 36;
            _months.Value = 1;
            AddField("DURATION (MONTHS)", _months, 0, 70, 210);

            _price.Minimum = 0;
            _price.Maximum = 100000;
            _price.DecimalPlaces = 2;
            _price.Increment = 5;
            _price.ThousandsSeparator = true;
            AddField("PRICE ($)", _price, 230, 70, 210);

            AddField("DESCRIPTION", _description, 0, 140, BodyWidth);
            _description.Multiline = true;
            _description.AcceptsReturn = true;
            _description.ScrollBars = ScrollBars.Vertical;
            _description.Height = 100;

            if (existing != null)
            {
                _name.Text = existing.Name;
                _months.Value = Math.Max(_months.Minimum, Math.Min(_months.Maximum, existing.DurationMonths));
                _price.Value = Math.Max(_price.Minimum, Math.Min(_price.Maximum, existing.Price));
                _description.Text = existing.Description;
            }

            Shown += (s, e) => _name.Focus();
        }

        protected override bool TrySave()
        {
            string name = _name.Text.Trim();
            string description = _description.Text.Trim();
            int id = _original != null ? _original.Id : 0;

            if (name.Length < 2)
            {
                Invalid("Please enter a plan name (at least 2 characters).", _name);
                return false;
            }

            if (DataStore.Instance.Plans.Any(p => p.Id != id && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                Invalid("A plan named \"" + name + "\" already exists. Please choose a different name.", _name);
                return false;
            }

            if (_price.Value <= 0)
            {
                Invalid("The price must be greater than zero.", _price);
                return false;
            }

            if (description.Length == 0)
            {
                Invalid("Please enter a short description for the plan.", _description);
                return false;
            }

            Result = new MembershipPlan
            {
                Id = id,
                Name = name,
                DurationMonths = (int)_months.Value,
                Price = _price.Value,
                Description = description
            };
            return true;
        }
    }
}
