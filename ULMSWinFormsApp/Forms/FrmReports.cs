using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmReports : Form
    {
        public FrmReports()
        {
            InitializeComponent();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                string reportType = cmbReportType.Text;
                string studentId = txtReportStudentId.Text;

                Thread.Sleep(4000);

                StringBuilder report = new StringBuilder();

                report.AppendLine("===== ULMS REPORT =====");
                report.AppendLine("Report Type: " + reportType);
                report.AppendLine("Student ID Filter: " + studentId);
                report.AppendLine("Generated On: " + DateTime.Now);
                report.AppendLine();

                if (reportType == "Student Summary Report")
                {
                    report.AppendLine("Student Name: John Doe");
                    report.AppendLine("Programme: Software Engineering");
                    report.AppendLine("Status: Active");
                }
                else if (reportType == "Marks Report")
                {
                    int subject1Marks = 85; 
                    int subject2Marks = 65;
                    int subject3Marks = 80;
                    int subjectAverage = (subject1Marks + subject2Marks + subject3Marks) / 3;
                    report.AppendLine("Subject 1: " + subject1Marks);
                    report.AppendLine("Subject 2: " + subject2Marks);
                    report.AppendLine("Subject 3: " + subject3Marks);
                    report.AppendLine("Average: " + subjectAverage);
                }
                else if (reportType == "Enrollment Report")
                {
                    report.AppendLine("Course 1: Programming 1");
                    report.AppendLine("Course 2: Database Systems");
                    report.AppendLine("Semester: Semester 1");
                }
                else
                {
                    report.AppendLine("No report type selected.");
                }

                txtReportOutput.Text = report.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void btnClearReport_Click(object sender, EventArgs e)
        {
            cmbReportType.SelectedIndex = -1;
            txtReportStudentId.Clear();
            txtReportOutput.Clear();
            txtReportStudentId.Focus();
        }

        private void btnBackReport_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
