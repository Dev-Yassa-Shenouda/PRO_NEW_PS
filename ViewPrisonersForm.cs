
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace prison_systm
{
    public partial class ViewPrisonersForm : Form
    {
        public ViewPrisonersForm()
        {
            InitializeComponent();
            RefreshPrisoners();
        }

        private void RefreshPrisoners()
        {
            using (SqlConnection con = Database.GetConnection())
            {
                if (con == null) return;

                SqlDataAdapter db = new SqlDataAdapter("SELECT * FROM Prisoners", con);
                DataTable dt = new DataTable();
                db.Fill(dt);
                dgvPrisoners.DataSource = dt;
                dgvPrisoners.ClearSelection();


            }
        }
    
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvPrisoners.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a prisoner first.");
                return;
            }

            string id = dgvPrisoners.SelectedRows[0].Cells["Id"].Value.ToString();
            AddPrisonerForm frm = new AddPrisonerForm(id);
            frm.ShowDialog();
            RefreshPrisoners();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPrisoners.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a prisoner first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this prisoner?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string id = dgvPrisoners.SelectedRows[0].Cells["Id"].Value.ToString();

                using (SqlConnection con = Database.GetConnection())
                {
                    if (con == null) return;
                    SqlCommand cmd = new SqlCommand("DELETE FROM Prisoners WHERE Id=@Id", con);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }

                RefreshPrisoners();
                MessageBox.Show("Prisoner Deleted Successfully");
            }
        }

        private void Release_Click(object sender, EventArgs e)
        {
            if (dgvPrisoners.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a prisoner first.");
                return;
            }
            if (Convert.ToBoolean(dgvPrisoners.SelectedRows[0].Cells["IsReleased"].Value))
            {
                MessageBox.Show("This prisoner is already released.");
                return;
            }

            string id = dgvPrisoners.SelectedRows[0].Cells["Id"].Value.ToString();
            using (SqlConnection con = Database.GetConnection())
            {
                if (con == null) return;
                SqlCommand cmd = new SqlCommand("UPDATE Prisoners SET IsReleased = 1 WHERE Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
            RefreshPrisoners();
            MessageBox.Show("Prisoner Released Successfully");
        }



        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dgvPrisoners.Rows)
            {
                row.Selected = false;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.BackColor = dgvPrisoners.DefaultCellStyle.BackColor;
                }
            }

            dgvPrisoners.ClearSelection();

            if (string.IsNullOrWhiteSpace(searchText))
                return;

            foreach (DataGridViewRow row in dgvPrisoners.Rows)
            {
                if (row.Cells["Name"].Value != null &&
                    row.Cells["Name"].Value
                        .ToString()
                        .ToLower()
                        .Contains(searchText))
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        cell.Style.BackColor = Color.Yellow;
                    }
                    row.DefaultCellStyle.BackColor = Color.Yellow;
                    dgvPrisoners.FirstDisplayedScrollingRowIndex = row.Index;
                }
            }
        }

    }
}