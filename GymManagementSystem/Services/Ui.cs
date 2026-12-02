using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using GymManagementSystem.Controls;

namespace GymManagementSystem.Services
{
    /// <summary>Small helpers shared by all forms (message boxes, formatting, grid styling...).</summary>
    public static class Ui
    {
        // ------------------------------------------------------------------ formatting
        public static string Money(decimal value)
        {
            return "$" + value.ToString("N2", CultureInfo.InvariantCulture);
        }

        public static string Date(DateTime value)
        {
            return value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
        }

        // ------------------------------------------------------------------ message boxes
        public static void Info(IWin32Window owner, string text, string title)
        {
            MessageBox.Show(owner, text, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Warn(IWin32Window owner, string text, string title)
        {
            MessageBox.Show(owner, text, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Error(IWin32Window owner, string text, string title)
        {
            MessageBox.Show(owner, text, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirm(IWin32Window owner, string text, string title)
        {
            return MessageBox.Show(owner, text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        // ------------------------------------------------------------------ drawing
        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ------------------------------------------------------------------ controls
        /// <summary>A rounded dark input box containing a borderless TextBox.</summary>
        public static RoundedPanel CreateInput(out TextBox box, string placeholder, int width)
        {
            RoundedPanel panel = new RoundedPanel();
            panel.Radius = 10;
            panel.BackColor = Theme.Input;
            panel.OuterColor = Theme.Background;
            panel.Size = new Size(width, 46);
            panel.Padding = new Padding(14, 13, 14, 0);

            TextBox tb = new TextBox();
            tb.BorderStyle = BorderStyle.None;
            tb.BackColor = Theme.Input;
            tb.ForeColor = Theme.TextPrimary;
            tb.Font = Theme.InputFont;
            tb.PlaceholderText = placeholder;
            tb.Dock = DockStyle.Fill;
            panel.Controls.Add(tb);
            panel.Click += (s, e) => tb.Focus();

            box = tb;
            return panel;
        }

        public static Label CreateLabel(string text, Font font, Color color)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = font;
            label.ForeColor = color;
            label.BackColor = Color.Transparent;
            label.AutoSize = true;
            return label;
        }

        // ------------------------------------------------------------------ grids
        public static void StyleGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Theme.Card;
            grid.GridColor = Theme.Border;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AllowUserToOrderColumns = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 44;
            grid.RowTemplate.Height = 42;
            grid.ScrollBars = ScrollBars.Vertical;
            grid.Font = Theme.Body;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.CardAlt;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Muted;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.CardAlt;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Muted;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.SmallBold;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            grid.DefaultCellStyle.BackColor = Theme.Card;
            grid.DefaultCellStyle.ForeColor = Theme.TextPrimary;
            grid.DefaultCellStyle.SelectionBackColor = Theme.Selection;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            grid.DefaultCellStyle.Font = Theme.Body;

            grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.RowAlt;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Theme.TextPrimary;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.Selection;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
        }

        public static void AddColumn(DataGridView grid, string header, float weight)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.HeaderText = header;
            column.Name = "col" + grid.Columns.Count;
            column.FillWeight = weight;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid.Columns.Add(column);
        }

        /// <summary>Colours the text of a status column (Active / Expired / Paid / Pending / Failed).</summary>
        public static void ColorStatusColumn(DataGridView grid, int columnIndex)
        {
            grid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex != columnIndex || e.RowIndex < 0 || e.Value == null) return;
                string text = e.Value.ToString();
                Color color;
                switch (text)
                {
                    case "Active":
                    case "Paid":
                        color = Theme.Success; break;
                    case "Pending":
                        color = Theme.Warning; break;
                    default:
                        color = Theme.Primary; break;
                }
                e.CellStyle.ForeColor = color;
                e.CellStyle.SelectionForeColor = color;
                e.CellStyle.Font = Theme.BodyBold;
            };
        }

        public static int SelectedTag(DataGridView grid)
        {
            if (grid.SelectedRows.Count == 0 || grid.SelectedRows[0].Tag == null) return -1;
            return (int)grid.SelectedRows[0].Tag;
        }
    }
}
