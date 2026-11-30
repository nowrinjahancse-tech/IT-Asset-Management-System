
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace IT_Asset_Management_System
{
    public partial class ITAssetManagementSystem : Form
    {
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=ITAssetManagementDB;Integrated Security=True;TrustServerCertificate=True;";

        public ITAssetManagementSystem()
        {
            InitializeComponent();

            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;

            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCategory.Items.Clear();

            cmbCategory.Items.AddRange(new string[]
            {
                "Laptop",
                "Desktop PC",
                "Monitor",
                "Printer",
                "Networking Device",
                "Storage Device",
                "Accessories",
                "Other"
            });

            cmbStatus.Items.Clear();

            cmbStatus.Items.AddRange(new string[]
            {
                "Available",
                "Assigned",
                "Under Maintenance",
                "Retired",
                "Lost"
            });

            cmbCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbStatus.DropDownStyle =
                ComboBoxStyle.DropDownList;

            msktxtPurchaseDate.Mask = "00/00/0000";
            msktxtPurchaseDate.PromptChar = '_';

            dgvITAssetManagementSystem.ReadOnly = true;

            dgvITAssetManagementSystem.AllowUserToAddRows = false;

            dgvITAssetManagementSystem.AllowUserToDeleteRows = false;

            dgvITAssetManagementSystem.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvITAssetManagementSystem.MultiSelect = false;

            dgvITAssetManagementSystem.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvITAssetManagementSystem.RowHeadersVisible = false;

            dgvITAssetManagementSystem.AutoGenerateColumns = true;

            try
            {
                LoadAssetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Connection Failed!\n" + ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadAssetData()
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query =
                    "SELECT * FROM Assets ORDER BY AssetID";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvITAssetManagementSystem.DataSource = dt;
                }
            }

            if (dgvITAssetManagementSystem.Columns.Contains("PurchaseDate"))
            {
                dgvITAssetManagementSystem
                    .Columns["PurchaseDate"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvITAssetManagementSystem.Columns.Contains("Price"))
            {
                dgvITAssetManagementSystem
                    .Columns["Price"]
                    .DefaultCellStyle.Format = "N2";
            }

            dgvITAssetManagementSystem.ClearSelection();
        }

        private bool ValidateInputs(
            out int assetID,
            out DateTime purchaseDate,
            out decimal price)
        {
            assetID = 0;
            purchaseDate = DateTime.MinValue;
            price = 0;

            if (!int.TryParse(txtAssetID.Text.Trim(), out assetID)
                || assetID <= 0)
            {
                MessageBox.Show("Enter a valid Asset ID.");
                txtAssetID.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAssetName.Text))
            {
                MessageBox.Show("Please enter Asset Name.");
                txtAssetName.Focus();
                return false;
            }

            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Category.");
                cmbCategory.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtBrand.Text))
            {
                MessageBox.Show("Please enter Brand.");
                txtBrand.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Please enter Model.");
                txtModel.Focus();
                return false;
            }

            if (!msktxtPurchaseDate.MaskCompleted ||
                !DateTime.TryParseExact(
                    msktxtPurchaseDate.Text,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out purchaseDate))
            {
                MessageBox.Show(
                    "Enter a valid Purchase Date (DD/MM/YYYY).");

                msktxtPurchaseDate.Focus();
                return false;
            }

            if (purchaseDate.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "Purchase Date cannot be in the future.");

                msktxtPurchaseDate.Focus();
                return false;
            }

            if (!decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out price) || price < 0)
            {
                MessageBox.Show("Enter a valid Price.");
                txtPrice.Focus();
                return false;
            }

            if (cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Status.");
                cmbStatus.Focus();
                return false;
            }

            return true;
        }

        private void AddAssetParameters(
            SqlCommand cmd,
            int assetID,
            DateTime purchaseDate,
            decimal price)
        {
            cmd.Parameters.Add("@AssetID", SqlDbType.Int).Value =
                assetID;

            cmd.Parameters.Add("@AssetName", SqlDbType.NVarChar, 100).Value =
                txtAssetName.Text.Trim();

            cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value =
                cmbCategory.Text;

            cmd.Parameters.Add("@Brand", SqlDbType.NVarChar, 50).Value =
                txtBrand.Text.Trim();

            cmd.Parameters.Add("@Model", SqlDbType.NVarChar, 50).Value =
                txtModel.Text.Trim();

            cmd.Parameters.Add("@PurchaseDate", SqlDbType.Date).Value =
                purchaseDate.Date;

            SqlParameter priceParameter =
                cmd.Parameters.Add("@Price", SqlDbType.Decimal);

            priceParameter.Precision = 12;
            priceParameter.Scale = 2;
            priceParameter.Value = price;

            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value =
                cmbStatus.Text;
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            int assetID;
            DateTime purchaseDate;
            decimal price;

            if (!ValidateInputs(
                out assetID,
                out purchaseDate,
                out price))
            {
                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                        INSERT INTO Assets
                        (
                            AssetID,
                            AssetName,
                            Category,
                            Brand,
                            Model,
                            PurchaseDate,
                            Price,
                            Status
                        )
                        VALUES
                        (
                            @AssetID,
                            @AssetName,
                            @Category,
                            @Brand,
                            @Model,
                            @PurchaseDate,
                            @Price,
                            @Status
                        )";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        AddAssetParameters(
                            cmd, assetID, purchaseDate, price);

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Asset Added Successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadAssetData();

                ClearFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "This Asset ID Already Exists!");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvITAssetManagementSystem_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvITAssetManagementSystem.Rows[e.RowIndex];

            txtAssetID.Text =
                Convert.ToString(row.Cells["AssetID"].Value);

            txtAssetName.Text =
                Convert.ToString(row.Cells["AssetName"].Value);

            cmbCategory.SelectedIndex =
                cmbCategory.FindStringExact(
                    Convert.ToString(row.Cells["Category"].Value));

            txtBrand.Text =
                Convert.ToString(row.Cells["Brand"].Value);

            txtModel.Text =
                Convert.ToString(row.Cells["Model"].Value);

            if (row.Cells["PurchaseDate"].Value != DBNull.Value)
            {
                DateTime date = Convert.ToDateTime(
                    row.Cells["PurchaseDate"].Value);

                msktxtPurchaseDate.Text =
                    date.ToString("dd/MM/yyyy");
            }

            if (row.Cells["Price"].Value != DBNull.Value)
            {
                decimal price = Convert.ToDecimal(
                    row.Cells["Price"].Value);

                txtPrice.Text =
                    price.ToString(
                        "0.00",
                        CultureInfo.InvariantCulture);
            }

            cmbStatus.SelectedIndex =
                cmbStatus.FindStringExact(
                    Convert.ToString(row.Cells["Status"].Value));
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int assetID;
            DateTime purchaseDate;
            decimal price;

            if (!ValidateInputs(
                out assetID,
                out purchaseDate,
                out price))
            {
                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                        UPDATE Assets
                        SET
                            AssetName = @AssetName,
                            Category = @Category,
                            Brand = @Brand,
                            Model = @Model,
                            PurchaseDate = @PurchaseDate,
                            Price = @Price,
                            Status = @Status
                        WHERE AssetID = @AssetID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        AddAssetParameters(
                            cmd, assetID, purchaseDate, price);

                        con.Open();

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show(
                                "Asset Updated Successfully!");

                            LoadAssetData();

                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Asset ID Not Found!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvITAssetManagementSystem.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an Asset from DataGridView.");

                return;
            }

            int assetID = Convert.ToInt32(
                dgvITAssetManagementSystem.SelectedRows[0]
                .Cells["AssetID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this Asset?",
                "Delete Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        "DELETE FROM Assets WHERE AssetID = @AssetID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "@AssetID", SqlDbType.Int).Value = assetID;

                        con.Open();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show(
                                "Asset Deleted Successfully!");

                            LoadAssetData();

                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Asset Not Found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadAssetData();
                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT *
                        FROM Assets
                        WHERE CAST(AssetID AS NVARCHAR(20)) LIKE @Search
                           OR AssetName LIKE @Search
                        ORDER BY AssetID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "@Search", SqlDbType.NVarChar, 120)
                            .Value = "%" + keyword + "%";

                        using (SqlDataAdapter da =
                            new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();

                            da.Fill(dt);

                            dgvITAssetManagementSystem.DataSource = dt;
                        }
                    }
                }

                if (dgvITAssetManagementSystem.Rows.Count == 0)
                {
                    MessageBox.Show("No Asset Found.");
                }

                dgvITAssetManagementSystem.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();

            LoadAssetData();
        }

        private void ClearFields()
        {
            txtAssetID.Clear();
            txtAssetName.Clear();
            txtBrand.Clear();
            txtModel.Clear();
            msktxtPurchaseDate.Clear();
            txtPrice.Clear();
            txtSearch.Clear();

            cmbCategory.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;

            dgvITAssetManagementSystem.ClearSelection();

            txtAssetID.Focus();
        }
    }
}
