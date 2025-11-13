using System;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();

            this.Text = "Municipal Services Application";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            InitializeControls();
        }

        // Missing event handler - ADDED
        private void MainMenuForm_Load(object sender, EventArgs e)
        {
            // Any initialization code that should run when the form loads
        }

        private void InitializeControls()
        {
            // Title Label
            Label titleLabel = new Label
            {
                Text = "Municipal Services Portal",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                AutoSize = true,
                Location = new Point(150, 30)
            };

            // Subtitle Label
            Label subtitleLabel = new Label
            {
                Text = "Serving the Community",
                Font = new Font("Segoe UI", 12, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(210, 70)
            };

            // Report Issues Button
            Button btnReportIssues = new Button
            {
                Text = "Report Issues",
                Size = new Size(300, 50),
                Location = new Point(150, 120),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnReportIssues.FlatAppearance.BorderSize = 0;
            btnReportIssues.Click += BtnReportIssues_Click;

            // Local Events Button
            Button btnLocalEvents = new Button
            {
                Text = "Local Events and Announcements",
                Size = new Size(300, 50),
                Location = new Point(150, 180),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                BackColor = Color.FromArgb(0, 153, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLocalEvents.FlatAppearance.BorderSize = 0;
            btnLocalEvents.Click += BtnLocalEvents_Click;

            // Service Request Status Button
            Button btnServiceStatus = new Button
            {
                Text = "Service Request Status",
                Size = new Size(300, 50),
                Location = new Point(150, 240),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                BackColor = Color.FromArgb(255, 140, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnServiceStatus.FlatAppearance.BorderSize = 0;
            btnServiceStatus.Click += BtnServiceStatus_Click;

            // Exit Button
            Button btnExit = new Button
            {
                Text = "Exit",
                Size = new Size(100, 35),
                Location = new Point(250, 310),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) => Application.Exit();

            // Add controls to form
            this.Controls.Add(titleLabel);
            this.Controls.Add(subtitleLabel);
            this.Controls.Add(btnReportIssues);
            this.Controls.Add(btnLocalEvents);
            this.Controls.Add(btnServiceStatus);
            this.Controls.Add(btnExit);
        }

        private void BtnReportIssues_Click(object sender, EventArgs e)
        {
            try
            {
                ReportIssuesForm reportForm = new ReportIssuesForm();
                this.Hide();
                reportForm.ShowDialog();
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Report Issues: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLocalEvents_Click(object sender, EventArgs e)
        {
            try
            {
                LocalEventsForm eventsForm = new LocalEventsForm();
                this.Hide();
                eventsForm.ShowDialog();
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Local Events: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnServiceStatus_Click(object sender, EventArgs e)
        {
            try
            {
                ServiceRequestStatusForm statusForm = new ServiceRequestStatusForm();
                this.Hide();
                statusForm.ShowDialog();
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Service Status: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
