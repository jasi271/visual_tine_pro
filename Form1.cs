using System.Data;
using Microsoft.Data.SqlClient;

namespace Project_Tine
{
    public partial class Form1 : Form
    {
        // ── Connection string (uses Windows Authentication) ──
        // Change ".\SQLEXPRESS" to your SQL Server instance name if different
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=ProductsDB;Integrated Security=True;TrustServerCertificate=True";

        private SqlDataAdapter? dataAdapter;
        private DataSet? dataSet;

        public Form1()
        {
            InitializeComponent();
        }

        // ====================================================
        // Part (c): Load Products into DataGridView using DataSet
        // ====================================================
        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT ProductID, ProductName, Price, Quantity FROM Products";
                    dataAdapter = new SqlDataAdapter(query, conn);
                    dataSet = new DataSet();
                    dataAdapter.Fill(dataSet, "Products");

                    dgvProducts.DataSource = dataSet.Tables["Products"];

                    int count = dataSet.Tables["Products"]?.Rows.Count ?? 0;
                    txtOutput.Text = $"  ✓ Loaded {count} record(s) successfully.";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================================================
        // Part (c)(i): INSERT with parameterized query
        // ====================================================
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO Products (ProductName, Price, Quantity)
                                     VALUES (@ProductName, @Price, @Quantity)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Parameterized query prevents SQL injection
                        cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                        cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));

                        int rowsAffected = cmd.ExecuteNonQuery();
                        txtOutput.Text = $"  ✓ {rowsAffected} record inserted successfully.";
                    }
                }

                ClearFields();
                btnLoad_Click(sender, e);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Error during INSERT: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for Price and Quantity.",
                    "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================================================
        // Part (c)(i): UPDATE with parameterized query
        // ====================================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblProductID.Text))
            {
                MessageBox.Show("Please select a product from the grid first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"UPDATE Products
                                     SET ProductName = @ProductName,
                                         Price       = @Price,
                                         Quantity    = @Quantity
                                     WHERE ProductID  = @ProductID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                        cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));
                        cmd.Parameters.AddWithValue("@ProductID", int.Parse(lblProductID.Text));

                        int rowsAffected = cmd.ExecuteNonQuery();
                        txtOutput.Text = $"  ✓ {rowsAffected} record updated successfully.";
                    }
                }

                ClearFields();
                btnLoad_Click(sender, e);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Error during UPDATE: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for Price and Quantity.",
                    "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================================================
        // Part (c)(i): DELETE with parameterized query
        // ====================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblProductID.Text))
            {
                MessageBox.Show("Please select a product from the grid first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this product?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "DELETE FROM Products WHERE ProductID = @ProductID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", int.Parse(lblProductID.Text));

                        int rowsAffected = cmd.ExecuteNonQuery();
                        txtOutput.Text = $"  ✓ {rowsAffected} record deleted successfully.";
                    }
                }

                ClearFields();
                btnLoad_Click(sender, e);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Error during DELETE: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================================================
        // Part (c)(ii): LINQ query — products with Price > 100,
        //               display count and average price
        // ====================================================
        private void btnLinq_Click(object sender, EventArgs e)
        {
            if (dataSet == null || !dataSet.Tables.Contains("Products") ||
                dataSet.Tables["Products"]?.Rows.Count == 0)
            {
                MessageBox.Show("Please load data first by clicking 'Load Data'.",
                    "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Convert DataTable rows to an enumerable for LINQ
                var products = dataSet.Tables["Products"]!.AsEnumerable();

                // LINQ query: retrieve products with Price > 100
                var expensiveProducts = from row in products
                                        where row.Field<decimal>("Price") > 100
                                        select new
                                        {
                                            ID       = row.Field<int>("ProductID"),
                                            Name     = row.Field<string>("ProductName"),
                                            Price    = row.Field<decimal>("Price"),
                                            Quantity = row.Field<int>("Quantity")
                                        };

                // Count and Average using LINQ aggregate methods
                int count = expensiveProducts.Count();
                decimal avgPrice = expensiveProducts.Average(p => p.Price);

                // Build output string
                string result = "═ LINQ ═  Products with Price > 100  │  ";

                foreach (var p in expensiveProducts)
                {
                    result += $"{p.Name} ({p.Price:C})  ";
                }

                result += $"│  Count: {count}  │  Avg Price: {avgPrice:C}";

                txtOutput.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("LINQ Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Row click → populate text fields for Update / Delete ──
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                lblProductID.Text   = row.Cells["ProductID"].Value?.ToString() ?? "";
                txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? "";
                txtPrice.Text       = row.Cells["Price"].Value?.ToString() ?? "";
                txtQuantity.Text    = row.Cells["Quantity"].Value?.ToString() ?? "";
            }
        }

        // ── Clear input fields ──
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtProductName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            lblProductID.Text = "";
            txtOutput.Clear();
        }

        // ── Input validation helper ──
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product Name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(txtPrice.Text, out _))
            {
                MessageBox.Show("Please enter a valid Price.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtQuantity.Text, out _))
            {
                MessageBox.Show("Please enter a valid Quantity.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
