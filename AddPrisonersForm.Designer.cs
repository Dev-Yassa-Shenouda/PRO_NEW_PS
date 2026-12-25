namespace prison_systm
{
    partial class AddPrisonerForm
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
            this.components = new System.ComponentModel.Container();
            this.lblName = new System.Windows.Forms.Label();
            this.inpName = new System.Windows.Forms.TextBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblCrime = new System.Windows.Forms.Label();
            this.inpCrime = new System.Windows.Forms.TextBox();
            this.lblSentence = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.inpStartDate = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblTitle = new System.Windows.Forms.Label();
            this.months = new System.Windows.Forms.NumericUpDown();
            this.years = new System.Windows.Forms.NumericUpDown();
            this.days = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.inpBirth = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.months)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.years)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.days)).BeginInit();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblName.Location = new System.Drawing.Point(48, 104);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(144, 25);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Prisoner Name";
            // 
            // inpName
            // 
            this.inpName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inpName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.inpName.Location = new System.Drawing.Point(201, 99);
            this.inpName.Name = "inpName";
            this.inpName.Size = new System.Drawing.Size(342, 32);
            this.inpName.TabIndex = 1;
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblAge.Location = new System.Drawing.Point(48, 156);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(56, 25);
            this.lblAge.TabIndex = 2;
            this.lblAge.Text = "Birth";
            // 
            // lblCrime
            // 
            this.lblCrime.AutoSize = true;
            this.lblCrime.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCrime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblCrime.Location = new System.Drawing.Point(48, 209);
            this.lblCrime.Name = "lblCrime";
            this.lblCrime.Size = new System.Drawing.Size(111, 25);
            this.lblCrime.TabIndex = 4;
            this.lblCrime.Text = "Crime Type";
            // 
            // inpCrime
            // 
            this.inpCrime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inpCrime.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.inpCrime.Location = new System.Drawing.Point(201, 202);
            this.inpCrime.Name = "inpCrime";
            this.inpCrime.Size = new System.Drawing.Size(342, 32);
            this.inpCrime.TabIndex = 5;
            // 
            // lblSentence
            // 
            this.lblSentence.AutoSize = true;
            this.lblSentence.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSentence.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblSentence.Location = new System.Drawing.Point(48, 260);
            this.lblSentence.Name = "lblSentence";
            this.lblSentence.Size = new System.Drawing.Size(144, 25);
            this.lblSentence.TabIndex = 6;
            this.lblSentence.Text = "Sentence Years";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblStartDate.Location = new System.Drawing.Point(48, 311);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(102, 25);
            this.lblStartDate.TabIndex = 9;
            this.lblStartDate.Text = "Start Date";
            // 
            // inpStartDate
            // 
            this.inpStartDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.inpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.inpStartDate.Location = new System.Drawing.Point(201, 306);
            this.inpStartDate.Name = "inpStartDate";
            this.inpStartDate.Size = new System.Drawing.Size(342, 32);
            this.inpStartDate.TabIndex = 10;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(201, 385);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(341, 52);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "Save Prisoner";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblTitle.Location = new System.Drawing.Point(35, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(249, 50);
            this.lblTitle.TabIndex = 16;
            this.lblTitle.Text = "Add Prisoner";
            // 
            // months
            // 
            this.months.Location = new System.Drawing.Point(354, 260);
            this.months.Maximum = new decimal(new int[] {
            11,
            0,
            0,
            0});
            this.months.Name = "months";
            this.months.Size = new System.Drawing.Size(60, 24);
            this.months.TabIndex = 18;
            // 
            // years
            // 
            this.years.Location = new System.Drawing.Point(224, 260);
            this.years.Name = "years";
            this.years.Size = new System.Drawing.Size(60, 24);
            this.years.TabIndex = 19;
            // 
            // days
            // 
            this.days.Location = new System.Drawing.Point(482, 260);
            this.days.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.days.Name = "days";
            this.days.Size = new System.Drawing.Size(60, 24);
            this.days.TabIndex = 20;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label1.Location = new System.Drawing.Point(198, 260);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(22, 25);
            this.label1.TabIndex = 21;
            this.label1.Text = "y";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label2.Location = new System.Drawing.Point(319, 260);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 25);
            this.label2.TabIndex = 22;
            this.label2.Text = "m";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label3.Location = new System.Drawing.Point(452, 260);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(24, 25);
            this.label3.TabIndex = 23;
            this.label3.Text = "d";
            // 
            // inpBirth
            // 
            this.inpBirth.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.inpBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.inpBirth.Location = new System.Drawing.Point(201, 149);
            this.inpBirth.Name = "inpBirth";
            this.inpBirth.Size = new System.Drawing.Size(342, 32);
            this.inpBirth.TabIndex = 24;
            // 
            // AddPrisonerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(612, 485);
            this.Controls.Add(this.inpBirth);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.days);
            this.Controls.Add(this.years);
            this.Controls.Add(this.months);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.inpName);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.lblCrime);
            this.Controls.Add(this.inpCrime);
            this.Controls.Add(this.lblSentence);
            this.Controls.Add(this.lblStartDate);
            this.Controls.Add(this.inpStartDate);
            this.Controls.Add(this.btnSave);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AddPrisonerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add New Prisoner";
            this.Load += new System.EventHandler(this.AddPrisonerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.months)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.years)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.days)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox inpName;

        private System.Windows.Forms.Label lblAge;

        private System.Windows.Forms.Label lblCrime;
        private System.Windows.Forms.TextBox inpCrime;

        private System.Windows.Forms.Label lblSentence;

        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker inpStartDate;

        private System.Windows.Forms.Button btnSave;

        private System.Windows.Forms.ErrorProvider errorProvider1;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.NumericUpDown days;
        private System.Windows.Forms.NumericUpDown years;
        private System.Windows.Forms.NumericUpDown months;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker inpBirth;
    }
}
