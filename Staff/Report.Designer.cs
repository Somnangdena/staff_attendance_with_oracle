namespace Staff
{
    partial class Report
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
            this.label1 = new System.Windows.Forms.Label();
            this.dgvreport = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dtReportfrom = new System.Windows.Forms.DateTimePicker();
            this.dtToreport = new System.Windows.Forms.DateTimePicker();
            this.btnload = new System.Windows.Forms.Button();
            this.cboPosition = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvreport)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Khmer OS Siemreap", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(399, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 67);
            this.label1.TabIndex = 0;
            this.label1.Text = "Report";
            // 
            // dgvreport
            // 
            this.dgvreport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvreport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvreport.Location = new System.Drawing.Point(12, 161);
            this.dgvreport.Name = "dgvreport";
            this.dgvreport.RowHeadersWidth = 51;
            this.dgvreport.RowTemplate.Height = 24;
            this.dgvreport.Size = new System.Drawing.Size(895, 351);
            this.dgvreport.TabIndex = 80;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(298, 104);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 36);
            this.label4.TabIndex = 84;
            this.label4.Text = "To";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 104);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(158, 36);
            this.label5.TabIndex = 81;
            this.label5.Text = "Filter By :  From";
            // 
            // dtReportfrom
            // 
            this.dtReportfrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtReportfrom.Location = new System.Drawing.Point(188, 98);
            this.dtReportfrom.Name = "dtReportfrom";
            this.dtReportfrom.Size = new System.Drawing.Size(104, 44);
            this.dtReportfrom.TabIndex = 83;
            // 
            // dtToreport
            // 
            this.dtToreport.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtToreport.Location = new System.Drawing.Point(341, 98);
            this.dtToreport.Name = "dtToreport";
            this.dtToreport.Size = new System.Drawing.Size(104, 44);
            this.dtToreport.TabIndex = 82;
            // 
            // btnload
            // 
            this.btnload.Location = new System.Drawing.Point(635, 102);
            this.btnload.Name = "btnload";
            this.btnload.Size = new System.Drawing.Size(114, 38);
            this.btnload.TabIndex = 85;
            this.btnload.Text = "Load";
            this.btnload.UseVisualStyleBackColor = true;
            this.btnload.Click += new System.EventHandler(this.btnload_Click);
            // 
            // cboPosition
            // 
            this.cboPosition.FormattingEnabled = true;
            this.cboPosition.Location = new System.Drawing.Point(465, 98);
            this.cboPosition.Name = "cboPosition";
            this.cboPosition.Size = new System.Drawing.Size(164, 44);
            this.cboPosition.TabIndex = 87;
            this.cboPosition.Text = "Select Position";
            // 
            // Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 36F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(921, 524);
            this.Controls.Add(this.cboPosition);
            this.Controls.Add(this.btnload);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtToreport);
            this.Controls.Add(this.dtReportfrom);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dgvreport);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.Name = "Report";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Report_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvreport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvreport;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtReportfrom;
        private System.Windows.Forms.DateTimePicker dtToreport;
        private System.Windows.Forms.Button btnload;
        private System.Windows.Forms.ComboBox cboPosition;
    }
}