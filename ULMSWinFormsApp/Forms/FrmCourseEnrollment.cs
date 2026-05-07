using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmCourseEnrollment : Form
    {
        public FrmCourseEnrollment()
        {
            InitializeComponent();
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            try
            {
                Enrollment enrollment = new Enrollment
                {
                    StudentId = txtEnrollStudentId.Text,
                    StudentName = txtEnrollStudentName.Text,
                    CourseName = cmbCourse.Text,
                    Semester = cmbSemester.Text
                };

                txtEnrollmentOutput.Text =
                    "Enrollment completed successfully!" + Environment.NewLine +
                    "Student ID: " + enrollment.StudentId + Environment.NewLine +
                    "Student Name: " + enrollment.StudentName + Environment.NewLine +
                    "Course: " + enrollment.CourseName + Environment.NewLine +
                    "Semester: " + enrollment.Semester;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void btnClearEnrollment_Click(object sender, EventArgs e)
        {
            txtEnrollStudentId.Clear();
            txtEnrollStudentName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtEnrollmentOutput.Clear();
            txtEnrollStudentId.Focus();
        }

        private void btnBackEnrollment_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbSemester_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
