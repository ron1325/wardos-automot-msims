using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MotorcycleSystem;

// ============================================================ CATEGORIES
public class CategoriesPage : UserControl, IPage
{
    private readonly DataGridView grid = new DataGridView();
    private readonly TextBox txtName = new TextBox();
    private int selectedId;

    public CategoriesPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.White;
        Font = Theme.Base;

        var editor = new Panel { Dock = DockStyle.Right, Width = 330, BackColor = Theme.Light };
        int y = 14;
        var title = Theme.MakeLabel("Category Details", true, 12F, Theme.Black);
        title.Location = new Point(16, y);
        editor.Controls.Add(title);
        y += 36;
        txtName.MaxLength = 50;
        Theme.AddField(editor, "Category name", txtName, ref y);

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
        var dt = Db.Query(@"SELECT c.CategoryID, c.CategoryName AS Category, COUNT(p.ProductID) AS Products
                            FROM CATEGORIES c LEFT JOIN PRODUCTS p ON p.CategoryID = c.CategoryID
                            GROUP BY c.CategoryID, c.CategoryName
                            ORDER BY c.CategoryName");
        grid.DataSource = dt;
        grid.Columns["CategoryID"].Visible = false;
        ClearForm();
    }

    private void ClearForm()
    {
        selectedId = 0;
        txtName.Clear();
        grid.ClearSelection();
    }

    private void FillForm()
    {
        if (grid.SelectedRows.Count == 0) return;
        if (!(grid.SelectedRows[0].DataBoundItem is DataRowView drv)) return;
        var row = drv.Row;
        selectedId = (int)row["CategoryID"];
        txtName.Text = (string)row["Category"];
    }

    private void Save(bool update)
    {
        string name = txtName.Text.Trim();
        if (update && selectedId == 0) { Theme.Warn("Select a category from the list first."); return; }
        if (name.Length == 0) { Theme.Warn("Category name is required."); txtName.Focus(); return; }
        try
        {
            if (update)
                Db.Exec("UPDATE CATEGORIES SET CategoryName = @n WHERE CategoryID = @id", Db.P("@n", name), Db.P("@id", selectedId));
            else
                Db.Exec("INSERT INTO CATEGORIES (CategoryName) VALUES (@n)", Db.P("@n", name));
            Reload();
        }
        catch (SqlException ex) when (Db.IsDuplicateError(ex))
        {
            Theme.Warn("A category with that name already exists.");
        }
        catch (Exception ex) { Theme.Error(ex); }
    }

    private void Delete()
    {
        if (selectedId == 0) { Theme.Warn("Select a category from the list first."); return; }
        if (!Theme.Confirm("Delete this category?")) return;
        try
        {
            Db.Exec("DELETE FROM CATEGORIES WHERE CategoryID = @id", Db.P("@id", selectedId));
            Reload();
        }
        catch (SqlException ex) when (Db.IsForeignKeyError(ex))
        {
            Theme.Warn("This category still has products and cannot be deleted.");
        }
        catch (Exception ex) { Theme.Error(ex); }
    }
}

// ============================================================ PRODUCTS
public class ProductsPage : UserControl, IPage
{
    private readonly DataGridView grid = new DataGridView();
    private readonly TextBox txtSearch = new TextBox();
    private readonly ComboBox cmbFilter = new ComboBox();
    private readonly ComboBox cmbCategory = new ComboBox();
    private readonly TextBox txtName = new TextBox();
    private readonly NumericUpDown numPrice = new NumericUpDown();
    private readonly NumericUpDown numStock = new NumericUpDown();
    private readonly Panel editor = new Panel();
    private readonly Label lblMode = new Label();
    private int selectedId;
    private bool loading;

    public ProductsPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.White;
        Font = Theme.Base;

        editor.Dock = DockStyle.Right;
        editor.Width = 330;
        editor.BackColor = Theme.Light;

        int y = 14;
        var title = Theme.MakeLabel("Product Details", true, 12F, Theme.Black);
        title.Location = new Point(16, y);
        editor.Controls.Add(title);
        y += 36;

        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        Theme.AddField(editor, "Category", cmbCategory, ref y);
        txtName.MaxLength = 100;
        Theme.AddField(editor, "Product name", txtName, ref y);
        numPrice.DecimalPlaces = 2;
        numPrice.Minimum = 0;
        numPrice.Maximum = 99999999;
        numPrice.ThousandsSeparator = true;
        Theme.AddField(editor, "Price (PHP)", numPrice, ref y);
        numStock.Minimum = 0;
        numStock.Maximum = 1000000;
        Theme.AddField(editor, "Stock quantity", numStock, ref y);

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

        lblMode.AutoSize = false;
        lblMode.Left = 16; lblMode.Top = y + 100; lblMode.Width = 298; lblMode.Height = 40;
        lblMode.ForeColor = Theme.Red;
        editor.Controls.Add(lblMode);

        var top = new Panel { Dock = DockStyle.Top, Height = 50 };
        txtSearch.PlaceholderText = "Search product...";
        txtSearch.Left = 0; txtSearch.Top = 8; txtSearch.Width = 300;
        cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilter.Left = 314; cmbFilter.Top = 8; cmbFilter.Width = 240;
        top.Controls.Add(txtSearch);
        top.Controls.Add(cmbFilter);
        txtSearch.TextChanged += (s, e) => { if (!loading) LoadGrid(); };
        cmbFilter.SelectedIndexChanged += (s, e) => { if (!loading) LoadGrid(); };

        Theme.StyleGrid(grid);
        grid.Dock = DockStyle.Fill;
        grid.SelectionChanged += (s, e) => FillForm();

        Controls.Add(grid);
        Controls.Add(top);
        Controls.Add(editor);
    }

    public void Reload()
    {
        editor.Enabled = Session.IsAdmin;
        lblMode.Text = Session.IsAdmin ? "" : "View only. An Admin account is required to add or edit products.";
        LoadCategories();
        LoadGrid();
    }

    private void LoadCategories()
    {
        int previous = cmbFilter.SelectedItem is ListItem li ? li.Id : 0;
        var dt = Db.Query("SELECT CategoryID, CategoryName FROM CATEGORIES ORDER BY CategoryName");
        var filter = new List<ListItem> { new ListItem(0, "All categories") };
        var edit = new List<ListItem>();
        foreach (DataRow r in dt.Rows)
        {
            int id = (int)r["CategoryID"];
            string name = (string)r["CategoryName"];
            filter.Add(new ListItem(id, name));
            edit.Add(new ListItem(id, name));
        }
        loading = true;
        cmbFilter.DataSource = filter;
        cmbCategory.DataSource = edit;
        for (int i = 0; i < filter.Count; i++)
            if (filter[i].Id == previous) cmbFilter.SelectedIndex = i;
        loading = false;
    }

    private void LoadGrid()
    {
        int cat = cmbFilter.SelectedItem is ListItem li ? li.Id : 0;
        var dt = Db.Query(@"SELECT p.ProductID, p.CategoryID, c.CategoryName AS Category, p.ProductName AS Product, p.Price, p.Stock
                            FROM PRODUCTS p INNER JOIN CATEGORIES c ON c.CategoryID = p.CategoryID
                            WHERE (@q = '' OR p.ProductName LIKE '%' + @q + '%')
                              AND (@cat = 0 OR p.CategoryID = @cat)
                            ORDER BY p.ProductName",
                            Db.P("@q", txtSearch.Text.Trim()), Db.P("@cat", cat));
        grid.DataSource = dt;
        grid.Columns["ProductID"].Visible = false;
        grid.Columns["CategoryID"].Visible = false;
        Theme.Money(grid, "Price");
        grid.Columns["Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        ClearForm();
    }

    private void ClearForm()
    {
        selectedId = 0;
        txtName.Clear();
        numPrice.Value = 0;
        numStock.Value = 0;
        grid.ClearSelection();
    }

    private void FillForm()
    {
        if (grid.SelectedRows.Count == 0) return;
        if (!(grid.SelectedRows[0].DataBoundItem is DataRowView drv)) return;
        var row = drv.Row;
        selectedId = (int)row["ProductID"];
        txtName.Text = (string)row["Product"];
        numPrice.Value = (decimal)row["Price"];
        numStock.Value = (int)row["Stock"];
        int catId = (int)row["CategoryID"];
        foreach (object o in cmbCategory.Items)
            if (o is ListItem item && item.Id == catId) cmbCategory.SelectedItem = o;
    }

    private void Save(bool update)
    {
        if (update && selectedId == 0) { Theme.Warn("Select a product from the list first."); return; }
        if (!(cmbCategory.SelectedItem is ListItem cat)) { Theme.Warn("Please add a category first."); return; }
        string name = txtName.Text.Trim();
        if (name.Length == 0) { Theme.Warn("Product name is required."); txtName.Focus(); return; }
        try
        {
            if (update)
                Db.Exec("UPDATE PRODUCTS SET CategoryID = @c, ProductName = @n, Price = @p, Stock = @s WHERE ProductID = @id",
                    Db.P("@c", cat.Id), Db.P("@n", name), Db.P("@p", numPrice.Value), Db.P("@s", (int)numStock.Value), Db.P("@id", selectedId));
            else
                Db.Exec("INSERT INTO PRODUCTS (CategoryID, ProductName, Price, Stock) VALUES (@c, @n, @p, @s)",
                    Db.P("@c", cat.Id), Db.P("@n", name), Db.P("@p", numPrice.Value), Db.P("@s", (int)numStock.Value));
            LoadGrid();
        }
        catch (Exception ex) { Theme.Error(ex); }
    }

    private void Delete()
    {
        if (selectedId == 0) { Theme.Warn("Select a product from the list first."); return; }
        if (!Theme.Confirm("Delete this product?")) return;
        try
        {
            Db.Exec("DELETE FROM PRODUCTS WHERE ProductID = @id", Db.P("@id", selectedId));
            LoadGrid();
        }
        catch (SqlException ex) when (Db.IsForeignKeyError(ex))
        {
            Theme.Warn("This product appears in past orders and cannot be deleted. Set its stock to 0 instead.");
        }
        catch (Exception ex) { Theme.Error(ex); }
    }
}
