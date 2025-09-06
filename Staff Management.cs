using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TechTopiaM2
{
    public partial class Manage_Staff : Form
    {
        public DateTime startdate { get; set; }
        private Dictionary<String, Boolean> validIputs;

        public Manage_Staff()
        {
            InitializeComponent();
            validIputs = new Dictionary<String, bool>();

            ToolTip toolTip = new ToolTip();

            // Set tooltip for a specific control
            toolTip.SetToolTip(txtaddpsswrd, "Enter the password (min. 4 characters)");
        }

        private void fillTextBoxErrors()
        {
            validIputs.Add("Name", false);
            validIputs.Add("Surname", false);
            validIputs.Add("Email", false);
            validIputs.Add("Contact", false);
            validIputs.Add("ID", false);
            //validIputs.Add("Diet", false);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            taEMPLOYEE.FillBySurname(dsTables1.Employee, txtSearch.Text);
        }

        private void btnAddStaff_Click(object sender, EventArgs e)
        {
          
            {
                DateTime startdate = dateTimePicker1.Value;
                List<string> errors = new List<string>();

                string role = txtrole.SelectedItem?.ToString(); // Use ComboBox selected item

                // Validate required text fields
                if (string.IsNullOrWhiteSpace(txtfirstname.Text)&& !IsTextOnly(txtfirstname.Text))
                    errors.Add("First name is required.");

                if (string.IsNullOrWhiteSpace(txtlastname.Text)&& !IsTextOnly(txtlastname.Text))
                    errors.Add("Last name is required.");

                if (string.IsNullOrWhiteSpace(txtIDno.Text) /*|| !IsValidID(txtIDno.Text)*/)
                    errors.Add("Valid ID number is required.");

                if (string.IsNullOrWhiteSpace(role))
                    errors.Add("Role is required.");

                if (string.IsNullOrWhiteSpace(txtemail.Text) || !IsValidEmail(txtemail.Text))
                    errors.Add("Valid email is required.");

                if (string.IsNullOrWhiteSpace(txtcontactno.Text) || !IsValidSouthAfricanCell(txtcontactno.Text))
                    errors.Add("Valid contact number is required.");

                if  ((role == "Cashier" || role == "Manager")&&(txtaddpsswrd.Text.Trim().Length < 4))
                    errors.Add("Password must be at least 3 characters long.");

                if (string.IsNullOrWhiteSpace(txtSalary.Text))
                    errors.Add("Salary is required.");
                else if (!decimal.TryParse(txtSalary.Text, out decimal salary) || salary < 0)
                    errors.Add("Salary must be a valid non-negative number.");

                
                

                // Password validation only for Cashier/Manager
                if ((role == "Cashier" || role == "Manager") && string.IsNullOrWhiteSpace(txtaddpsswrd.Text))
                    errors.Add("Password is required for " + role + ".");

                // Show errors if any
                if (errors.Count > 0)
                {
                    MessageBox.Show("Please fix the following errors:\n\n- " + string.Join("\n- ", errors),
                                    "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string idNumber = txtIDno.Text.Trim();
                var existingEmployee = dsTables1.Employee.FirstOrDefault(emp =>
                    emp.idNumber == idNumber);

                if (existingEmployee != null)
                {
                    if (existingEmployee.activeStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("This ID number already exists in the database with an ACTIVE status.\nCannot add duplicate active employee.",
                                        "Duplicate Active ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else if (existingEmployee.activeStatus.Equals("Inactive", StringComparison.OrdinalIgnoreCase))
                    {
                        DialogResult result = MessageBox.Show("This ID number exists in the database but with an INACTIVE status.\nDo you want to reactivate this employee?",
                                                    "Inactive Employee Found", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                        if (result == DialogResult.Yes)
                        {
                            // Reactivate the existing employee instead of creating a new one
                            taEMPLOYEE.UpdateQueryDeletEmp("Active", idNumber, existingEmployee.employeeID);
                            taEMPLOYEE.Fill(dsTables1.Employee);

                            MessageBox.Show($"Employee has been reactivated successfully.");
                            clearAll();
                        }
                        return;
                    }

               }
                
                
                    taEMPLOYEE.Insert(
                                      txtfirstname.Text.Trim(),
                                      txtlastname.Text.Trim(),
                                      txtIDno.Text.Trim(),
                                      role,
                                      txtemail.Text.Trim(),
                                      txtcontactno.Text.Trim(),
                                      startdate,
                                      Convert.ToDecimal(txtSalary.Text),
                                      txtaddpsswrd.Text.Trim(),
                                      txtStatus.Text.Trim()
                                  );

                    MessageBox.Show("New Employee has been Added");
                    taEMPLOYEE.Fill(dsTables1.Employee);
                    clearAll();
                


              

              
            }



        }
        private void clearAll()
        {
            txtaddpsswrd.Clear();
            txtcontactno.Clear();
            txtemail.Clear();
            txtfirstname.Clear();
            txtIDno.Clear();
            txtlastname.Clear();
        }

        private void Manage_Staff_Load_1(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'wstGrp31DataSet.Employee' table. You can move, or remove it, as needed.
            this.taEMPLOYEE.Fill(this.dsTables1.Employee);
            dateTimePicker1.MinDate = DateTime.Today;
            txtSalary.ReadOnly = true;
        }

        private void txtrole_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedrole = txtrole.SelectedItem.ToString();

            switch(selectedrole)
            {
                case "Manager":
                    txtSalary.Text = "17800";
                    txtaddpsswrd.Enabled = true;
                    break;
                case "Cashier":
                    txtSalary.Text = "7500";
                    txtaddpsswrd.Enabled = true;
                    break;
                case "Chef":
                    txtSalary.Text = "8500";
                    txtaddpsswrd.Enabled = false;
                    txtaddpsswrd.Clear();
                    break;
                default:
                    txtSalary.Text = "";
                    break;
            }
            
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
        //verify email
        private bool IsValidEmail(string email)
        {
            // Simple regex pattern for demonstration
            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);
        }
        //verify phone number
        private bool IsValidSouthAfricanCell(string number)
        {
            // South African cell numbers are 10 digits, starting with 0
            // Regex pattern covers all the given valid ranges
            string pattern = @"^0(?:
            60[1-2] |                 # TelkomSA 0601 - 0602
            60[3-5] |                 # MTN 0603 - 0605
            60[6-9] |                 # Vodacom 0606 - 0609
            61 |                      # Cell C 061
            62 |                      # Cell C 062
            630|631|632|633|634|635 | # MTN 0630-0635
            636|637 |                 # Vodacom 0636-0637
            640 |                     # MTN 0640
            641|642|643|644|645 |     # Cell C 0641-0645
            646|647|648|649 |         # Vodacom 0646-0649
            650|651|652|653|654 |     # Cell C 0650-0654
            655|656|657 |             # MTN 0655-0657
            658|659 |                 # TelkomSA 0658-0659
            66 |                      # Vodacom 066
            670|671|672 |             # TelkomSA 0670-0672
            673|674|675 |             # Vodacom 0673-0675
            676|677|678|679 |         # TelkomSA 0676-0679
            680|681|682|683|684|685 | # TelkomSA 0680-0685
            686|687|688|689 |         # MTN 0686-0689
            690 |                     # MTN 0690
            691|692|693|694|695|696|697|698|699 | # TelkomSA 0691-0699
            7\d{2} |                  # All 07xx ranges are valid
            810 |                     # MTN 0810
            811|812|813|814|815 |     # TelkomSA 0811-0815
            816 |                     # Rain 0816
            817 |                     # TelkomSA 0817
            818 |                     # Vodacom 0818
            819 |                     # TelkomSA 0819
            82 |                      # Vodacom 082
            83                        # MTN 083
        )\d{6}$";

            return Regex.IsMatch(number, pattern, RegexOptions.IgnorePatternWhitespace);
        }
        //verify name and surname
        public bool IsTextOnly(string input)
        {
            // Check each character
            foreach (char c in input)
            {
                if (!char.IsLetter(c) && c != ' ')
                    return false;
            }
            return true;
        }
        private bool IsValidName(string input)
        {
            
            return Regex.IsMatch(input, @"^[A-Za-z\s\-]{2,}$");
        }
        
        private bool IsNaturalNumber(string input)
        {
            
            return Regex.IsMatch(input, @"^[1-9]\d*$");
        }
        private bool IsValidID(string idNumber)
        {
            
            if (string.IsNullOrWhiteSpace(idNumber) || idNumber.Length != 13 || !idNumber.All(char.IsDigit))
                return false;

          
            string dobPart = idNumber.Substring(0, 6);
            if (!DateTime.TryParseExact(dobPart, "yyMMdd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime dob))
                return false;

            
            int citizenship = int.Parse(idNumber[10].ToString());
            if (citizenship != 0 && citizenship != 1)
                return false;

            
            int checkDigit = int.Parse(idNumber[12].ToString());
            int calculatedCheckDigit = CalculateLuhn(idNumber.Substring(0, 12));

            return checkDigit == calculatedCheckDigit;
        }

       
        private int CalculateLuhn(string number)
        {
            int sum = 0;
            bool alternate = false;

            for (int i = number.Length - 1; i >= 0; i--)
            {
                int n = int.Parse(number[i].ToString());
                if (alternate)
                {
                    n *= 2;
                    if (n > 9) n -= 9;
                }
                sum += n;
                alternate = !alternate;
            }

            return (10 - (sum % 10)) % 10;
        }


        private void txtemail_TextChanged(object sender, EventArgs e)
        {
            if (IsValidEmail(txtemail.Text))
            {
                txtemail.ForeColor = Color.Black;
                validIputs["Email"] = true;
            }
            else
            {
                txtemail.ForeColor = Color.Red;
                validIputs["Email"] = false;
            }
        }

        private void txtcontactno_TextChanged(object sender, EventArgs e)
        {
            

            if (IsValidSouthAfricanCell(txtcontactno.Text))
            {
                txtcontactno.ForeColor = Color.Black;
               validIputs["Contact"] = true;
            }
            else
            {
                txtcontactno.ForeColor = Color.Red;
               validIputs["Contact"] = false;
            }
        }

        private void txtIDno_TextChanged(object sender, EventArgs e)
        {
            if (IsValidID(txtIDno.Text))
            {
                txtIDno.ForeColor = Color.Black;
                validIputs["ID"] = true;
            }
            else
            {
                txtIDno.ForeColor = Color.Red;
                validIputs["ID"] = false;
            }
        }

        private void txtfirstname_TextChanged(object sender, EventArgs e)
        {
            if (IsValidName(txtfirstname.Text))
            {
                txtfirstname.ForeColor = Color.Black;
                validIputs["Name"] = true;
            }
            else
            {
                txtfirstname.ForeColor = Color.Red;
                validIputs["Name"] = false;
            }
        }

        private void txtlastname_TextChanged(object sender, EventArgs e)
        {
            if (IsTextOnly(txtlastname.Text))
            {
                txtlastname.ForeColor = Color.Black;
                validIputs["Surname"] = true;
            }
            else
            {
                txtlastname.ForeColor = Color.Red;
                validIputs["Surname"] = false;
            }
        }

        private void txtaddpsswrd_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string idNumber = txtIDno.Text.Trim();

            int? employeeId = GetEmployeeIdIfActive(dataGridView1, idNumber);

            if (employeeId != null)
            {
                string status = "InActive"; 

               
                taEMPLOYEE.UpdateQueryDeletEmp(status, idNumber, employeeId.Value);
                taEMPLOYEE.Fill(dsTables1.Employee);

                MessageBox.Show($"Employee No longer Active");
                txtIDno.Clear();
            }
            else
            {
                MessageBox.Show("❌ ID not found or status is not Active.");
            }
        }

        private int? GetEmployeeIdIfActive(DataGridView dgv, string idNumber)
        {
            if (string.IsNullOrWhiteSpace(idNumber))
                return null;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[0].Value != null) 
                {
                    string rowID = row.Cells[3].Value.ToString();
                    string status = row.Cells[10].Value?.ToString(); 

                    if (rowID == idNumber && status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                    {
                       
                        if (int.TryParse(row.Cells[0].Value?.ToString(), out int employeeId))
                            return employeeId;
                    }
                }
            }
            return null;
        }

        private int? GetEmployeeIdIfIActive(DataGridView dgv, string idNumber)
        {
            if (string.IsNullOrWhiteSpace(idNumber))
                return null;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[0].Value != null)
                {
                    string rowID = row.Cells[3].Value.ToString();
                    string status = row.Cells[10].Value?.ToString();

                    if (rowID == idNumber && status.Equals("InActive", StringComparison.OrdinalIgnoreCase))
                    {

                        if (int.TryParse(row.Cells[0].Value?.ToString(), out int employeeIDNO))
                            return employeeIDNO;
                    }
                }
            }
            return null;
        }


    }
}
