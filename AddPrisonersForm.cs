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
            inpName.MaxLength = 100;
            inpCrime.MaxLength = 200;

            // keep the "sentence ends on" label up to date
            //years.ValueChanged += (s, ev) => UpdateEndPreview();
            //months.ValueChanged += (s, ev) => UpdateEndPreview();
            //days.ValueChanged += (s, ev) => UpdateEndPreview();
            //inpStartDate.ValueChanged += (s, ev) => UpdateEndPreview();
            //UpdateEndPreview();

            if (isUpdate)
            {
                Text = "Edit Prisoner";
                lblTitle.Text = "Edit Prisoner";

                try
                {
                    using (SqlConnection conn = Database.GetConnection())
                    {
                        SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Prisoners WHERE Id=@Id", conn);
                        da.SelectCommand.Parameters.AddWithValue("@Id", prisonerId);
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            inpName.Text = dt.Rows[0]["Name"].ToString();
                            inpBirth.Value = Convert.ToDateTime(dt.Rows[0]["Birth"]);
                            inpCrime.Text = dt.Rows[0]["CrimeType"].ToString();
                            years.Value = Convert.ToDecimal(dt.Rows[0]["years"]);
                            months.Value = Convert.ToDecimal(dt.Rows[0]["months"]);
                            days.Value = Convert.ToDecimal(dt.Rows[0]["days"]);
                            inpStartDate.Value = Convert.ToDateTime(dt.Rows[0]["StartDate"]);
                            //UpdateEndPreview();
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading prisoner: " + ex.Message);
                }
            }
        }


        //private void UpdateEndPreview()
        //{
        //    int y = Convert.ToInt32(years.Value);
        //    int m = Convert.ToInt32(months.Value);
        //    int d = Convert.ToInt32(days.Value);

        //    if (y == 0 && m == 0 && d == 0)
        //    {
        //        lblEnd.Text = "Sentence ends on: -";
        //        return;
        //    }

        //    DateTime end = Sentence.EndDate(inpStartDate.Value, y, m, d);
        //    lblEnd.Text = "Sentence ends on: " + end.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        //}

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
                errorProvider1.SetError(years, "Duration cannot be 0/0/0");
                errorProvider1.SetError(months, "Duration cannot be 0/0/0");
                errorProvider1.SetError(days, "Duration cannot be 0/0/0");

                years.Focus();
                return;
            }

            if (inpStartDate.Value.Date > DateTime.Today)
            {
                errorProvider1.SetError(inpStartDate, "Start date cannot be in the future");
                inpStartDate.Focus();
                return;
            }


        try {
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
                } else
                {
                    sql =
                    "INSERT INTO Prisoners (Name,Birth,CrimeType,years,months,days,StartDate) VALUES " +
                    "(@Name,@Birth,@CrimeType,@years,@months,@days,@StartDate)";
                }

                using (SqlConnection con = Database.GetConnection())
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

                MessageBox.Show(
                    isUpdate ? "Prisoner Updated Successfully" : "Prisoner Added Successfully",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            } 
            catch (Exception ex){
                MessageBox.Show("Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}