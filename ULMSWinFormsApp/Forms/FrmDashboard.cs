using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            try
            {
                FrmLogin login = new FrmLogin();
                login.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void btnStudentRegistration_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Opening registration form...");

                FrmStudentRegistration registrationForm = new FrmStudentRegistration();
                registrationForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void btnCourseEnrollment_Click(object sender, EventArgs e)
        {
            try
            {
                FrmCourseEnrollment enrollmentForm = new FrmCourseEnrollment();
                enrollmentForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void btnMarksCapture_Click(object sender, EventArgs e)
        {
            try
            {
                FrmMarksCapture marksForm = new FrmMarksCapture();
                marksForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            try
            {
                FrmReports reportsForm = new FrmReports();
                reportsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }
    }
}
