using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MotorcycleSystem;

public class MainForm : Form
{
    public bool LoggedOut { get; private set; }

    private readonly Panel content = new Panel();
    private readonly Label lblTitle = new Label();
    private readonly Dictionary<string, Control> pages = new Dictionary<string, Control>();
    private readonly Dictionary<string, Button> navButtons = new Dictionary<string, Button>();
    private readonly Dictionary<string, string> titles = new Dictionary<string, string>
    {
        { "Dashboard", "Dashboard" },
        { "Sale", "New Sale" },
        { "Orders", "Order History" },
        { "Products", "Products and Inventory" },
        { "Categories", "Categories" },
        { "Users", "User Accounts" },
    };

    public MainForm()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Wardos Automot - Motorcycle Sales and Inventory Management System";
        ClientSize = new Size(1280, 760);
        MinimumSize = new Size(1100, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        Font = Theme.Base;

        content.Dock = DockStyle.Fill;
        content.Padding = new Padding(22, 16, 22, 16);
        content.BackColor = Color.White;

        // header
        var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.White };
        var line = new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = Theme.Red };
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTitle.ForeColor = Theme.Black;
        lblTitle.Location = new Point(22, 16);
        var lblUser = Theme.MakeLabel(Session.FullName + "   (" + Session.Role + ")", false, 10F, Theme.Gray);
        lblUser.Location = new Point(header.Width - 330, 22);
        header.Controls.Add(lblTitle);
        header.Controls.Add(lblUser);
        header.Controls.Add(line);
        header.SizeChanged += (s, e) => lblUser.Left = header.Width - lblUser.Width - 22;

        // pages
        AddPage("Dashboard", new DashboardPage());
        AddPage("Sale", new SalesPage());
        AddPage("Orders", new OrdersPage());
        AddPage("Products", new ProductsPage());
        if (Session.IsAdmin)
        {
            AddPage("Categories", new CategoriesPage());
            AddPage("Users", new UsersPage());
        }

        // sidebar
        var sidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = Theme.Black };

        var logout = MakeNav("Log out", "_logout");
        logout.Dock = DockStyle.Bottom;
        logout.Click += (s, e) => { LoggedOut = true; Close(); };
        sidebar.Controls.Add(logout);

        string[] order = { "Users", "Categories", "Products", "Orders", "Sale", "Dashboard" };
        var labels = new Dictionary<string, string>
        {
            { "Dashboard", "Dashboard" }, { "Sale", "New Sale" }, { "Orders", "Order History" },
            { "Products", "Products" }, { "Categories", "Categories" }, { "Users", "Users" },
        };
        foreach (string key in order)
        {
            if (!pages.ContainsKey(key)) continue;
            var b = MakeNav(labels[key], key);
            b.Click += (s, e) => ShowPage(key);
            navButtons[key] = b;
            sidebar.Controls.Add(b);
        }

        var brand = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = Theme.Black };
        var brandText = new Label
        {
            Text = "WARDOS\nAUTOMOT", Left = 22, Top = 22, Width = 190, Height = 62,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent
        };
        var brandBar = new Panel { Left = 24, Top = 90, Width = 48, Height = 4, BackColor = Theme.Red };
        brand.Controls.Add(brandText);
        brand.Controls.Add(brandBar);
        sidebar.Controls.Add(brand);

        Controls.Add(content);
        Controls.Add(header);
        Controls.Add(sidebar);

        Load += (s, e) => ShowPage("Dashboard");
    }

    private void AddPage(string key, Control page)
    {
        page.Visible = false;
        page.Dock = DockStyle.Fill;
        content.Controls.Add(page);
        pages[key] = page;
    }

    private Button MakeNav(string text, string key)
    {
        var b = new Button
        {
            Text = "   " + text, Dock = DockStyle.Top, Height = 48, FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.White, BackColor = Theme.Black,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), Cursor = Cursors.Hand, UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Theme.Dark2;
        return b;
    }

    private void ShowPage(string key)
    {
        foreach (var kv in pages) kv.Value.Visible = kv.Key == key;
        foreach (var kv in navButtons)
            kv.Value.BackColor = kv.Key == key ? Theme.Red : Theme.Black;
        lblTitle.Text = titles[key];
        try
        {
            ((IPage)pages[key]).Reload();
        }
        catch (Exception ex)
        {
            Theme.Error(ex);
        }
    }
}
