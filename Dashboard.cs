using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace prison_systm
{
    public partial class MainForm : Form
    {


        public bool LoggedOut { get; private set; }

        public MainForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Normal;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            //this.Text = "Prison System - " + Database.ServerName;
            //dgvAttention.CellFormatting += dgvAttention_CellFormatting;
        }
 


        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                UpdateDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the dashboard: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDashboard()
        {
            using (SqlConnection con = Database.GetConnection())
            {
                if (con == null) return;

                SqlDataAdapter dbCurrent = new SqlDataAdapter(
                    "SELECT * FROM Prisoners WHERE IsReleased = 0", con);

                SqlDataAdapter dbReleased = new SqlDataAdapter(
                    "SELECT * FROM Prisoners WHERE IsReleased = 1", con);


                SqlDataAdapter dbSoon = new SqlDataAdapter(@"
                        SELECT *
                        FROM Prisoners WHERE IsReleased = 0 
                        AND DATEDIFF(DAY, 
                        GETDATE(),
                        DATEADD(DAY, Days,
                        DATEADD(MONTH, Months,DATEADD(YEAR, Years, StartDate)
                        ))) BETWEEN 0 AND 30", con);

                SqlDataAdapter dbOverdue = new SqlDataAdapter(@"
                    SELECT *
                    FROM Prisoners
                    WHERE IsReleased = 0
                    AND DATEDIFF(DAY, GETDATE(),
                        DATEADD(DAY, Days,
                        DATEADD(MONTH, Months,
                        DATEADD(YEAR, Years, StartDate)
                        ))) < 0", con);


                DataTable dtCurrent = new DataTable();
                DataTable dtReleased = new DataTable();
                DataTable dtSoon = new DataTable();
                DataTable dtOverdue = new DataTable();

                dbCurrent.Fill(dtCurrent);
                dbReleased.Fill(dtReleased);
                dbSoon.Fill(dtSoon);
                dbOverdue.Fill(dtOverdue);

                lblTotalCount.Text = dtCurrent.Rows.Count.ToString();
                lblReleasedCount.Text = dtReleased.Rows.Count.ToString();
                lblSoonCount.Text = dtSoon.Rows.Count.ToString();
                lblOverdueCount.Text = dtOverdue.Rows.Count.ToString();

            }
        }
  
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddPrisonerForm form = new AddPrisonerForm();

            btnDashboard.BackColor = Color.FromArgb(45, 60, 85);
            btnAdd.BackColor = Color.FromArgb(45, 120, 255);

            form.ShowDialog();

            btnDashboard.BackColor = Color.FromArgb(45, 120, 255);
            btnAdd.BackColor = Color.FromArgb(45, 60, 85);

            UpdateDashboard();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewPrisonersForm form = new ViewPrisonersForm();

            btnDashboard.BackColor = Color.FromArgb(45, 60, 85);
            btnView.BackColor = Color.FromArgb(45, 120, 255);
            
            form.ShowDialog();
            
            btnDashboard.BackColor = Color.FromArgb(45, 120, 255);
            btnView.BackColor = Color.FromArgb(45, 60, 85);
            
            UpdateDashboard();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to log out?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoggedOut = true;
                this.Close();
            }
        }

   
    }
}



/*
 * using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace prison_systm
{
    public partial class MainForm : Form
    {
        //public static string con
        //{
        //    get { return Database.ConnectionString; }
        //}

        public bool LoggedOut { get; private set; }

        public MainForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Normal;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            //this.Text = "Prison System - " + Database.ServerName;
            dgvAttention.CellFormatting += dgvAttention_CellFormatting;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            UpdateDashboard();
        }

        private void UpdateDashboard()
        {
            try
            {
                ShowSummary(PrisonerData.Load());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the dashboard: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowSummary(DataTable prisoners)
        {
            int current = 0, released = 0, soon = 0, overdue = 0;
            List<DataRow> attention = new List<DataRow>();

            foreach (DataRow r in prisoners.Rows)
            {
                if (Convert.ToBoolean(r["IsReleased"]))
                {
                    released++;
                    continue;
                }

                current++;
                int left = Convert.ToInt32(r["DaysLeft"]);

                if (left < 0)
                {
                    overdue++;
                    attention.Add(r);
                }
                else if (left <= Sentence.SoonDays)
                {
                    soon++;
                    attention.Add(r);
                }
            }

            lblTotalCount.Text = current.ToString();
            lblReleasedCount.Text = released.ToString();
            lblSoonCount.Text = soon.ToString();
            lblOverdueCount.Text = overdue.ToString();

            // the closest end dates first (overdue ones on top)
            attention.Sort((a, b) =>
                Convert.ToInt32(a["DaysLeft"]).CompareTo(Convert.ToInt32(b["DaysLeft"])));

            DataTable list = new DataTable();
            list.Columns.Add("Name", typeof(string));
            list.Columns.Add("Crime", typeof(string));
            list.Columns.Add("End Date", typeof(string));
            list.Columns.Add("Time Left", typeof(string));
            list.Columns.Add("DaysLeft", typeof(int));

            foreach (DataRow r in attention)
            {
                list.Rows.Add(
                    r["Name"],
                    r["CrimeType"],
                    ((DateTime)r["EndDate"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    r["TimeLeft"],
                    r["DaysLeft"]);
            }

            dgvAttention.DataSource = list;
            dgvAttention.Columns["DaysLeft"].Visible = false;
            dgvAttention.ClearSelection();

            bool empty = attention.Count == 0;
            dgvAttention.Visible = !empty;
            lblNoAttention.Visible = empty;
        }

        private void dgvAttention_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvAttention.Columns[e.ColumnIndex].Name != "Time Left")
                return;

            int left = Convert.ToInt32(dgvAttention["DaysLeft", e.RowIndex].Value);
            e.CellStyle.ForeColor = left < 0 ? Color.Crimson : Color.DarkOrange;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddPrisonerForm form = new AddPrisonerForm();
            btnDashboard.BackColor = Color.FromArgb(45, 60, 85);
            btnAdd.BackColor = Color.FromArgb(45, 120, 255);
            form.ShowDialog();
            btnDashboard.BackColor = Color.FromArgb(45, 120, 255);
            btnAdd.BackColor = Color.FromArgb(45, 60, 85);
            UpdateDashboard();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewPrisonersForm form = new ViewPrisonersForm();
            btnDashboard.BackColor = Color.FromArgb(45, 60, 85);
            btnView.BackColor = Color.FromArgb(45, 120, 255);
            form.ShowDialog();
            btnDashboard.BackColor = Color.FromArgb(45, 120, 255);
            btnView.BackColor = Color.FromArgb(45, 60, 85);
            UpdateDashboard();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to log out?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoggedOut = true;
                Close();
            }
        }
    }
}
*/