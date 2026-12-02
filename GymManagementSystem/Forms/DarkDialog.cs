using System;
using System.Drawing;
using System.Windows.Forms;
using GymManagementSystem.Controls;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    /// <summary>Base class for the Add / Edit pop-up windows (dark themed, Save + Cancel buttons).</summary>
    public abstract class DarkDialog : Form
    {
        protected const int BodyWidth = 440;

        protected readonly Panel Body = new Panel();
        protected readonly RoundButton BtnSave = new RoundButton();
        protected readonly RoundButton BtnCancel = new RoundButton();

        protected DarkDialog(string title, string subtitle, int bodyHeight, string saveText)
        {
            Text = title;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Body;
            BackColor = Theme.Background;
            ForeColor = Theme.TextPrimary;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(496, 96 + bodyHeight + 84);

            Label titleLabel = Ui.CreateLabel(title, new Font("Segoe UI", 16F, FontStyle.Bold), Theme.TextPrimary);
            titleLabel.Location = new Point(28, 20);
            Label subtitleLabel = Ui.CreateLabel(subtitle, Theme.Body, Theme.Muted);
            subtitleLabel.Location = new Point(30, 56);

            Body.BackColor = Theme.Background;
            Body.Location = new Point(28, 96);
            Body.Size = new Size(BodyWidth, bodyHeight);

            int buttonY = 96 + bodyHeight + 20;
            BtnSave.Text = saveText;
            BtnSave.Kind = ButtonKind.Primary;
            BtnSave.Size = new Size(140, 44);
            BtnSave.Location = new Point(496 - 28 - 140, buttonY);
            BtnSave.Click += (s, e) =>
            {
                if (TrySave()) DialogResult = DialogResult.OK;
            };

            BtnCancel.Text = "Cancel";
            BtnCancel.Kind = ButtonKind.Secondary;
            BtnCancel.Size = new Size(110, 44);
            BtnCancel.Location = new Point(496 - 28 - 140 - 12 - 110, buttonY);
            BtnCancel.DialogResult = DialogResult.Cancel;

            Controls.Add(titleLabel);
            Controls.Add(subtitleLabel);
            Controls.Add(Body);
            Controls.Add(BtnSave);
            Controls.Add(BtnCancel);

            AcceptButton = BtnSave;
            CancelButton = BtnCancel;
        }

        /// <summary>Validates the input and stores the result. Return false to keep the dialog open.</summary>
        protected abstract bool TrySave();

        protected T AddField<T>(string caption, T control, int x, int y, int width) where T : Control
        {
            Label label = Ui.CreateLabel(caption, Theme.SmallBold, Theme.Muted);
            label.Location = new Point(x, y);

            StyleInput(control);
            control.Location = new Point(x, y + 24);
            control.Width = width;

            Body.Controls.Add(label);
            Body.Controls.Add(control);
            return control;
        }

        private static void StyleInput(Control control)
        {
            control.Font = Theme.InputFont;

            TextBox textBox = control as TextBox;
            if (textBox != null)
            {
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.BackColor = Theme.Input;
                textBox.ForeColor = Theme.TextPrimary;
                return;
            }

            ComboBox combo = control as ComboBox;
            if (combo != null)
            {
                combo.DropDownStyle = ComboBoxStyle.DropDownList;
                combo.FlatStyle = FlatStyle.Flat;
                combo.BackColor = Theme.Input;
                combo.ForeColor = Theme.TextPrimary;
                return;
            }

            NumericUpDown numeric = control as NumericUpDown;
            if (numeric != null)
            {
                numeric.BorderStyle = BorderStyle.FixedSingle;
                numeric.BackColor = Theme.Input;
                numeric.ForeColor = Theme.TextPrimary;
            }
        }

        protected void Invalid(string message, Control focus)
        {
            Ui.Warn(this, message, "Validation");
            if (focus != null) focus.Focus();
        }
    }
}
