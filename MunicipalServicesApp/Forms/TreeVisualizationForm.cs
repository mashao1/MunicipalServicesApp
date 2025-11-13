using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class TreeVisualizationForm : Form
    {
        private ServiceRequestManager manager;
        private TreeView treeView;
        private TextBox txtTraversal;

        public TreeVisualizationForm()
        {
            InitializeComponent();

            this.Text = "Binary Search Tree Structure";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            manager = ServiceRequestManager.Instance;
            InitializeControls();
            BuildTreeView();
        }

        // Missing event handler - ADDED
        private void TreeVisualizationForm_Load(object sender, EventArgs e)
        {
            // Any initialization code that should run when the form loads
        }

        private void InitializeControls()
        {
            // Title
            Label titleLabel = new Label
            {
                Text = "Service Requests - BST Visualization",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Tree View
            treeView = new TreeView
            {
                Location = new Point(20, 60),
                Size = new Size(850, 350),
                Font = new Font("Segoe UI", 9),
                BackColor = Color.White
            };

            // Traversal Results Label
            Label lblTraversal = new Label
            {
                Text = "Tree Traversals:",
                Location = new Point(20, 420),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            // Traversal TextBox
            txtTraversal = new TextBox
            {
                Location = new Point(20, 450),
                Size = new Size(850, 100),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Consolas", 9),
                BackColor = Color.White
            };

            // Buttons
            Button btnInOrder = new Button
            {
                Text = "In-Order",
                Location = new Point(20, 560),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnInOrder.Click += (s, e) => ShowTraversal("In-Order");

            Button btnPreOrder = new Button
            {
                Text = "Pre-Order",
                Location = new Point(130, 560),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(0, 153, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnPreOrder.Click += (s, e) => ShowTraversal("Pre-Order");

            Button btnPostOrder = new Button
            {
                Text = "Post-Order",
                Location = new Point(240, 560),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(255, 140, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnPostOrder.Click += (s, e) => ShowTraversal("Post-Order");

            Button btnClose = new Button
            {
                Text = "Close",
                Location = new Point(770, 560),
                Size = new Size(100, 35),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => this.Close();

            // Add controls
            this.Controls.Add(titleLabel);
            this.Controls.Add(treeView);
            this.Controls.Add(lblTraversal);
            this.Controls.Add(txtTraversal);
            this.Controls.Add(btnInOrder);
            this.Controls.Add(btnPreOrder);
            this.Controls.Add(btnPostOrder);
            this.Controls.Add(btnClose);
        }

        private void BuildTreeView()
        {
            treeView.Nodes.Clear();

            // Get all requests sorted
            var requests = manager.GetAllRequestsSorted();

            if (requests.Count == 0)
            {
                treeView.Nodes.Add("No service requests available");
                return;
            }

            // Create root node
            TreeNode rootNode = new TreeNode("Service Requests BST")
            {
                ForeColor = Color.DarkBlue,
                NodeFont = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            // Add requests grouped by category
            Dictionary<string, TreeNode> categoryNodes = new Dictionary<string, TreeNode>();

            foreach (var request in requests)
            {
                if (!categoryNodes.ContainsKey(request.Category))
                {
                    TreeNode categoryNode = new TreeNode(request.Category)
                    {
                        ForeColor = Color.DarkGreen,
                        NodeFont = new Font("Segoe UI", 9, FontStyle.Bold)
                    };
                    categoryNodes[request.Category] = categoryNode;
                    rootNode.Nodes.Add(categoryNode);
                }

                // Create request node
                TreeNode requestNode = new TreeNode(
                    $"{request.RequestId} - {request.Location} ({request.Status})")
                {
                    Tag = request
                };

                // Color by status
                switch (request.Status)
                {
                    case RequestStatus.Submitted:
                        requestNode.ForeColor = Color.Blue;
                        break;
                    case RequestStatus.InProgress:
                        requestNode.ForeColor = Color.Orange;
                        break;
                    case RequestStatus.Completed:
                        requestNode.ForeColor = Color.Green;
                        break;
                    case RequestStatus.Cancelled:
                        requestNode.ForeColor = Color.Red;
                        break;
                }

                // Add details as child nodes
                requestNode.Nodes.Add($"Priority: {GetPriorityText(request.Priority)}");
                requestNode.Nodes.Add($"Department: {request.AssignedDepartment}");
                requestNode.Nodes.Add($"Submitted: {request.SubmittedDate.ToShortDateString()}");
                requestNode.Nodes.Add($"Description: {request.Description}");

                categoryNodes[request.Category].Nodes.Add(requestNode);
            }

            treeView.Nodes.Add(rootNode);
            rootNode.Expand();
        }

        private void ShowTraversal(string type)
        {
            var requests = manager.GetAllRequestsSorted();

            txtTraversal.Clear();
            txtTraversal.AppendText($"=== {type} Traversal ===\r\n\r\n");

            if (requests.Count == 0)
            {
                txtTraversal.AppendText("No requests to display.\r\n");
                return;
            }

            switch (type)
            {
                case "In-Order":
                    txtTraversal.AppendText("Requests sorted by priority and submission date:\r\n\r\n");
                    foreach (var request in requests)
                    {
                        txtTraversal.AppendText($"[{request.RequestId}] {request.Category} - " +
                            $"{request.Location} | Priority: {GetPriorityText(request.Priority)} | " +
                            $"Status: {request.Status}\r\n");
                    }
                    break;

                case "Pre-Order":
                    txtTraversal.AppendText("Root-Left-Right traversal pattern:\r\n\r\n");
                    var categories = new HashSet<string>();
                    foreach (var request in requests)
                    {
                        if (!categories.Contains(request.Category))
                        {
                            categories.Add(request.Category);
                            txtTraversal.AppendText($"\n[{request.Category}]\n");
                        }
                        txtTraversal.AppendText($"  -> {request.RequestId} ({request.Status})\r\n");
                    }
                    break;

                case "Post-Order":
                    txtTraversal.AppendText("Left-Right-Root traversal pattern:\r\n\r\n");
                    Dictionary<string, List<ServiceRequest>> grouped = new Dictionary<string, List<ServiceRequest>>();
                    foreach (var request in requests)
                    {
                        if (!grouped.ContainsKey(request.Category))
                            grouped[request.Category] = new List<ServiceRequest>();
                        grouped[request.Category].Add(request);
                    }

                    foreach (var category in grouped.Keys)
                    {
                        foreach (var request in grouped[category])
                        {
                            txtTraversal.AppendText($"  -> {request.RequestId} ({request.Status})\r\n");
                        }
                        txtTraversal.AppendText($"[{category}]\n\n");
                    }
                    break;
            }

            txtTraversal.AppendText($"\r\nTotal Requests: {requests.Count}\r\n");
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