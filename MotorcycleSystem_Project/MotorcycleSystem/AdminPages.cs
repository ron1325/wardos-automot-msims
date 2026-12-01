using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MotorcycleSystem;

// ============================================================ USERS (Admin only)
public class UsersPage : UserControl, IPage
{
    private readonly DataGridView grid = new DataGridView();
    private readonly TextBox txtUser = new TextBox();
    private readonly TextBox txtFull = new TextBox();
    private readonly TextBox txtPass = new TextBox();
    private readonly ComboBox cmbRole = new ComboBox();
    private int selectedId;

    public UsersPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.White;
        Font = Theme.Base;

        var editor = new Panel { Dock = DockStyle.Right, Width = 330, BackColor = Theme.Light };
        int y = 14;
        var title = Theme.MakeLabel("User Details", true, 12F, Theme.Black);
        title.Location = new Point(16, y);
        editor.Controls.Add(title);
        y += 36;

        txtUser.MaxLength = 50;
        txtFull.MaxLength = 100;
        txtPass.MaxLength = 100;
        txtPass.UseSystemPasswordChar = true;
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.Items.Add("Admin");
        cmbRole.Items.Add("Staff");
        cmbRole.SelectedIndex = 1;
        Theme.AddField(editor, "Username", txtUser, ref y);
        Theme.AddField(editor, "Full name", txtFull, ref y);
        Theme.AddField(editor, "Password (leave blank to keep current)", txtPass, ref y);
        Theme.AddField(editor, "Role", cmbRole, ref y);

        var btnAdd = Theme.MakeButton("Add", true, 138); btnAdd.Location = new Point(16, y + 6);
        var btnUpdate = Theme.MakeButton("Update", false, 138); btnUpdate.Location = new Point(170, y + 6);
        var btnDelete = Theme.MakeButton("Delete", false, 138); btnDelete.Location = new Point(16, y + 52);
        var btnClear = Theme.MakeButton("Clear", false, 138); btnClear.Location = new Point(170, y + 52);
        btnAdd.Click += (s, e) => Save(false);
        btnUpdate.Click += (s, e) => Save(true);
        btnDelete.Click += (s, e) => Delete();
        btnClear.Click += (s, e) => ClearForm();
        editor.Controls.Add(btnAdd); editor.Controls.Add(btnUpdate);
        editor.Controls.Add(btnDelete); editor.Controls.Add(btnClear);

        Theme.StyleGrid(grid);
        grid.Dock = DockStyle.Fill;
        grid.SelectionChanged += (s, e) => FillForm();

        Controls.Add(grid);
        Controls.Add(editor);
    }

    public void Reload()
    {
        var dt = Db.Query("SELECT UserID, Username, FullName AS [Full Name], Role FROM USERS ORDER BY Username");
        grid.DataSource = dt;
        grid.Columns["UserID"].Visible = false;
        ClearForm();
    }

    private void ClearForm()
    {
        selectedId = 0;
        txtUser.Clear(); txtFull.Clear(); txtPass.Clear();
        cmbRole.SelectedIndex = 1;
        grid.ClearSelection();
    }

    private void FillForm()
    {
        if (grid.SelectedRows.Count == 0) return;
        if (!(grid.SelectedRows[0].DataBoundItem is DataRowView drv)) return;
        var row = drv.Row;
        selectedId = (int)row["UserID"];
        txtUser.Text = (string)row["Username"];
        txtFull.Text = (string)row["Full Name"];
        txtPass.Clear();
        cmbRole.SelectedItem = (string)row["Role"];
    }

    private void Save(bool update)
    {
        string user = txtUser.Text.Trim();
        string full = txtFull.Text.Trim();
        string pass = txtPass.Text;
        string role = cmbRole.SelectedItem as string ?? "Staff";

        if (update && selectedId == 0) { Theme.Warn("Select a user from the list first."); return; }
        if (user.Length == 0 || full.Length == 0) { Theme.Warn("Username and full name are required."); return; }
        if (!update && pass.Length < 6) { Theme.Warn("Password must be at least 6 characters."); return; }
        if (update && pass.Length > 0 && pass.Length < 6) { Theme.Warn("Password must be at least 6 characters."); return; }
        if (update && selectedId == Session.UserID && !string.Equals(role, Session.Role, StringComparison.OrdinalIgnoreCase))
        {
            Theme.Warn("You cannot change the role of the account you are signed in with.");
            return;
        }

        try
        {
            if (!update)
            {
                Db.Exec("INSERT INTO USERS (Username, Password, FullName, Role) VALUES (@u, @p, @f, @r)",
                    Db.P("@u", user), Db.P("@p", Security.Hash(pass)), Db.P("@f", full), Db.P("@r", role));
            }
            else if (pass.Length == 0)
            {
                Db.Exec("UPDATE USERS SET Username = @u, FullName = @f, Role = @r WHERE UserID = @id",
                    Db.P("@u", user), Db.P("@f", full), Db.P("@r", role), Db.P("@id", selectedId));
            }
            else
            {
                Db.Exec("UPDATE USERS SET Username = @u, Password = @p, FullName = @f, Role = @r WHERE UserID = @id",
                    Db.P("@u", user), Db.P("@p", Security.Hash(pass)), Db.P("@f", full), Db.P("@r", role), Db.P("@id", selectedId));
            }
            Reload();
        }
        catch (SqlException ex) when (Db.IsDuplicateError(ex))
        {
            Theme.Warn("That username is already taken.");
        }
        catch (Exception ex) { Theme.Error(ex); }
    }

    private void Delete()
    {
        if (selectedId == 0) { Theme.Warn("Select a user from the list first."); return; }
        if (selectedId == Session.UserID) { Theme.Warn("You cannot delete the account you are signed in with."); return; }
        if (!Theme.Confirm("Delete this user?")) return;
        try
        {
            Db.Exec("DELETE FROM USERS WHERE UserID = @id", Db.P("@id", selectedId));
            Reload();
        }
        catch (SqlException ex) when (Db.IsForeignKeyError(ex))
        {
            Theme.Warn("This user has recorded orders and cannot be deleted.");
        }
        catch (Exception ex) { Theme.Error(ex); }
    }
}

// ============================================================ DASHBOARD
public class DashboardPage : UserControl, IPage
{
    private readonly Label vProducts, vUnits, vToday, vSalesToday, vSalesTotal;
    private readonly DataGridView grid = new DataGridView();

    public DashboardPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.White;
        Font = Theme.Base;

        var flow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 112, WrapContents = false };
        flow.Controls.Add(MakeCard("PRODUCTS", out vProducts));
        flow.Controls.Add(MakeCard("UNITS IN STOCK", out vUnits));
        flow.Controls.Add(MakeCard("ORDERS TODAY", out vToday));
        flow.Controls.Add(MakeCard("SALES TODAY", out vSalesToday));
        flow.Controls.Add(MakeCard("TOTAL SALES", out vSalesTotal));

        var title = Theme.MakeLabel("Low Stock Items (5 or fewer)", true, 12F, Theme.Black);
        var titlePanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(0, 10, 0, 0) };
        titlePanel.Controls.Add(title);
        title.Location = new Point(0, 10);

        Theme.StyleGrid(grid);
        grid.Dock = DockStyle.Fill;

        Controls.Add(grid);
        Controls.Add(titlePanel);
        Controls.Add(flow);
    }

    private static Panel MakeCard(string caption, out Label value)
    {
        var card = new Panel { Width = 215, Height = 96, BackColor = Theme.Light, Margin = new Padding(0, 0, 14, 0) };
        var strip = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = Theme.Red };
        var cap = Theme.MakeLabel(caption, true, 9F, Theme.Gray);
        cap.Location = new Point(18, 12);
        value = new Label
        {
            AutoSize = false, Left = 16, Top = 36, Width = 190, Height = 46,
            Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Theme.Black, Text = "0"
        };
        card.Controls.Add(value);
        card.Controls.Add(cap);
        card.Controls.Add(strip);
        return card;
    }

    public void Reload()
    {
        vProducts.Text = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM PRODUCTS")).ToString("N0");
        vUnits.Text = Convert.ToInt32(Db.Scalar("SELECT ISNULL(SUM(Stock), 0) FROM PRODUCTS")).ToString("N0");
        vToday.Text = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM ORDERS WHERE OrderDate >= CAST(GETDATE() AS DATE)")).ToString("N0");
        vSalesToday.Text = Theme.Money(Convert.ToDecimal(Db.Scalar(
            "SELECT ISNULL(SUM(TotalAmount), 0) FROM ORDERS WHERE OrderDate >= CAST(GETDATE() AS DATE)")));
        vSalesTotal.Text = Theme.Money(Convert.ToDecimal(Db.Scalar("SELECT ISNULL(SUM(TotalAmount), 0) FROM ORDERS")));

        grid.DataSource = Db.Query(@"SELECT c.CategoryName AS Category, p.ProductName AS Product, p.Stock
                                     FROM PRODUCTS p INNER JOIN CATEGORIES c ON c.CategoryID = p.CategoryID
                                     WHERE p.Stock <= 5 ORDER BY p.Stock, p.ProductName");
        if (grid.Columns.Contains("Stock"))
            grid.Columns["Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        grid.ClearSelection();
    }
}
