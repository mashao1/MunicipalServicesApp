using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class GraphVisualizationForm : Form
    {
        private ServiceRequestManager manager;
        private Panel drawPanel;
        private ListBox lstDepartments;
        private TextBox txtConnections;

        public GraphVisualizationForm()
        {
            InitializeComponent();
            manager = ServiceRequestManager.Instance;
        }

        private void InitializeComponent()
        {
            this.Text = "Department Graph Visualization";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            Label titleLabel = new Label
            {
                Text = "Department Relationship Graph",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Drawing Panel
            drawPanel = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(600, 500),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            drawPanel.Paint += DrawPanel_Paint;

            // Department List
            Label lblDepts = new Label
            {
                Text = "Departments & Request Count:",
                Location = new Point(640, 60),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            lstDepartments = new ListBox
            {
                Location = new Point(640, 90),
                Size = new Size(320, 200),
                Font = new Font("Segoe UI", 9)
            };
            LoadDepartmentStats();

            // Connections
            Label lblConnections = new Label
            {
                Text = "Department Connections:",
                Location = new Point(640, 300),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            txtConnections = new TextBox
            {
                Location = new Point(640, 330),
                Size = new Size(320, 180),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Consolas", 9)
            };
            LoadConnections();

            Button btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(640, 570),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (s, e) => { LoadDepartmentStats(); LoadConnections(); drawPanel.Invalidate(); };

            Button btnClose = new Button
            {
                Text = "Close",
                Location = new Point(860, 570),
                Size = new Size(100, 35),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(titleLabel);
            this.Controls.Add(drawPanel);
            this.Controls.Add(lblDepts);
            this.Controls.Add(lstDepartments);
            this.Controls.Add(lblConnections);
            this.Controls.Add(txtConnections);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(btnClose);
        }

        private void LoadDepartmentStats()
        {
            lstDepartments.Items.Clear();
            var stats = manager.GetDepartmentGraph().GetDepartmentStatistics();

            foreach (var dept in stats)
            {
                lstDepartments.Items.Add($"{dept.Key}: {dept.Value} requests");
            }
        }

        private void LoadConnections()
        {
            txtConnections.Clear();
            var adjacencyList = manager.GetDepartmentGraph().GetAdjacencyList();

            foreach (var dept in adjacencyList.Keys)
            {
                txtConnections.AppendText($"{dept}:\r\n");
                foreach (var connected in adjacencyList[dept])
                {
                    txtConnections.AppendText($"  -> {connected}\r\n");
                }
                txtConnections.AppendText("\r\n");
            }
        }

        private void DrawPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Define department positions in a circular layout
            Dictionary<string, Point> positions = new Dictionary<string, Point>
            {
                ["Waste Management"] = new Point(300, 80),
                ["Public Works"] = new Point(480, 180),
                ["Water & Power"] = new Point(450, 350),
                ["Parks & Recreation"] = new Point(150, 350),
                ["Public Safety"] = new Point(120, 180),
                ["General Services"] = new Point(300, 250)
            };

            // Draw connections first
            var adjacencyList = manager.GetDepartmentGraph().GetAdjacencyList();
            Pen connectionPen = new Pen(Color.LightGray, 2);

            foreach (var dept in adjacencyList.Keys)
            {
                Point start = positions[dept];
                foreach (var connected in adjacencyList[dept])
                {
                    Point end = positions[connected];
                    g.DrawLine(connectionPen, start, end);
                }
            }

            // Draw department nodes
            foreach (var dept in positions.Keys)
            {
                Point pos = positions[dept];
                int radius = 50;

                // Draw circle
                g.FillEllipse(Brushes.LightBlue, pos.X - radius, pos.Y - radius, radius * 2, radius * 2);
                g.DrawEllipse(new Pen(Color.DarkBlue, 3), pos.X - radius, pos.Y - radius, radius * 2, radius * 2);

                // Draw department name
                string deptName = dept.Replace(" & ", "\n& ");
                SizeF textSize = g.MeasureString(deptName, new Font("Segoe UI", 8, FontStyle.Bold));
                g.DrawString(deptName, new Font("Segoe UI", 8, FontStyle.Bold),
                    Brushes.Black, pos.X - textSize.Width / 2, pos.Y - textSize.Height / 2);
            }
        }
    }
}