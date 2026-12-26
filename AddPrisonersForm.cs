using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace prison_systm
{
    public partial class AddPrisonerForm : Form
    {
        private string prisonerId = null;
        private bool isUpdate = false;
        public AddPrisonerForm()
        {
            InitializeComponent();
            inpStartDate.MaxDate = DateTime.Today;
        }
        public AddPrisonerForm(string id)
        {
            InitializeComponent();
            prisonerId = id;
            isUpdate = true;
        }
        private void AddPrisonerForm_Load(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            inpStartDate.Value = DateTime.Today;

            if (isUpdate)
            {
                
                lblTitle.Text = "Edit Prisoner";

                try
                {
                    using (SqlConnection conn = Database.GetConnection())
                    {
                        string query = "SELECT * FROM Prisoners WHERE Id=@Id";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", prisonerId);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    inpName.Text = reader["Name"].ToString();
                                    inpBirth.Value = Convert.ToDateTime(reader["Birth"]);
                                    inpCrime.Text = reader["CrimeType"].ToString();

                                    years.Value = Convert.ToDecimal(reader["years"]);
                                    months.Value = Convert.ToDecimal(reader["months"]);
                                    days.Value = Convert.ToDecimal(reader["days"]);

                                    inpStartDate.Value =
                                        Convert.ToDateTime(reader["StartDate"]);
                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading prisoner: " + ex.Message);
                }
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(inpName.Text))
            {
                errorProvider1.SetError(inpName, "Enter prisoner name");
                inpName.Focus();
                return;
            }

            DateTime Birth = inpBirth.Value.Date;
            if (Birth < DateTime.Today.AddYears(-100) || Birth > DateTime.Today.AddYears(-10))
            {
                errorProvider1.SetError(inpBirth, "Invalid birth date.");
                inpBirth.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(inpCrime.Text))
            {
                errorProvider1.SetError(inpCrime, "Enter crime type");
                inpCrime.Focus();
                return;
            }

            int y = Convert.ToInt32(years.Value);
            int m = Convert.ToInt32(months.Value);
            int d = Convert.ToInt32(days.Value);
            if (y == 0 && m == 0 && d == 0)
            {
                errorProvider1.SetError(days, "Duration cannot be 0/0/0");

                days.Focus();
                return;
            }


            try
            {
                string sql;

                if (isUpdate)
                {
                    sql =
                    "UPDATE Prisoners SET " +
                    "Name=@Name," +
                    "Birth=@Birth," +
                    "CrimeType=@CrimeType," +
                    "years=@years," +
                    "months=@months," +
                    "days=@days," +
                    "StartDate=@StartDate " +
                    "WHERE Id=@Id";
                }
                else
                {
                    sql =
                    "INSERT INTO Prisoners (Name,Birth,CrimeType,years,months,days,StartDate) VALUES " +
                    "(@Name,@Birth,@CrimeType,@years,@months,@days,@StartDate)";
                }

                using (SqlConnection con = Database.GetConnection())
                {
                    if (con == null) return;
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", inpName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Birth", Birth);
                        cmd.Parameters.AddWithValue("@CrimeType", inpCrime.Text.Trim());
                        cmd.Parameters.AddWithValue("@StartDate", inpStartDate.Value.Date);
                        cmd.Parameters.AddWithValue("@years", y);
                        cmd.Parameters.AddWithValue("@months", m);
                        cmd.Parameters.AddWithValue("@days", d);
                        if (isUpdate)
                        {
                            cmd.Parameters.AddWithValue("@Id", prisonerId);
                        }
                        cmd.ExecuteNonQuery();  
                    }
                }

                    MessageBox.Show(
                        isUpdate ? "Prisoner Updated Successfully" : "Prisoner Added Successfully",  
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}