using System;
using System.Drawing;
using System.Windows.Forms;

namespace MotorcycleSystem;

public class LoginForm : Form
{
    private readonly TextBox txtUser = new TextBox();
    private readonly TextBox txtPass = new TextBox();
    private readonly Label lblMsg = new Label();

    public LoginForm()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Wardos Automot - Sign in";
        ClientSize = new Size(780, 460);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        Font = Theme.Base;

        var left = new Panel { Dock = DockStyle.Left, Width = 300, BackColor = Theme.Black };
        var bar = new Panel { Left = 32, Top = 168, Width = 60, Height = 5, BackColor = Theme.Red };
        var brand = new Label
        {
            Text = "WARDOS\nAUTOMOT", Left = 28, Top = 60, Width = 260, Height = 100,
            Font = new Font("Segoe UI", 26F, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent
        };
        var sub = new Label
        {
            Text = "Motorcycle Sales and Inventory Management System", Left = 30, Top = 190, Width = 240, Height = 70,
            Font = new Font("Segoe UI", 11F), ForeColor = Color.FromArgb(190, 190, 190), BackColor = Color.Transparent
        };
        var foot = new Label
        {
            Text = "Database Individual Project", Left = 30, Top = 410, Width = 250,
            Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(130, 130, 130), BackColor = Color.Transparent
        };
        left.Controls.Add(bar); left.Controls.Add(brand); left.Controls.Add(sub); left.Controls.Add(foot);

        var right = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        var title = Theme.MakeLabel("Sign in", true, 22F, Theme.Black);
        title.Location = new Point(60, 70);
        var hint = Theme.MakeLabel("Enter your account to continue.", false, 10F, Theme.Gray);
        hint.Location = new Point(62, 118);

        int y = 160;
        txtUser.MaxLength = 50;
        txtPass.MaxLength = 100;
        txtPass.UseSystemPasswordChar = true;
        right.Width = 480;
        Theme.AddField(right, "Username", txtUser, ref y);
        Theme.AddField(right, "Password", txtPass, ref y);
        txtUser.Left = 60; txtPass.Left = 60;
        txtUser.Width = 360; txtPass.Width = 360;
        txtUser.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtPass.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        foreach (Control c in right.Controls)
            if (c is Label && c != title && c != hint) c.Left = 62;

        lblMsg.Left = 60; lblMsg.Top = y - 8; lblMsg.Width = 380; lblMsg.Height = 44;
        lblMsg.ForeColor = Theme.Red; lblMsg.Font = new Font("Segoe UI", 9F);

        var btn = Theme.MakeButton("LOG IN", true, 360, 44);
        btn.Left = 60; btn.Top = y + 44;
        btn.Click += (s, e) => DoLogin();

        right.Controls.Add(title); right.Controls.Add(hint); right.Controls.Add(lblMsg); right.Controls.Add(btn);
        Controls.Add(right);
        Controls.Add(left);
        AcceptButton = btn;
    }

    private void DoLogin()
    {
        lblMsg.Text = "";
        string user = txtUser.Text.Trim();
        if (user.Length == 0 || txtPass.Text.Length == 0)
        {
            lblMsg.Text = "Please enter your username and password.";
            return;
        }
        try
        {
            var dt = Db.Query(
                "SELECT UserID, Username, FullName, Role FROM USERS WHERE Username = @u AND Password = @p",
                Db.P("@u", user), Db.P("@p", Security.Hash(txtPass.Text)));
            if (dt.Rows.Count == 1)
            {
                var r = dt.Rows[0];
                Session.UserID = (int)r["UserID"];
                Session.Username = (string)r["Username"];
                Session.FullName = (string)r["FullName"];
                Session.Role = (string)r["Role"];
                DialogResult = DialogResult.OK;
            }
            else
            {
                lblMsg.Text = "Invalid username or password.";
                txtPass.Clear();
                txtPass.Focus();
            }
        }
        catch (Exception ex)
        {
            lblMsg.Text = "Database error: " + ex.Message;
        }
    }
}

public class ConnectionForm : Form
{
    private readonly TextBox txtConn = new TextBox();
    private readonly Label lblStatus = new Label();

    public ConnectionForm(string message)
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Database connection";
        ClientSize = new Size(640, 420);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        Font = Theme.Base;

        var head = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Theme.Black };
        var t = Theme.MakeLabel("Cannot connect to SQL Server", true, 13F, Color.White);
        t.Location = new Point(20, 15);
        head.Controls.Add(t);
        var stripe = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = Theme.Red };

        var err = new Label
        {
            Text = message, Left = 20, Top = 72, Width = 600, Height = 70,
            ForeColor = Theme.Red, Font = new Font("Segoe UI", 9F)
        };
        var l = Theme.MakeLabel("Connection string (edit the Server part if needed):", false, 9.5F, Theme.Gray);
        l.Location = new Point(20, 150);
        txtConn.Multiline = true;
        txtConn.Left = 20; txtConn.Top = 174; txtConn.Width = 600; txtConn.Height = 70;
        txtConn.Text = Db.ConnectionString;

        var p1 = Theme.MakeButton("SQL Express", false, 130, 32); p1.Left = 20; p1.Top = 254;
        var p2 = Theme.MakeButton("LocalDB", false, 130, 32); p2.Left = 160; p2.Top = 254;
        var p3 = Theme.MakeButton("Default (localhost)", false, 170, 32); p3.Left = 300; p3.Top = 254;
        p1.Click += (s, e) => txtConn.Text = "Server=.\\SQLEXPRESS;Database=MotorcycleDB;Trusted_Connection=True;TrustServerCertificate=True;";
        p2.Click += (s, e) => txtConn.Text = "Server=(localdb)\\MSSQLLocalDB;Database=MotorcycleDB;Trusted_Connection=True;TrustServerCertificate=True;";
        p3.Click += (s, e) => txtConn.Text = "Server=localhost;Database=MotorcycleDB;Trusted_Connection=True;TrustServerCertificate=True;";

        lblStatus.Left = 20; lblStatus.Top = 300; lblStatus.Width = 600; lblStatus.Height = 40;
        lblStatus.Font = new Font("Segoe UI", 9F); lblStatus.ForeColor = Theme.Dark;

        var ok = Theme.MakeButton("Connect and Save", true, 180, 40); ok.Left = 20; ok.Top = 360;
        var exit = Theme.MakeButton("Exit", false, 100, 40); exit.Left = 210; exit.Top = 360;
        ok.Click += (s, e) => TrySave();
        exit.Click += (s, e) => { DialogResult = DialogResult.Cancel; };

        Controls.Add(err); Controls.Add(l); Controls.Add(txtConn);
        Controls.Add(p1); Controls.Add(p2); Controls.Add(p3);
        Controls.Add(lblStatus); Controls.Add(ok); Controls.Add(exit);
        Controls.Add(stripe); Controls.Add(head);
    }

    private void TrySave()
    {
        string old = Db.ConnectionString;
        Db.ConnectionString = txtConn.Text.Trim();
        try
        {
            lblStatus.ForeColor = Theme.Dark;
            lblStatus.Text = "Connecting...";
            Refresh();
            Db.EnsureDatabase();
            AppConfig.Save(new AppSettings { ConnectionString = Db.ConnectionString });
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Db.ConnectionString = old;
            lblStatus.ForeColor = Theme.Red;
            lblStatus.Text = ex.Message;
        }
    }
}
