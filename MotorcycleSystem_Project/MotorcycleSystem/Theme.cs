using System;
using System.Drawing;
using System.Windows.Forms;

namespace MotorcycleSystem;

public static class Theme
{
    public static readonly Color Red = Color.FromArgb(200, 16, 46);
    public static readonly Color Black = Color.FromArgb(17, 17, 17);
    public static readonly Color Dark = Color.FromArgb(51, 51, 51);
    public static readonly Color Dark2 = Color.FromArgb(48, 48, 48);
    public static readonly Color Gray = Color.FromArgb(107, 107, 107);
    public static readonly Color Light = Color.FromArgb(244, 244, 244);
    public static readonly Color Border = Color.FromArgb(220, 220, 220);

    public static readonly Font Base = new Font("Segoe UI", 10F);
    public static readonly Font Bold = new Font("Segoe UI", 10F, FontStyle.Bold);

    public static string Money(decimal value) { return "\u20B1" + value.ToString("N2"); }

    public static Button MakeButton(string text, bool primary, int width = 120, int height = 38)
    {
        var b = new Button();
        b.Text = text;
        b.Width = width;
        b.Height = height;
        b.FlatStyle = FlatStyle.Flat;
        b.Font = Bold;
        b.Cursor = Cursors.Hand;
        b.UseVisualStyleBackColor = false;
        b.FlatAppearance.BorderSize = primary ? 0 : 1;
        b.FlatAppearance.BorderColor = Dark;
        b.BackColor = primary ? Red : Color.White;
        b.ForeColor = primary ? Color.White : Dark;
        return b;
    }

    public static Label MakeLabel(string text, bool bold = false, float size = 10F, Color? color = null)
    {
        var l = new Label();
        l.Text = text;
        l.AutoSize = true;
        l.Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
        l.ForeColor = color ?? Dark;
        l.BackColor = Color.Transparent;
        return l;
    }

    public static void AddField(Control parent, string label, Control input, ref int y)
    {
        var l = MakeLabel(label, false, 9F, Gray);
        l.Location = new Point(16, y);
        parent.Controls.Add(l);
        input.Location = new Point(16, y + 22);
        input.Width = parent.Width - 32;
        input.Font = Base;
        input.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        parent.Controls.Add(input);
        y += 64;
    }

    public static void StyleGrid(DataGridView g)
    {
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.None;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersDefaultCellStyle.BackColor = Black;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = Bold;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Black;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 36;
        g.RowHeadersVisible = false;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.MultiSelect = false;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.AlternatingRowsDefaultCellStyle.BackColor = Light;
        g.DefaultCellStyle.SelectionBackColor = Red;
        g.DefaultCellStyle.SelectionForeColor = Color.White;
        g.DefaultCellStyle.Font = Base;
        g.RowTemplate.Height = 30;
        g.GridColor = Border;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
    }

    public static void Money(DataGridView g, params string[] columns)
    {
        foreach (string c in columns)
        {
            if (!g.Columns.Contains(c)) continue;
            g.Columns[c].DefaultCellStyle.Format = "N2";
            g.Columns[c].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    public static void Error(Exception ex)
    {
        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    public static void Warn(string msg)
    {
        MessageBox.Show(msg, "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    public static void Info(string msg)
    {
        MessageBox.Show(msg, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    public static bool Confirm(string msg)
    {
        return MessageBox.Show(msg, "Please confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
