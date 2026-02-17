using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Pharmacy_Management_System
{
    public partial class EmployeeAdd : Form
    {
        db newdb = new db();

        public EmployeeAdd()
        {
            InitializeComponent();
            GenerateEmployeeID();
            txtID.ReadOnly = true;
            load_products();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Dashboard Dashboard = new Dashboard();
            Dashboard.Show();
        }
        private void GenerateEmployeeID()
        {
            try
            {
                string query = "SELECT MAX(CAST(EId AS INT)) FROM user_data";
                DataTable dt = newdb.readAll(query);

                int nextId = 1;
                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    nextId = Convert.ToInt32(dt.Rows[0][0]) + 1;
                }

                txtID.Text = nextId.ToString("D3");
            }
            catch
            {
                txtID.Text = "001";
            }
        }
        private bool ValidatePassword(string password)
        {
            if (password.Length != 5)
            {
                MessageBox.Show("Password must be 5 characters (1 letter + 4 digits)\nExample: A1234", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!char.IsLetter(password[0]))
            {
                MessageBox.Show("Password must start with a letter\nExample: A1234", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            for (int i = 1; i < password.Length; i++)
            {
                if (!char.IsDigit(password[i]))
                {
                    MessageBox.Show("Password must have 4 digits after the letter\nExample: A1234", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }
        private bool ValidatePhoneNumber(string number)
        {
            if (number.Length != 11)
            {
                MessageBox.Show("Phone number must be 11 digits\nExample: 01712345678", "Invalid Phone Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (number[0] != '0' || number[1] != '1')
            {
                MessageBox.Show("Phone number must start with 01\nExample: 01712345678", "Invalid Phone Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            for (int i = 0; i < number.Length; i++)
            {
                if (!char.IsDigit(number[i]))
                {
                    MessageBox.Show("Phone number must contain only digits\nExample: 01712345678", "Invalid Phone Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }
        private bool ValidateEmail(string email)
        {
            // Check if email is empty
            if (email == "")
            {
                MessageBox.Show("Email cannot be empty", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Check if email ends with @gmail.com
            if (!email.EndsWith("@gmail.com"))
            {
                MessageBox.Show("Email must end with @gmail.com\nExample: user@gmail.com", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Check if there is text before @gmail.com
            int atPosition = email.IndexOf('@');
            if (atPosition <= 0)
            {
                MessageBox.Show("Email must have a username before @gmail.com\nExample: user@gmail.com", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // Save button - Add new employee
        private void btnSave_Click(object sender, EventArgs e)
        {
            string EId = txtID.Text;
            string Ename = txtName.Text;
            string Enumber = txtNumber.Text;
            string Epassword = txtPassword.Text;
            string Eemail = txtEmail.Text;
            string Erole = cmbTitel.Text;

            // Check if all fields are filled
            if (txtID.Text == "" || txtName.Text == "" || txtNumber.Text == "" || txtEmail.Text == "" || cmbTitel.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please fill all the fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate password
            if (!ValidatePassword(Epassword))
            {
                return;
            }

            // Validate phone number
            if (!ValidatePhoneNumber(Enumber))
            {
                return;
            }

            // Validate email
            if (!ValidateEmail(Eemail))
            {
                return;
            }

            // Insert into database
            string query = "INSERT INTO user_data (EId, Ename, Enumber, Epassword, Eemail, Erole) VALUES ('" + EId + "','" + Ename + "','" + Enumber + "','" + Epassword + "', '" + Eemail + "','" + Erole + "')";

            int result = newdb.write(query);

            if (result > 0)
            {
                MessageBox.Show("Staff added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                GenerateEmployeeID();
                load_products();
            }
            else
            {
                MessageBox.Show("Failed to add staff. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clear all input fields
        private void ClearFields()
        {
            txtName.Clear();
            txtNumber.Clear();
            txtPassword.Clear();
            txtEmail.Clear();
            cmbTitel.SelectedIndex = -1;
        }

        // Load all employees into the grid
        private void load_products()
        {
            DataTable dt = newdb.readAll("SELECT * FROM user_data");
            if (dt != null && dt.Rows.Count > 0)
            {
                dgvAdd.AutoGenerateColumns = true;
                dgvAdd.DataSource = dt;
                dgvAdd.Columns[0].HeaderText = "Id";
                dgvAdd.Columns[1].HeaderText = "Name";
                dgvAdd.Columns[2].HeaderText = "Number";
                dgvAdd.Columns[3].HeaderText = "Password";
                dgvAdd.Columns[4].HeaderText = "Email";
                dgvAdd.Columns[5].HeaderText = "Role";
            }
        }

        // Click on grid row to load data
        private void dgvAdd_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAdd.Rows[e.RowIndex];
                txtID.Text = row.Cells[0].Value.ToString();
                txtName.Text = row.Cells[1].Value.ToString();
                txtNumber.Text = row.Cells[2].Value.ToString();
                txtPassword.Text = row.Cells[3].Value.ToString();
                txtEmail.Text = row.Cells[4].Value.ToString();
                cmbTitel.Text = row.Cells[5].Value.ToString();
            }
        }

        // Delete button - Remove employee
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string EId = txtID.Text;

            // Check if ID is entered
            if (EId == "")
            {
                MessageBox.Show("Please enter an Employee ID to delete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Delete from database
            string query = "DELETE FROM user_data WHERE EId = '" + EId + "'";
            int deleteResult = newdb.write(query);

            if (deleteResult > 0)
            {
                MessageBox.Show("Employee deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                GenerateEmployeeID();
                load_products();
            }
            else
            {
                MessageBox.Show("Employee not found or failed to delete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            string EId = txtID.Text;

            if (string.IsNullOrWhiteSpace(EId))
            {
                // If no ID is entered, just refresh the grid
                load_products();
                MessageBox.Show("Employee list refreshed", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string query = "SELECT * FROM user_data WHERE EId = '" + EId + "'";
            DataTable dt = newdb.readAll(query);

            if (dt != null && dt.Rows.Count > 0)
            {
                load_products();
                MessageBox.Show("Employee found and loaded", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Employee not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Search button - Find employee by ID
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchId = txtSearch.Text;

            // Check if search field is empty
            if (searchId == "")
            {
                MessageBox.Show("Please enter an Employee ID to search", "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSearch.Focus();
                return;
            }

            // Search in database
            string query = "SELECT * FROM user_data WHERE EId = '" + searchId + "'";
            DataTable dt = newdb.readAll(query);

            // If employee found
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtID.Text = row["EId"].ToString();
                txtName.Text = row["Ename"].ToString();
                txtNumber.Text = row["Enumber"].ToString();
                txtPassword.Text = row["Epassword"].ToString();
                txtEmail.Text = row["Eemail"].ToString();
                cmbTitel.Text = row["Erole"].ToString();

                MessageBox.Show("Employee found and loaded successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Employee with ID '" + searchId + "' not found", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSearch.Clear();
                txtSearch.Focus();
            }
        }

        // Edit button - Update employee information
        private void btnEdit_Click(object sender, EventArgs e)
        {
            string EId = txtID.Text;
            string Ename = txtName.Text;
            string Enumber = txtNumber.Text;
            string Epassword = txtPassword.Text;
            string Eemail = txtEmail.Text;
            string Erole = cmbTitel.Text;

            // Check if ID exists
            if (EId == "")
            {
                MessageBox.Show("Please search for an employee first before editing", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check if all fields are filled
            if (txtName.Text == "" || txtNumber.Text == "" || txtEmail.Text == "" || cmbTitel.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please fill all the fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate password
            if (!ValidatePassword(Epassword))
            {
                return;
            }

            // Validate phone number
            if (!ValidatePhoneNumber(Enumber))
            {
                return;
            }

            // Validate email
            if (!ValidateEmail(Eemail))
            {
                return;
            }

            // Update in database
            string query = "UPDATE user_data SET Ename = '" + Ename + "', Enumber = '" + Enumber + "', Epassword = '" + Epassword + "', Eemail = '" + Eemail + "', Erole = '" + Erole + "' WHERE EId = '" + EId + "'";

            int result = newdb.write(query);

            if (result > 0)
            {
                MessageBox.Show("Employee data updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load_products();
                ClearFields();
                GenerateEmployeeID();
            }
            else
            {
                MessageBox.Show("Failed to update employee. Employee ID may not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}