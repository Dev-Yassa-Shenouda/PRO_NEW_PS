namespace prison_systm
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.sidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnView = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDashboard = new System.Windows.Forms.Label();
            this.panelTotal = new System.Windows.Forms.Panel();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.panelReleased = new System.Windows.Forms.Panel();
            this.lblReleasedCount = new System.Windows.Forms.Label();
            this.lblReleasedTitle = new System.Windows.Forms.Label();
            this.panelSoon = new System.Windows.Forms.Panel();
            this.lblSoonCount = new System.Windows.Forms.Label();
            this.lblSoonTitle = new System.Windows.Forms.Label();
            this.panelOverdue = new System.Windows.Forms.Panel();
            this.lblOverdueCount = new System.Windows.Forms.Label();
            this.lblOverdueTitle = new System.Windows.Forms.Label();
            this.sidebar.SuspendLayout();
            this.panelTotal.SuspendLayout();
            this.panelReleased.SuspendLayout();
            this.panelSoon.SuspendLayout();
            this.panelOverdue.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(35)))), ((int)(((byte)(65)))));
            this.sidebar.Controls.Add(this.btnLogout);
            this.sidebar.Controls.Add(this.label2);
            this.sidebar.Controls.Add(this.btnView);
            this.sidebar.Controls.Add(this.btnAdd);
            this.sidebar.Controls.Add(this.btnDashboard);
            this.sidebar.Controls.Add(this.label1);
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(290, 640);
            this.sidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(35)))), ((int)(((byte)(45)))));
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(60)))), ((int)(((byte)(70)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(27, 560);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(230, 55);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(27, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(230, 47);
            this.label2.TabIndex = 4;
            this.label2.Text = "SYSTEM";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnView
            // 
            this.btnView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(85)))));
            this.btnView.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnView.FlatAppearance.BorderSize = 0;
            this.btnView.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(50)))), ((int)(((byte)(75)))));
            this.btnView.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(80)))), ((int)(((byte)(110)))));
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnView.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnView.ForeColor = System.Drawing.Color.White;
            this.btnView.Location = new System.Drawing.Point(27, 361);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(230, 55);
            this.btnView.TabIndex = 5;
            this.btnView.Text = "View Prisoners";
            this.btnView.UseVisualStyleBackColor = false;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(85)))));
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(50)))), ((int)(((byte)(75)))));
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(80)))), ((int)(((byte)(110)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(27, 281);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(230, 55);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add Prisoner";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(220)))));
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(140)))), ((int)(((byte)(255)))));
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(27, 201);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(230, 55);
            this.btnDashboard.TabIndex = 7;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(27, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(230, 47);
            this.label1.TabIndex = 0;
            this.label1.Text = "PRISON";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDashboard
            // 
            this.lblDashboard.BackColor = System.Drawing.Color.Transparent;
            this.lblDashboard.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(65)))), ((int)(((byte)(140)))));
            this.lblDashboard.Location = new System.Drawing.Point(321, 42);
            this.lblDashboard.Name = "lblDashboard";
            this.lblDashboard.Size = new System.Drawing.Size(650, 65);
            this.lblDashboard.TabIndex = 1;
            this.lblDashboard.Text = "DASHBOARD";
            this.lblDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTotal
            // 
            this.panelTotal.BackColor = System.Drawing.Color.White;
            this.panelTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTotal.Controls.Add(this.lblTotalCount);
            this.panelTotal.Controls.Add(this.lblTotalTitle);
            this.panelTotal.Location = new System.Drawing.Point(332, 172);
            this.panelTotal.Name = "panelTotal";
            this.panelTotal.Size = new System.Drawing.Size(300, 180);
            this.panelTotal.TabIndex = 5;
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.BackColor = System.Drawing.Color.White;
            this.lblTotalCount.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblTotalCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.lblTotalCount.Location = new System.Drawing.Point(0, 50);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(301, 129);
            this.lblTotalCount.TabIndex = 1;
            this.lblTotalCount.Text = "0";
            this.lblTotalCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(80)))), ((int)(((byte)(170)))));
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.White;
            this.lblTotalTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(302, 50);
            this.lblTotalTitle.TabIndex = 0;
            this.lblTotalTitle.Text = "CURRENT PRISONERS";
            this.lblTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelReleased
            // 
            this.panelReleased.BackColor = System.Drawing.Color.White;
            this.panelReleased.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelReleased.Controls.Add(this.lblReleasedCount);
            this.panelReleased.Controls.Add(this.lblReleasedTitle);
            this.panelReleased.Location = new System.Drawing.Point(669, 172);
            this.panelReleased.Name = "panelReleased";
            this.panelReleased.Size = new System.Drawing.Size(300, 180);
            this.panelReleased.TabIndex = 5;
            // 
            // lblReleasedCount
            // 
            this.lblReleasedCount.BackColor = System.Drawing.Color.White;
            this.lblReleasedCount.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblReleasedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(160)))), ((int)(((byte)(100)))));
            this.lblReleasedCount.Location = new System.Drawing.Point(0, 50);
            this.lblReleasedCount.Name = "lblReleasedCount";
            this.lblReleasedCount.Size = new System.Drawing.Size(301, 129);
            this.lblReleasedCount.TabIndex = 1;
            this.lblReleasedCount.Text = "0";
            this.lblReleasedCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblReleasedTitle
            // 
            this.lblReleasedTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(90)))));
            this.lblReleasedTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblReleasedTitle.ForeColor = System.Drawing.Color.White;
            this.lblReleasedTitle.Location = new System.Drawing.Point(0, 0);
            this.lblReleasedTitle.Name = "lblReleasedTitle";
            this.lblReleasedTitle.Size = new System.Drawing.Size(301, 50);
            this.lblReleasedTitle.TabIndex = 0;
            this.lblReleasedTitle.Text = "RELEASED";
            this.lblReleasedTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelSoon
            // 
            this.panelSoon.BackColor = System.Drawing.Color.White;
            this.panelSoon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSoon.Controls.Add(this.lblSoonCount);
            this.panelSoon.Controls.Add(this.lblSoonTitle);
            this.panelSoon.Location = new System.Drawing.Point(332, 376);
            this.panelSoon.Name = "panelSoon";
            this.panelSoon.Size = new System.Drawing.Size(300, 180);
            this.panelSoon.TabIndex = 5;
            // 
            // lblSoonCount
            // 
            this.lblSoonCount.BackColor = System.Drawing.Color.White;
            this.lblSoonCount.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblSoonCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(110)))), ((int)(((byte)(20)))));
            this.lblSoonCount.Location = new System.Drawing.Point(0, 50);
            this.lblSoonCount.Name = "lblSoonCount";
            this.lblSoonCount.Size = new System.Drawing.Size(299, 128);
            this.lblSoonCount.TabIndex = 1;
            this.lblSoonCount.Text = "0";
            this.lblSoonCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSoonTitle
            // 
            this.lblSoonTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.lblSoonTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSoonTitle.ForeColor = System.Drawing.Color.White;
            this.lblSoonTitle.Location = new System.Drawing.Point(0, 0);
            this.lblSoonTitle.Name = "lblSoonTitle";
            this.lblSoonTitle.Size = new System.Drawing.Size(301, 50);
            this.lblSoonTitle.TabIndex = 0;
            this.lblSoonTitle.Text = "ENDING WITHIN 30 DAYS";
            this.lblSoonTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelOverdue
            // 
            this.panelOverdue.BackColor = System.Drawing.Color.White;
            this.panelOverdue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelOverdue.Controls.Add(this.lblOverdueCount);
            this.panelOverdue.Controls.Add(this.lblOverdueTitle);
            this.panelOverdue.Location = new System.Drawing.Point(669, 377);
            this.panelOverdue.Name = "panelOverdue";
            this.panelOverdue.Size = new System.Drawing.Size(300, 180);
            this.panelOverdue.TabIndex = 5;
            // 
            // lblOverdueCount
            // 
            this.lblOverdueCount.BackColor = System.Drawing.Color.White;
            this.lblOverdueCount.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblOverdueCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblOverdueCount.Location = new System.Drawing.Point(0, 50);
            this.lblOverdueCount.Name = "lblOverdueCount";
            this.lblOverdueCount.Size = new System.Drawing.Size(301, 128);
            this.lblOverdueCount.TabIndex = 1;
            this.lblOverdueCount.Text = "0";
            this.lblOverdueCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOverdueTitle
            // 
            this.lblOverdueTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblOverdueTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOverdueTitle.ForeColor = System.Drawing.Color.White;
            this.lblOverdueTitle.Location = new System.Drawing.Point(0, 0);
            this.lblOverdueTitle.Name = "lblOverdueTitle";
            this.lblOverdueTitle.Size = new System.Drawing.Size(301, 50);
            this.lblOverdueTitle.TabIndex = 0;
            this.lblOverdueTitle.Text = "SENTENCE ENDED - NOT RELEASED";
            this.lblOverdueTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.panelTotal);
            this.Controls.Add(this.panelReleased);
            this.Controls.Add(this.panelSoon);
            this.Controls.Add(this.panelOverdue);
            this.Controls.Add(this.lblDashboard);
            this.Controls.Add(this.sidebar);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "prison system";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.sidebar.ResumeLayout(false);
            this.panelTotal.ResumeLayout(false);
            this.panelReleased.ResumeLayout(false);
            this.panelSoon.ResumeLayout(false);
            this.panelOverdue.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblDashboard;
        private System.Windows.Forms.Panel panelTotal;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Panel panelReleased;
        private System.Windows.Forms.Label lblReleasedTitle;
        private System.Windows.Forms.Label lblReleasedCount;
        private System.Windows.Forms.Panel panelSoon;
        private System.Windows.Forms.Label lblSoonTitle;
        private System.Windows.Forms.Label lblSoonCount;
        private System.Windows.Forms.Panel panelOverdue;
        private System.Windows.Forms.Label lblOverdueTitle;
        private System.Windows.Forms.Label lblOverdueCount;
        private System.Windows.Forms.Label label2;
    }
}
