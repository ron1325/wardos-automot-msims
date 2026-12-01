using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MotorcycleSystem;

// ============================================================ NEW SALE (ORDER)
public class SalesPage : UserControl, IPage
{
    private readonly DataGridView gridProducts = new DataGridView();
    private readonly DataGridView gridCart = new DataGridView();
    private readonly TextBox txtSearch = new TextBox();
    private readonly NumericUpDown numQty = new NumericUpDown();
    private readonly Label lblTotal = new Label();
    private readonly DataTable cart = new DataTable();

    public SalesPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.White;
        Font = Theme.Base;

        cart.Columns.Add("ProductID", typeof(int));
        cart.Columns.Add("Product", typeof(string));
        cart.Columns.Add("Price", typeof(decimal));
        cart.Columns.Add("Qty", typeof(int));
        cart.Columns.Add("Subtotal", typeof(decimal));

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // ---------- left: available products
        var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 10, 0) };
        var leftTitle = Theme.MakeLabel("Available Products", true, 12F, Theme.Black);
        var leftTitlePanel = new Panel { Dock = DockStyle.Top, Height = 34 };
        leftTitlePanel.Controls.Add(leftTitle);
        var searchPanel = new Panel { Dock = DockStyle.Top, Height = 40 };
        txtSearch.PlaceholderText = "Search product...";
        txtSearch.Left = 0; txtSearch.Top = 4; txtSearch.Width = 320;
        searchPanel.Controls.Add(txtSearch);
        txtSearch.TextChanged += (s, e) => LoadProducts();

        var addPanel = new Panel { Dock = DockStyle.Bottom, Height = 56 };
        var lq = Theme.MakeLabel("Quantity", false, 10F, Theme.Gray);
        lq.Location = new Point(0, 18);
        numQty.Minimum = 1; numQty.Maximum = 1000; numQty.Value = 1;
        numQty.Left = 70; numQty.Top = 14; numQty.Width = 80;
        var btnAdd = Theme.MakeButton("Add to Order", true, 150, 38);
        btnAdd.Left = 170; btnAdd.Top = 9;
        btnAdd.Click += (s, e) => AddToCart();
        addPanel.Controls.Add(lq); addPanel.Controls.Add(numQty); addPanel.Controls.Add(btnAdd);

        Theme.StyleGrid(gridProducts);
        gridProducts.Dock = DockStyle.Fill;
        gridProducts.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) AddToCart(); };

        left.Controls.Add(gridProducts);
        left.Controls.Add(addPanel);
        left.Controls.Add(searchPanel);
        left.Controls.Add(leftTitlePanel);

        // ---------- right: current order
        var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 0, 0) };
        var rightTitle = Theme.MakeLabel("Current Order", true, 12F, Theme.Black);
        var rightTitlePanel = new Panel { Dock = DockStyle.Top, Height = 34 };
        rightTitlePanel.Controls.Add(rightTitle);

        Theme.StyleGrid(gridCart);
        gridCart.Dock = DockStyle.Fill;
        gridCart.DataBindingComplete += (s, e) => FormatCart();
        gridCart.DataSource = cart;
        FormatCart();

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 150, BackColor = Theme.Light };
        lblTotal.AutoSize = false;
        lblTotal.Left = 14; lblTotal.Top = 10; lblTotal.Width = 360; lblTotal.Height = 44;
        lblTotal.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTotal.ForeColor = Theme.Black;
        var btnRemove = Theme.MakeButton("Remove Item", false, 130, 38); btnRemove.Left = 14; btnRemove.Top = 62;
        var btnClear = Theme.MakeButton("Clear", false, 100, 38); btnClear.Left = 154; btnClear.Top = 62;
        var btnCheckout = Theme.MakeButton("CHECKOUT", true, 240, 44); btnCheckout.Left = 14; btnCheckout.Top = 104;
        btnRemove.Click += (s, e) => RemoveItem();
        btnClear.Click += (s, e) => { cart.Rows.Clear(); RefreshTotal(); };
        btnCheckout.Click += (s, e) => Checkout();
        bottom.Controls.Add(lblTotal); bottom.Controls.Add(btnRemove);
        bottom.Controls.Add(btnClear); bottom.Controls.Add(btnCheckout);

        right.Controls.Add(gridCart);
        right.Controls.Add(bottom);
        right.Controls.Add(rightTitlePanel);

        layout.Controls.Add(left, 0, 0);
        layout.Controls.Add(right, 1, 0);
        Controls.Add(layout);
        RefreshTotal();
    }

    public void Reload()
    {
        LoadProducts();
    }

    private void FormatCart()
    {
        if (gridCart.Columns.Contains("ProductID")) gridCart.Columns["ProductID"].Visible = false;
        Theme.Money(gridCart, "Price", "Subtotal");
        if (gridCart.Columns.Contains("Qty"))
            gridCart.Columns["Qty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    private void LoadProducts()
    {
        var dt = Db.Query(@"SELECT p.ProductID, p.ProductName AS Product, c.CategoryName AS Category, p.Price, p.Stock
                            FROM PRODUCTS p INNER JOIN CATEGORIES c ON c.CategoryID = p.CategoryID
                            WHERE p.Stock > 0 AND (@q = '' OR p.ProductName LIKE '%' + @q + '%')
                            ORDER BY p.ProductName",
                            Db.P("@q", txtSearch.Text.Trim()));
        gridProducts.DataSource = dt;
        gridProducts.Columns["ProductID"].Visible = false;
        Theme.Money(gridProducts, "Price");
        gridProducts.Columns["Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    private void AddToCart()
    {
        if (gridProducts.CurrentRow == null || !(gridProducts.CurrentRow.DataBoundItem is DataRowView drv))
        {
            Theme.Warn("Select a product from the list first.");
            return;
        }
        var p = drv.Row;
        int id = (int)p["ProductID"];
        string name = (string)p["Product"];
        decimal price = (decimal)p["Price"];
        int stock = (int)p["Stock"];
        int qty = (int)numQty.Value;

        DataRow existing = null;
        foreach (DataRow r in cart.Rows)
            if ((int)r["ProductID"] == id) { existing = r; break; }

        int newQty = qty + (existing == null ? 0 : (int)existing["Qty"]);
        if (newQty > stock)
        {
            Theme.Warn("Only " + stock + " unit(s) of \"" + name + "\" are in stock.");
            return;
        }
        if (existing == null)
            cart.Rows.Add(id, name, price, qty, price * qty);
        else
        {
            existing["Qty"] = newQty;
            existing["Subtotal"] = price * newQty;
        }
        numQty.Value = 1;
        RefreshTotal();
    }

    private void RemoveItem()
    {
        if (gridCart.CurrentRow == null || !(gridCart.CurrentRow.DataBoundItem is DataRowView drv))
        {
            Theme.Warn("Select an item in the order first.");
            return;
        }
        cart.Rows.Remove(drv.Row);
        RefreshTotal();
    }

    private decimal CartTotal()
    {
        decimal total = 0;
        foreach (DataRow r in cart.Rows) total += (decimal)r["Subtotal"];
        return total;
    }

    private void RefreshTotal()
    {
        lblTotal.Text = "TOTAL  " + Theme.Money(CartTotal());
    }

    private void Checkout()
    {
        if (cart.Rows.Count == 0) { Theme.Warn("The order is empty. Add at least one item."); return; }
        decimal total = CartTotal();
        if (!Theme.Confirm("Save this order with a total of " + Theme.Money(total) + "?")) return;

        int orderId = 0;
        try
        {
            using (var con = Db.Open())
            using (var tx = con.BeginTransaction())
            {
                try
                {
                    using (var cmd = new SqlCommand(
                        "INSERT INTO ORDERS (UserID, TotalAmount) OUTPUT INSERTED.OrderID VALUES (@u, @t)", con, tx))
                    {
                        cmd.Parameters.AddWithValue("@u", Session.UserID);
                        cmd.Parameters.AddWithValue("@t", total);
                        orderId = (int)cmd.ExecuteScalar();
                    }

                    foreach (DataRow r in cart.Rows)
                    {
                        int pid = (int)r["ProductID"];
                        int qty = (int)r["Qty"];
                        decimal sub = (decimal)r["Subtotal"];

                        using (var upd = new SqlCommand(
                            "UPDATE PRODUCTS SET Stock = Stock - @q WHERE ProductID = @p AND Stock >= @q", con, tx))
                        {
                            upd.Parameters.AddWithValue("@q", qty);
                            upd.Parameters.AddWithValue("@p", pid);
                            if (upd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException(
                                    "Not enough stock for \"" + r["Product"] + "\". Please refresh the list and try again.");
                        }
                        using (var ins = new SqlCommand(
                            "INSERT INTO ORDER_DETAILS (OrderID, ProductID, Quantity, Subtotal) VALUES (@o, @p, @q, @s)", con, tx))
                        {
                            ins.Parameters.AddWithValue("@o", orderId);
                            ins.Parameters.AddWithValue("@p", pid);
                            ins.Parameters.AddWithValue("@q", qty);
                            ins.Parameters.AddWithValue("@s", sub);
                            ins.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
        catch (Exception ex)
        {
            Theme.Error(ex);
            LoadProducts();
            return;
        }

        Theme.Info("Order #" + orderId + " saved.\nTotal: " + Theme.Money(total));
        cart.Rows.Clear();
        RefreshTotal();
        LoadProducts();
    }
}

// ============================================================ ORDER HISTORY
public class OrdersPage : UserControl, IPage
{
    private readonly DataGridView gridOrders = new DataGridView();
    private readonly DataGridView gridDetails = new DataGridView();
    private readonly DateTimePicker dtFrom = new DateTimePicker();
    private readonly DateTimePicker dtTo = new DateTimePicker();
    private readonly Label lblSummary = new Label();

    public OrdersPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.White;
        Font = Theme.Base;

        var bar = new Panel { Dock = DockStyle.Top, Height = 50 };
        var l1 = Theme.MakeLabel("From", false, 10F, Theme.Gray); l1.Location = new Point(0, 14);
        dtFrom.Format = DateTimePickerFormat.Short; dtFrom.Left = 44; dtFrom.Top = 10; dtFrom.Width = 120;
        var l2 = Theme.MakeLabel("To", false, 10F, Theme.Gray); l2.Location = new Point(180, 14);
        dtTo.Format = DateTimePickerFormat.Short; dtTo.Left = 206; dtTo.Top = 10; dtTo.Width = 120;
        var btn = Theme.MakeButton("Filter", true, 100, 34); btn.Left = 344; btn.Top = 7;
        btn.Click += (s, e) => LoadOrders();
        lblSummary.AutoSize = true; lblSummary.Left = 470; lblSummary.Top = 14;
        lblSummary.Font = Theme.Bold; lblSummary.ForeColor = Theme.Black;
        bar.Controls.Add(l1); bar.Controls.Add(dtFrom); bar.Controls.Add(l2); bar.Controls.Add(dtTo);
        bar.Controls.Add(btn); bar.Controls.Add(lblSummary);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));

        Theme.StyleGrid(gridOrders);
        gridOrders.Dock = DockStyle.Fill;
        gridOrders.SelectionChanged += (s, e) => LoadDetails();

        var bottom = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        var title = Theme.MakeLabel("Order Items", true, 11F, Theme.Black);
        var titlePanel = new Panel { Dock = DockStyle.Top, Height = 30 };
        titlePanel.Controls.Add(title);
        Theme.StyleGrid(gridDetails);
        gridDetails.Dock = DockStyle.Fill;
        bottom.Controls.Add(gridDetails);
        bottom.Controls.Add(titlePanel);

        layout.Controls.Add(gridOrders, 0, 0);
        layout.Controls.Add(bottom, 0, 1);

        Controls.Add(layout);
        Controls.Add(bar);
    }

    public void Reload()
    {
        dtFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        dtTo.Value = DateTime.Today;
        LoadOrders();
    }

    private void LoadOrders()
    {
        var dt = Db.Query(@"SELECT o.OrderID AS [Order No], o.OrderDate AS [Date], u.FullName AS Cashier, o.TotalAmount AS Total
                            FROM ORDERS o INNER JOIN USERS u ON u.UserID = o.UserID
                            WHERE o.OrderDate >= @f AND o.OrderDate < @t
                            ORDER BY o.OrderID DESC",
                            Db.P("@f", dtFrom.Value.Date), Db.P("@t", dtTo.Value.Date.AddDays(1)));
        gridOrders.DataSource = dt;
        gridOrders.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd  HH:mm";
        Theme.Money(gridOrders, "Total");
        decimal sum = 0;
        foreach (DataRow r in dt.Rows) sum += (decimal)r["Total"];
        lblSummary.Text = dt.Rows.Count + " order(s)   |   Sales: " + Theme.Money(sum);
        LoadDetails();
    }

    private void LoadDetails()
    {
        if (gridOrders.SelectedRows.Count == 0 || !(gridOrders.SelectedRows[0].DataBoundItem is DataRowView drv))
        {
            gridDetails.DataSource = null;
            return;
        }
        int id = (int)drv.Row["Order No"];
        var dt = Db.Query(@"SELECT p.ProductName AS Product, od.Quantity AS Qty, od.Subtotal
                            FROM ORDER_DETAILS od INNER JOIN PRODUCTS p ON p.ProductID = od.ProductID
                            WHERE od.OrderID = @id ORDER BY od.OrderDetailID",
                            Db.P("@id", id));
        gridDetails.DataSource = dt;
        Theme.Money(gridDetails, "Subtotal");
        gridDetails.Columns["Qty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }
}
