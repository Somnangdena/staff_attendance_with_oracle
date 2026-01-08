namespace Staff
{
    partial class Scan_att
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtstaff = new System.Windows.Forms.TextBox();
            this.dgvatt = new System.Windows.Forms.DataGridView();
            this.labeldate = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.labeltime = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvatt)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Khmer OS Siemreap", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(316, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(320, 67);
            this.label1.TabIndex = 0;
            this.label1.Text = "Scan Attendance";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Khmer OS Siemreap", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 140);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(142, 50);
            this.label2.TabIndex = 1;
            this.label2.Text = "Staff scan";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtstaff
            // 
            this.txtstaff.Location = new System.Drawing.Point(160, 146);
            this.txtstaff.Name = "txtstaff";
            this.txtstaff.Size = new System.Drawing.Size(537, 44);
            this.txtstaff.TabIndex = 2;
            this.txtstaff.TextChanged += new System.EventHandler(this.txtstaff_TextChanged);
            // 
            // dgvatt
            // 
            this.dgvatt.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvatt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvatt.Location = new System.Drawing.Point(20, 212);
            this.dgvatt.Name = "dgvatt";
            this.dgvatt.RowHeadersWidth = 51;
            this.dgvatt.RowTemplate.Height = 24;
            this.dgvatt.Size = new System.Drawing.Size(895, 300);
            this.dgvatt.TabIndex = 79;
            this.dgvatt.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvatt_CellContentClick);
            // 
            // labeldate
            // 
            this.labeldate.Location = new System.Drawing.Point(804, 82);
            this.labeldate.Name = "labeldate";
            this.labeldate.Size = new System.Drawing.Size(111, 35);
            this.labeldate.TabIndex = 80;
            this.labeldate.Text = "labeldate";
            this.labeldate.Click += new System.EventHandler(this.labeldate_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(703, 147);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(212, 41);
            this.button1.TabIndex = 81;
            this.button1.Text = "TimeIn/TimeOut";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // timer2
            // 
            this.timer2.Enabled = true;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // labeltime
            // 
            this.labeltime.Location = new System.Drawing.Point(804, 111);
            this.labeltime.Name = "labeltime";
            this.labeltime.Size = new System.Drawing.Size(111, 35);
            this.labeltime.TabIndex = 82;
            this.labeltime.Text = "Time";
            this.labeltime.Click += new System.EventHandler(this.labeltime_Click);
            // 
            // Scan_att
            // 
            this.AcceptButton = this.button1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 36F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(936, 524);
            this.Controls.Add(this.labeltime);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.labeldate);
            this.Controls.Add(this.dgvatt);
            this.Controls.Add(this.txtstaff);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.Name = "Scan_att";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Scan_att_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvatt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtstaff;
        private System.Windows.Forms.DataGridView dgvatt;
        private System.Windows.Forms.Label labeldate;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Label labeltime;
    }
}