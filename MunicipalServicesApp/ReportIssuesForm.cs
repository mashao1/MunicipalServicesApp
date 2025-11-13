using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class ReportIssuesForm : Form
    {
        private ServiceRequestManager manager;
        private TextBox txtLocation;
        private ComboBox cmbCategory;
        private ComboBox cmbPriority;
        private RichTextBox txtDescription;
        private ListBox lstAttachments;
        private List<string> attachedFiles;
        private Label lblCharCount;

        public ReportIssuesForm()
        {
            InitializeComponent();

            this.Text = "Report Municipal Issue";
            this.Size = new Size(700, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            manager = ServiceRequestManager.Instance;
            attachedFiles = new List<string>();
            InitializeControls();
        }

        private void ReportIssuesForm_Load(object sender, EventArgs e)
        {
            // Form load initialization
            cmbCategory.SelectedIndex = 0;
            cmbPriority.SelectedIndex = 1; // Default to Medium priority
        }

        private void InitializeControls()
        {
            // Title Label
            Label titleLabel = new Label
            {
                Text = "Report a Municipal Issue",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Subtitle
            Label subtitleLabel = new Label
            {
                Text = "Help us improve our community by reporting issues",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(20, 55)
            };

            // Location Section
            Label lblLocation = new Label
            {
                Text = "Location: *",
                Location = new Point(20, 100),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            txtLocation = new TextBox
            {
                Location = new Point(20, 125),
                Size = new Size(640, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Text = "Enter street address or landmark"
            };
           

            // Category Section
            Label lblCategory = new Label
            {
                Text = "Category: *",
                Location = new Point(20, 165),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            cmbCategory = new ComboBox
            {
                Location = new Point(20, 190),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbCategory.Items.AddRange(new object[]
            {
                "Select Category",
                "Sanitation",
                "Roads",
                "Utilities",
                "Parks",
                "Safety",
                "Street Lighting",
                "Water & Sewage",
                "Waste Management",
                "Other"
            });
            cmbCategory.SelectedIndex = 0;

            // Priority Section
            Label lblPriority = new Label
            {
                Text = "Priority: *",
                Location = new Point(350, 165),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            cmbPriority = new ComboBox
            {
                Location = new Point(350, 190),
                Size = new Size(310, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbPriority.Items.AddRange(new object[]
            {
                "High - Urgent (Safety hazard, emergency)",
                "Medium - Important (Affects daily life)",
                "Low - General (Cosmetic, minor issues)"
            });

            // Description Section
            Label lblDescription = new Label
            {
                Text = "Description: *",
                Location = new Point(20, 235),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            txtDescription = new RichTextBox
            {
                Location = new Point(20, 260),
                Size = new Size(640, 150),
                Font = new Font("Segoe UI", 10),
                MaxLength = 500
            };
            txtDescription.TextChanged += TxtDescription_TextChanged;

            lblCharCount = new Label
            {
                Text = "0 / 500 characters",
                Location = new Point(520, 415),
                AutoSize = true,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray
            };

            // Attachments Section
            Label lblAttachments = new Label
            {
                Text = "Attachments: (Optional)",
                Location = new Point(20, 445),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            lstAttachments = new ListBox
            {
                Location = new Point(20, 470),
                Size = new Size(540, 80),
                Font = new Font("Segoe UI", 9)
            };

            Button btnAddAttachment = new Button
            {
                Text = "Add File",
                Location = new Point(570, 470),
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnAddAttachment.FlatAppearance.BorderSize = 0;
            btnAddAttachment.Click += BtnAddAttachment_Click;

            Button btnRemoveAttachment = new Button
            {
                Text = "Remove",
                Location = new Point(570, 515),
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnRemoveAttachment.FlatAppearance.BorderSize = 0;
            btnRemoveAttachment.Click += BtnRemoveAttachment_Click;

            // Info Label
            Label lblInfo = new Label
            {
                Text = "Supported formats: Images (jpg, png), Documents (pdf, docx), Max 5 files",
                Location = new Point(20, 560),
                Size = new Size(640, 20),
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.Gray
            };

            // Progress Bar (initially hidden)
            ProgressBar progressBar = new ProgressBar
            {
                Location = new Point(20, 595),
                Size = new Size(640, 25),
                Visible = false,
                Name = "progressBar"
            };

            // Action Buttons
            Button btnSubmit = new Button
            {
                Text = "Submit Report",
                Location = new Point(450, 640),
                Size = new Size(130, 45),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Click += BtnSubmit_Click;

            Button btnClear = new Button
            {
                Text = "Clear Form",
                Location = new Point(330, 640),
                Size = new Size(110, 45),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += BtnClear_Click;

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(210, 640),
                Size = new Size(110, 45),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            // Add all controls to form
            this.Controls.AddRange(new Control[]
            {
                titleLabel, subtitleLabel,
                lblLocation, txtLocation,
                lblCategory, cmbCategory,
                lblPriority, cmbPriority,
                lblDescription, txtDescription, lblCharCount,
                lblAttachments, lstAttachments,
                btnAddAttachment, btnRemoveAttachment,
                lblInfo, progressBar,
                btnSubmit, btnClear, btnCancel
            });
        }

        private void TxtDescription_TextChanged(object sender, EventArgs e)
        {
            int charCount = txtDescription.Text.Length;
            lblCharCount.Text = $"{charCount} / 500 characters";

            if (charCount > 450)
                lblCharCount.ForeColor = Color.Red;
            else if (charCount > 400)
                lblCharCount.ForeColor = Color.Orange;
            else
                lblCharCount.ForeColor = Color.Gray;
        }

        private void BtnAddAttachment_Click(object sender, EventArgs e)
        {
            if (attachedFiles.Count >= 5)
            {
                MessageBox.Show("Maximum of 5 files can be attached.", "Limit Reached",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|" +
                                       "Document Files|*.pdf;*.doc;*.docx;*.txt|" +
                                       "All Files|*.*";
                openFileDialog.Title = "Select a file to attach";
                openFileDialog.Multiselect = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (string file in openFileDialog.FileNames)
                    {
                        if (attachedFiles.Count >= 5)
                        {
                            MessageBox.Show("Maximum of 5 files reached.", "Limit Reached",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            break;
                        }

                        // Check file size (max 10MB per file)
                        FileInfo fileInfo = new FileInfo(file);
                        if (fileInfo.Length > 10 * 1024 * 1024)
                        {
                            MessageBox.Show($"File '{fileInfo.Name}' is too large. Maximum size is 10MB.",
                                "File Too Large", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            continue;
                        }

                        if (!attachedFiles.Contains(file))
                        {
                            attachedFiles.Add(file);
                            lstAttachments.Items.Add(Path.GetFileName(file));
                        }
                    }
                }
            }
        }

        private void BtnRemoveAttachment_Click(object sender, EventArgs e)
        {
            if (lstAttachments.SelectedIndex >= 0)
            {
                int index = lstAttachments.SelectedIndex;
                attachedFiles.RemoveAt(index);
                lstAttachments.Items.RemoveAt(index);
            }
            else
            {
                MessageBox.Show("Please select a file to remove.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (!ValidateInputs())
                return;

            try
            {
                // Show progress bar
                ProgressBar progressBar = this.Controls.Find("progressBar", false)[0] as ProgressBar;
                progressBar.Visible = true;
                progressBar.Value = 0;

                // Create the service request
                ServiceRequest request = new ServiceRequest
                {
                    RequestId = GenerateRequestId(),
                    Location = txtLocation.Text.Trim(),
                    Category = cmbCategory.SelectedItem.ToString(),
                    Description = txtDescription.Text.Trim(),
                    Priority = GetPriorityValue(),
                    Status = RequestStatus.Submitted,
                    SubmittedDate = DateTime.Now,
                    AssignedDepartment = AssignDepartment(cmbCategory.SelectedItem.ToString()),
                    EstimatedCompletionDate = CalculateEstimatedCompletion(GetPriorityValue())
                };

                progressBar.Value = 30;

                // Store attachments info (in real app, you'd upload these)
                if (attachedFiles.Count > 0)
                {
                    request.Description += "\n\n--- Attachments ---\n";
                    foreach (string file in attachedFiles)
                    {
                        request.Description += $"• {Path.GetFileName(file)}\n";
                    }
                }

                progressBar.Value = 60;

                // Add to manager
                manager.AddRequest(request);

                progressBar.Value = 100;

                // Show success message
                MessageBox.Show(
                    $"Issue reported successfully!\n\n" +
                    $"Request ID: {request.RequestId}\n" +
                    $"Category: {request.Category}\n" +
                    $"Priority: {GetPriorityText(request.Priority)}\n" +
                    $"Assigned to: {request.AssignedDepartment}\n" +
                    $"Estimated Completion: {request.EstimatedCompletionDate?.ToShortDateString() ?? "TBD"}\n\n" +
                    $"You can track your request status using the Request ID.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Clear form and hide progress bar
                ClearForm();
                progressBar.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting report: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs()
        {
            // Validate Location
            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Please enter a location.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLocation.Focus();
                return false;
            }

            // Validate Category
            if (cmbCategory.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a category.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return false;
            }

            // Validate Priority
            if (cmbPriority.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a priority level.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPriority.Focus();
                return false;
            }

            // Validate Description
            if (string.IsNullOrWhiteSpace(txtDescription.Text) || txtDescription.Text.Length < 10)
            {
                MessageBox.Show("Please provide a detailed description (at least 10 characters).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescription.Focus();
                return false;
            }

            return true;
        }

        private string GenerateRequestId()
        {
            // Generate unique ID: REQ-YYYYMMDD-XXX
            string datePart = DateTime.Now.ToString("yyyyMMdd");
            int count = manager.GetAllRequests().Count(r => r.RequestId.StartsWith($"REQ-{datePart}"));
            return $"REQ-{datePart}-{(count + 1).ToString("D3")}";
        }

        private int GetPriorityValue()
        {
            switch (cmbPriority.SelectedIndex)
            {
                case 0: return 1; // High
                case 1: return 2; // Medium
                case 2: return 3; // Low
                default: return 2;
            }
        }

        private string GetPriorityText(int priority)
        {
            switch (priority)
            {
                case 1: return "High";
                case 2: return "Medium";
                case 3: return "Low";
                default: return "Unknown";
            }
        }

        private string AssignDepartment(string category)
        {
            switch (category)
            {
                case "Sanitation":
                case "Waste Management":
                    return "Sanitation Department";
                case "Roads":
                    return "Public Works Department";
                case "Utilities":
                case "Water & Sewage":
                    return "Utilities Department";
                case "Parks":
                    return "Parks & Recreation";
                case "Safety":
                case "Street Lighting":
                    return "Public Safety Department";
                default:
                    return "General Services";
            }
        }

        private DateTime? CalculateEstimatedCompletion(int priority)
        {
            DateTime baseDate = DateTime.Now;
            switch (priority)
            {
                case 1: // High - 3-5 days
                    return baseDate.AddDays(4);
                case 2: // Medium - 7-14 days
                    return baseDate.AddDays(10);
                case 3: // Low - 14-30 days
                    return baseDate.AddDays(21);
                default:
                    return baseDate.AddDays(14);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear all fields?",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                ClearForm();
            }
        }

        private void ClearForm()
        {
            txtLocation.Clear();
            cmbCategory.SelectedIndex = 0;
            cmbPriority.SelectedIndex = 1;
            txtDescription.Clear();
            lstAttachments.Items.Clear();
            attachedFiles.Clear();
            lblCharCount.Text = "0 / 500 characters";
            lblCharCount.ForeColor = Color.Gray;
        }
    }
}
