using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace MunicipalServicesApp
{
    public partial class ServiceRequestStatusForm : Form
    {
        private ServiceRequestManager manager;
        private TextBox txtSearchId;
        private ComboBox cmbCategory;
        private ComboBox cmbStatus;
        private ComboBox cmbSortBy;
        private ListView lvRequests;
        private Panel pnlDetails;
        private Label lblStats;

        public ServiceRequestStatusForm()
        {
            InitializeComponent();

            this.Text = "Service Request Status Tracker";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            manager = ServiceRequestManager.Instance;
            InitializeControls();
            LoadRequests();
            UpdateStatistics();
        }

        // Missing event handler - ADDED
        private void ServiceRequestStatusForm_Load(object sender, EventArgs e)
        {
            // Any initialization code that should run when the form loads
        }

        private void InitializeControls()
        {
            // Title Label
            Label titleLabel = new Label
            {
                Text = "Service Request Status",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Search Panel
            Panel searchPanel = CreateSearchPanel();
            searchPanel.Location = new Point(20, 60);

            // Statistics Panel
            Panel statsPanel = CreateStatisticsPanel();
            statsPanel.Location = new Point(20, 130);

            // ListView for displaying requests
            lvRequests = new ListView
            {
                Location = new Point(20, 200),
                Size = new Size(750, 420),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 9),
                MultiSelect = false
            };

            // Add columns
            lvRequests.Columns.Add("Request ID", 120);
            lvRequests.Columns.Add("Category", 100);
            lvRequests.Columns.Add("Location", 120);
            lvRequests.Columns.Add("Priority", 70);
            lvRequests.Columns.Add("Status", 90);
            lvRequests.Columns.Add("Submitted", 100);
            lvRequests.Columns.Add("Department", 130);

            lvRequests.SelectedIndexChanged += LvRequests_SelectedIndexChanged;

            // Details Panel
            pnlDetails = CreateDetailsPanel();
            pnlDetails.Location = new Point(790, 200);

            // Action Buttons
            Button btnRefresh = new Button
            {
                Text = "Refresh",
                Size = new Size(100, 35),
                Location = new Point(20, 630),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (s, e) => { LoadRequests(); UpdateStatistics(); };

            Button btnViewTree = new Button
            {
                Text = "View BST Structure",
                Size = new Size(150, 35),
                Location = new Point(130, 630),
                BackColor = Color.FromArgb(0, 153, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnViewTree.Click += BtnViewTree_Click;

            Button btnViewGraph = new Button
            {
                Text = "Department Graph",
                Size = new Size(150, 35),
                Location = new Point(290, 630),
                BackColor = Color.FromArgb(255, 140, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnViewGraph.Click += BtnViewGraph_Click;

            Button btnBack = new Button
            {
                Text = "Back to Menu",
                Size = new Size(120, 35),
                Location = new Point(450, 630),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnBack.Click += (s, e) => this.Close();

            // Add all controls
            this.Controls.Add(titleLabel);
            this.Controls.Add(searchPanel);
            this.Controls.Add(statsPanel);
            this.Controls.Add(lvRequests);
            this.Controls.Add(pnlDetails);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(btnViewTree);
            this.Controls.Add(btnViewGraph);
            this.Controls.Add(btnBack);
        }

        private Panel CreateSearchPanel()
        {
            Panel panel = new Panel
            {
                Size = new Size(1150, 60),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSearch = new Label
            {
                Text = "Search by ID:",
                Location = new Point(10, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            txtSearchId = new TextBox
            {
                Location = new Point(100, 17),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9)
            };

            Button btnSearch = new Button
            {
                Text = "Search",
                Location = new Point(260, 15),
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSearch.Click += BtnSearch_Click;

            Label lblCategory = new Label
            {
                Text = "Category:",
                Location = new Point(360, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            cmbCategory = new ComboBox
            {
                Location = new Point(430, 17),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            cmbCategory.Items.AddRange(new object[] { "All", "Sanitation", "Roads", "Utilities", "Parks", "Safety" });
            cmbCategory.SelectedIndex = 0;
            cmbCategory.SelectedIndexChanged += FilterChanged;

            Label lblStatus = new Label
            {
                Text = "Status:",
                Location = new Point(570, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            cmbStatus = new ComboBox
            {
                Location = new Point(625, 17),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            cmbStatus.Items.AddRange(new object[] { "All", "Submitted", "InProgress", "Completed", "Cancelled" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.SelectedIndexChanged += FilterChanged;

            Label lblSort = new Label
            {
                Text = "Sort by:",
                Location = new Point(765, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            cmbSortBy = new ComboBox
            {
                Location = new Point(820, 17),
                Size = new Size(140, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            cmbSortBy.Items.AddRange(new object[] { "Date (Newest)", "Date (Oldest)", "Priority", "Category" });
            cmbSortBy.SelectedIndex = 0;
            cmbSortBy.SelectedIndexChanged += FilterChanged;

            panel.Controls.AddRange(new Control[] {
                lblSearch, txtSearchId, btnSearch,
                lblCategory, cmbCategory,
                lblStatus, cmbStatus,
                lblSort, cmbSortBy
            });

            return panel;
        }

        private Panel CreateStatisticsPanel()
        {
            Panel panel = new Panel
            {
                Size = new Size(1150, 50),
                BackColor = Color.FromArgb(240, 248, 255),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblStats = new Label
            {
                Location = new Point(10, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204)
            };

            panel.Controls.Add(lblStats);
            return panel;
        }

        private Panel CreateDetailsPanel()
        {
            Panel panel = new Panel
            {
                Size = new Size(380, 420),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true
            };

            Label lblTitle = new Label
            {
                Text = "Request Details",
                Location = new Point(10, 10),
                Size = new Size(360, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204)
            };

            Label lblNoSelection = new Label
            {
                Text = "Select a request to view details",
                Location = new Point(10, 50),
                Size = new Size(360, 100),
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Name = "lblNoSelection"
            };

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblNoSelection);

            return panel;
        }

        private void LoadRequests()
        {
            lvRequests.Items.Clear();
            List<ServiceRequest> requests = GetFilteredRequests();

            foreach (var request in requests)
            {
                ListViewItem item = new ListViewItem(request.RequestId);
                item.SubItems.Add(request.Category);
                item.SubItems.Add(request.Location);
                item.SubItems.Add(GetPriorityText(request.Priority));
                item.SubItems.Add(request.Status.ToString());
                item.SubItems.Add(request.SubmittedDate.ToShortDateString());
                item.SubItems.Add(request.AssignedDepartment);
                item.Tag = request;

                // Color code by status
                switch (request.Status)
                {
                    case RequestStatus.Submitted:
                        item.BackColor = Color.LightBlue;
                        break;
                    case RequestStatus.InProgress:
                        item.BackColor = Color.LightYellow;
                        break;
                    case RequestStatus.Completed:
                        item.BackColor = Color.LightGreen;
                        break;
                    case RequestStatus.Cancelled:
                        item.BackColor = Color.LightCoral;
                        break;
                }

                lvRequests.Items.Add(item);
            }
        }

        private List<ServiceRequest> GetFilteredRequests()
        {
            List<ServiceRequest> requests = manager.GetAllRequests();

            // Filter by category
            if (cmbCategory.SelectedItem.ToString() != "All")
            {
                string category = cmbCategory.SelectedItem.ToString();
                requests = requests.Where(r => r.Category == category).ToList();
            }

            // Filter by status
            if (cmbStatus.SelectedItem.ToString() != "All")
            {
                RequestStatus status = (RequestStatus)Enum.Parse(typeof(RequestStatus),
                    cmbStatus.SelectedItem.ToString());
                requests = requests.Where(r => r.Status == status).ToList();
            }

            // Sort
            switch (cmbSortBy.SelectedIndex)
            {
                case 0: // Date (Newest)
                    requests = requests.OrderByDescending(r => r.SubmittedDate).ToList();
                    break;
                case 1: // Date (Oldest)
                    requests = requests.OrderBy(r => r.SubmittedDate).ToList();
                    break;
                case 2: // Priority
                    requests = requests.OrderBy(r => r.Priority).ToList();
                    break;
                case 3: // Category
                    requests = requests.OrderBy(r => r.Category).ToList();
                    break;
            }

            return requests;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchId = txtSearchId.Text.Trim();
            if (string.IsNullOrEmpty(searchId))
            {
                MessageBox.Show("Please enter a Request ID to search.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var request = manager.GetRequestById(searchId);
            if (request != null)
            {
                // Find and select the item in ListView
                foreach (ListViewItem item in lvRequests.Items)
                {
                    if ((item.Tag as ServiceRequest).RequestId == searchId)
                    {
                        item.Selected = true;
                        item.EnsureVisible();
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show($"Request with ID '{searchId}' not found.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            LoadRequests();
        }

        private void LvRequests_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvRequests.SelectedItems.Count > 0)
            {
                ServiceRequest request = lvRequests.SelectedItems[0].Tag as ServiceRequest;
                ShowRequestDetails(request);
            }
        }

        private void ShowRequestDetails(ServiceRequest request)
        {
            pnlDetails.Controls.Clear();

            Label lblTitle = new Label
            {
                Text = "Request Details",
                Location = new Point(10, 10),
                Size = new Size(360, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204)
            };

            int yPos = 50;
            AddDetailLabel(pnlDetails, "Request ID:", request.RequestId, ref yPos);
            AddDetailLabel(pnlDetails, "Category:", request.Category, ref yPos);
            AddDetailLabel(pnlDetails, "Location:", request.Location, ref yPos);
            AddDetailLabel(pnlDetails, "Priority:", GetPriorityText(request.Priority), ref yPos);
            AddDetailLabel(pnlDetails, "Status:", request.Status.ToString(), ref yPos);
            AddDetailLabel(pnlDetails, "Submitted:", request.SubmittedDate.ToString("yyyy-MM-dd HH:mm"), ref yPos);
            AddDetailLabel(pnlDetails, "Department:", request.AssignedDepartment, ref yPos);

            if (request.EstimatedCompletionDate.HasValue)
                AddDetailLabel(pnlDetails, "Est. Completion:",
                    request.EstimatedCompletionDate.Value.ToString("yyyy-MM-dd"), ref yPos);

            // Description
            Label lblDescTitle = new Label
            {
                Text = "Description:",
                Location = new Point(10, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            yPos += 25;

            TextBox txtDesc = new TextBox
            {
                Text = request.Description,
                Location = new Point(10, yPos),
                Size = new Size(350, 80),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9)
            };
            yPos += 90;

            // Update Status Button
            Button btnUpdateStatus = new Button
            {
                Text = "Update Status",
                Location = new Point(10, yPos),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnUpdateStatus.Click += (s, e) => UpdateRequestStatus(request);

            pnlDetails.Controls.Add(lblTitle);
            pnlDetails.Controls.Add(lblDescTitle);
            pnlDetails.Controls.Add(txtDesc);
            pnlDetails.Controls.Add(btnUpdateStatus);
        }

        private void AddDetailLabel(Panel panel, string label, string value, ref int yPos)
        {
            Label lblLabel = new Label
            {
                Text = label,
                Location = new Point(10, yPos),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            Label lblValue = new Label
            {
                Text = value,
                Location = new Point(140, yPos),
                Size = new Size(220, 20),
                Font = new Font("Segoe UI", 9)
            };

            panel.Controls.Add(lblLabel);
            panel.Controls.Add(lblValue);
            yPos += 25;
        }

        private void UpdateRequestStatus(ServiceRequest request)
        {
            Form statusForm = new Form
            {
                Text = "Update Status",
                Size = new Size(350, 200),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblStatus = new Label
            {
                Text = "Select New Status:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            ComboBox cmbNewStatus = new ComboBox
            {
                Location = new Point(20, 50),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbNewStatus.Items.AddRange(Enum.GetNames(typeof(RequestStatus)));
            cmbNewStatus.SelectedItem = request.Status.ToString();

            Button btnSave = new Button
            {
                Text = "Save",
                Location = new Point(120, 100),
                Size = new Size(80, 30),
                DialogResult = DialogResult.OK
            };

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(210, 100),
                Size = new Size(80, 30),
                DialogResult = DialogResult.Cancel
            };

            statusForm.Controls.AddRange(new Control[] { lblStatus, cmbNewStatus, btnSave, btnCancel });

            if (statusForm.ShowDialog() == DialogResult.OK)
            {
                RequestStatus newStatus = (RequestStatus)Enum.Parse(typeof(RequestStatus),
                    cmbNewStatus.SelectedItem.ToString());
                manager.UpdateRequestStatus(request.RequestId, newStatus);
                LoadRequests();
                UpdateStatistics();
                MessageBox.Show("Status updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateStatistics()
        {
            var stats = manager.GetStatistics();
            lblStats.Text = $"Total Requests: {stats["Total"]} | " +
                           $"Submitted: {stats["Submitted"]} | " +
                           $"In Progress: {stats["InProgress"]} | " +
                           $"Completed: {stats["Completed"]} | " +
                           $"Cancelled: {stats["Cancelled"]}";
        }

        private void BtnViewTree_Click(object sender, EventArgs e)
        {
            TreeVisualizationForm treeForm = new TreeVisualizationForm();
            treeForm.ShowDialog();
        }

        private void BtnViewGraph_Click(object sender, EventArgs e)
        {
            GraphVisualizationForm graphForm = new GraphVisualizationForm();
            graphForm.ShowDialog();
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
    }
}
