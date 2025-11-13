using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    /// <summary>
    /// Local Events Form - Part 2 Implementation
    /// Uses advanced data structures: SortedDictionary, HashSet, Queue, Stack
    /// </summary>
    public partial class LocalEventsForm : Form
    {
        // Advanced Data Structures (Part 2 Requirements)
        private SortedDictionary<DateTime, List<Event>> eventsByDate;
        private Dictionary<string, List<Event>> eventsByCategory;
        private HashSet<string> uniqueCategories;
        private Queue<Event> upcomingEventsQueue;
        private Stack<string> searchHistory;

        private ListView lvEvents;
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;
        private Panel pnlDetails;
        private ListBox lstRecommendations;
        private ListBox lstSearchHistory;

        public LocalEventsForm()
        {
            InitializeDataStructures();
            InitializeComponent();
            LoadSampleEvents();
            DisplayEvents();
            UpdateRecommendations();
        }

        private void InitializeDataStructures()
        {
            eventsByDate = new SortedDictionary<DateTime, List<Event>>();
            eventsByCategory = new Dictionary<string, List<Event>>();
            uniqueCategories = new HashSet<string>();
            upcomingEventsQueue = new Queue<Event>();
            searchHistory = new Stack<string>();
        }

        private void InitializeComponent()
        {
            this.Text = "Local Events and Announcements";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            // Title
            Label titleLabel = new Label
            {
                Text = "Local Events & Announcements",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Search Panel
            Panel searchPanel = CreateSearchPanel();
            searchPanel.Location = new Point(20, 60);

            // Events ListView
            lvEvents = new ListView
            {
                Location = new Point(20, 160),
                Size = new Size(750, 450),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 9)
            };
            lvEvents.Columns.Add("Date", 100);
            lvEvents.Columns.Add("Event Name", 200);
            lvEvents.Columns.Add("Category", 120);
            lvEvents.Columns.Add("Location", 150);
            lvEvents.Columns.Add("Status", 80);
            lvEvents.SelectedIndexChanged += LvEvents_SelectedIndexChanged;

            // Right Panel - Details and Recommendations
            Panel rightPanel = CreateRightPanel();
            rightPanel.Location = new Point(790, 160);

            // Buttons
            Button btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(20, 620),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (s, e) => { DisplayEvents(); UpdateRecommendations(); };

            Button btnClearFilters = new Button
            {
                Text = "Clear Filters",
                Location = new Point(130, 620),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(255, 140, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClearFilters.Click += BtnClearFilters_Click;

            Button btnBack = new Button
            {
                Text = "Back to Menu",
                Location = new Point(650, 620),
                Size = new Size(120, 35),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.Click += (s, e) => this.Close();

            // Add controls
            this.Controls.Add(titleLabel);
            this.Controls.Add(searchPanel);
            this.Controls.Add(lvEvents);
            this.Controls.Add(rightPanel);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(btnClearFilters);
            this.Controls.Add(btnBack);
        }

        private Panel CreateSearchPanel()
        {
            Panel panel = new Panel
            {
                Size = new Size(1150, 90),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Search box
            Label lblSearch = new Label
            {
                Text = "Search:",
                Location = new Point(10, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            txtSearch = new TextBox
            {
                Location = new Point(70, 12),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 9)
            };

            Button btnSearch = new Button
            {
                Text = "Search",
                Location = new Point(280, 10),
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSearch.Click += BtnSearch_Click;

            // Category filter
            Label lblCategory = new Label
            {
                Text = "Category:",
                Location = new Point(380, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            cmbCategory = new ComboBox
            {
                Location = new Point(450, 12),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            cmbCategory.Items.Add("All Categories");
            cmbCategory.SelectedIndex = 0;
            cmbCategory.SelectedIndexChanged += (s, e) => DisplayEvents();

            // Date filters
            Label lblFromDate = new Label
            {
                Text = "From:",
                Location = new Point(10, 50),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            dtpFromDate = new DateTimePicker
            {
                Location = new Point(60, 47),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9),
                Value = DateTime.Now
            };
            dtpFromDate.ValueChanged += (s, e) => DisplayEvents();

            Label lblToDate = new Label
            {
                Text = "To:",
                Location = new Point(230, 50),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            dtpToDate = new DateTimePicker
            {
                Location = new Point(260, 47),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9),
                Value = DateTime.Now.AddMonths(3)
            };
            dtpToDate.ValueChanged += (s, e) => DisplayEvents();

            panel.Controls.AddRange(new Control[] {
                lblSearch, txtSearch, btnSearch,
                lblCategory, cmbCategory,
                lblFromDate, dtpFromDate,
                lblToDate, dtpToDate
            });

            return panel;
        }

        private Panel CreateRightPanel()
        {
            Panel panel = new Panel
            {
                Size = new Size(380, 450),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Event Details Section
            Label lblDetails = new Label
            {
                Text = "Event Details",
                Location = new Point(10, 10),
                Size = new Size(360, 25),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204)
            };

            pnlDetails = new Panel
            {
                Location = new Point(10, 40),
                Size = new Size(360, 150),
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblNoSelection = new Label
            {
                Text = "Select an event to view details",
                Location = new Point(10, 50),
                Size = new Size(340, 50),
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Name = "lblNoSelection"
            };
            pnlDetails.Controls.Add(lblNoSelection);

            // Recommendations Section
            Label lblRecommendations = new Label
            {
                Text = "Recommended Events",
                Location = new Point(10, 200),
                Size = new Size(360, 25),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 153, 76)
            };

            lstRecommendations = new ListBox
            {
                Location = new Point(10, 230),
                Size = new Size(360, 90),
                Font = new Font("Segoe UI", 9)
            };
            lstRecommendations.DoubleClick += LstRecommendations_DoubleClick;

            // Search History Section
            Label lblHistory = new Label
            {
                Text = "Recent Searches",
                Location = new Point(10, 330),
                Size = new Size(360, 25),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 140, 0)
            };

            lstSearchHistory = new ListBox
            {
                Location = new Point(10, 360),
                Size = new Size(360, 80),
                Font = new Font("Segoe UI", 9)
            };
            lstSearchHistory.DoubleClick += LstSearchHistory_DoubleClick;

            panel.Controls.AddRange(new Control[] {
                lblDetails, pnlDetails,
                lblRecommendations, lstRecommendations,
                lblHistory, lstSearchHistory
            });

            return panel;
        }

        private void LoadSampleEvents()
        {
            var events = new List<Event>
            {
                new Event("Community Clean-Up Day", "Community", DateTime.Now.AddDays(5), "Central Park", "Help clean our local park", "Active"),
                new Event("Town Hall Meeting", "Government", DateTime.Now.AddDays(10), "City Hall", "Discuss municipal budget", "Active"),
                new Event("Food Festival", "Culture", DateTime.Now.AddDays(15), "Market Square", "Celebrate local cuisine", "Active"),
                new Event("Road Maintenance Notice", "Infrastructure", DateTime.Now.AddDays(3), "Main Street", "Road closure for repairs", "Active"),
                new Event("Public Library Book Sale", "Education", DateTime.Now.AddDays(7), "Public Library", "Annual book sale fundraiser", "Active"),
                new Event("Sports Tournament", "Recreation", DateTime.Now.AddDays(20), "Sports Complex", "Local soccer tournament", "Active"),
                new Event("Health Awareness Workshop", "Health", DateTime.Now.AddDays(12), "Community Center", "Free health screenings", "Active"),
                new Event("Art Exhibition", "Culture", DateTime.Now.AddDays(18), "Art Gallery", "Local artists showcase", "Active"),
                new Event("Water Supply Maintenance", "Infrastructure", DateTime.Now.AddDays(8), "District 5", "Temporary water shutdown", "Active"),
                new Event("Youth Music Concert", "Entertainment", DateTime.Now.AddDays(25), "Amphitheater", "Student performances", "Active"),
                new Event("Farmers Market", "Community", DateTime.Now.AddDays(2), "Town Square", "Weekly farmers market", "Active"),
                new Event("Recycling Drive", "Environment", DateTime.Now.AddDays(14), "Civic Center", "Bring recyclables", "Active"),
                new Event("Senior Citizens Lunch", "Community", DateTime.Now.AddDays(6), "Community Hall", "Free lunch for seniors", "Active"),
                new Event("Business Development Seminar", "Education", DateTime.Now.AddDays(22), "Conference Center", "Entrepreneurship workshop", "Active"),
                new Event("Christmas Parade", "Culture", DateTime.Now.AddDays(30), "Main Street", "Annual holiday parade", "Active")
            };

            foreach (var evt in events)
            {
                AddEvent(evt);
            }
        }

        private void AddEvent(Event evt)
        {
            // Add to SortedDictionary by date
            if (!eventsByDate.ContainsKey(evt.Date.Date))
                eventsByDate[evt.Date.Date] = new List<Event>();
            eventsByDate[evt.Date.Date].Add(evt);

            // Add to Dictionary by category
            if (!eventsByCategory.ContainsKey(evt.Category))
                eventsByCategory[evt.Category] = new List<Event>();
            eventsByCategory[evt.Category].Add(evt);

            // Add category to HashSet
            if (uniqueCategories.Add(evt.Category))
            {
                if (!cmbCategory.Items.Contains(evt.Category))
                    cmbCategory.Items.Add(evt.Category);
            }

            // Add to Queue if upcoming
            if (evt.Date >= DateTime.Now)
                upcomingEventsQueue.Enqueue(evt);
        }

        private void DisplayEvents()
        {
            lvEvents.Items.Clear();

            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date;
            string selectedCategory = cmbCategory.SelectedItem?.ToString();

            // Get events from SortedDictionary (already sorted by date)
            var filteredEvents = new List<Event>();

            foreach (var kvp in eventsByDate)
            {
                if (kvp.Key >= fromDate && kvp.Key <= toDate)
                {
                    foreach (var evt in kvp.Value)
                    {
                        if (selectedCategory == "All Categories" || evt.Category == selectedCategory)
                        {
                            filteredEvents.Add(evt);
                        }
                    }
                }
            }

            // Display events
            foreach (var evt in filteredEvents)
            {
                ListViewItem item = new ListViewItem(evt.Date.ToShortDateString());
                item.SubItems.Add(evt.Name);
                item.SubItems.Add(evt.Category);
                item.SubItems.Add(evt.Location);
                item.SubItems.Add(evt.Status);
                item.Tag = evt;

                // Color code by category
                item.BackColor = GetCategoryColor(evt.Category);

                lvEvents.Items.Add(item);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Please enter a search term.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Add to search history (Stack)
            searchHistory.Push(searchTerm);
            UpdateSearchHistory();

            // Search through all events
            lvEvents.Items.Clear();
            var results = new List<Event>();

            foreach (var kvp in eventsByDate)
            {
                foreach (var evt in kvp.Value)
                {
                    if (evt.Name.ToLower().Contains(searchTerm.ToLower()) ||
                        evt.Description.ToLower().Contains(searchTerm.ToLower()) ||
                        evt.Location.ToLower().Contains(searchTerm.ToLower()))
                    {
                        results.Add(evt);
                    }
                }
            }

            // Display results
            foreach (var evt in results)
            {
                ListViewItem item = new ListViewItem(evt.Date.ToShortDateString());
                item.SubItems.Add(evt.Name);
                item.SubItems.Add(evt.Category);
                item.SubItems.Add(evt.Location);
                item.SubItems.Add(evt.Status);
                item.Tag = evt;
                item.BackColor = GetCategoryColor(evt.Category);
                lvEvents.Items.Add(item);
            }

            // Update recommendations based on search
            UpdateRecommendations(searchTerm);

            if (results.Count == 0)
            {
                MessageBox.Show($"No events found matching '{searchTerm}'.", "Search Results",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateSearchHistory()
        {
            lstSearchHistory.Items.Clear();
            var historyList = searchHistory.ToList();

            for (int i = 0; i < Math.Min(5, historyList.Count); i++)
            {
                lstSearchHistory.Items.Add($"🔍 {historyList[i]}");
            }
        }

        private void UpdateRecommendations(string searchTerm = "")
        {
            lstRecommendations.Items.Clear();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                // Recommend based on search category
                var recommendations = new List<Event>();

                foreach (var kvp in eventsByCategory)
                {
                    foreach (var evt in kvp.Value)
                    {
                        if (evt.Category.ToLower().Contains(searchTerm.ToLower()) ||
                            evt.Name.ToLower().Contains(searchTerm.ToLower()))
                        {
                            if (!recommendations.Contains(evt))
                                recommendations.Add(evt);
                        }
                    }
                }

                foreach (var evt in recommendations.Take(5))
                {
                    lstRecommendations.Items.Add($"⭐ {evt.Name} ({evt.Date.ToShortDateString()})");
                }
            }
            else
            {
                // Show upcoming events from Queue
                var upcomingList = upcomingEventsQueue.ToList();
                foreach (var evt in upcomingList.Take(5))
                {
                    lstRecommendations.Items.Add($"📅 {evt.Name} ({evt.Date.ToShortDateString()})");
                }
            }
        }

        private void LvEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvEvents.SelectedItems.Count > 0)
            {
                Event evt = lvEvents.SelectedItems[0].Tag as Event;
                ShowEventDetails(evt);
            }
        }

        private void ShowEventDetails(Event evt)
        {
            pnlDetails.Controls.Clear();

            int yPos = 10;

            AddDetailLabel("Event:", evt.Name, ref yPos);
            AddDetailLabel("Date:", evt.Date.ToString("dddd, MMMM dd, yyyy"), ref yPos);
            AddDetailLabel("Category:", evt.Category, ref yPos);
            AddDetailLabel("Location:", evt.Location, ref yPos);
            AddDetailLabel("Status:", evt.Status, ref yPos);

            Label lblDesc = new Label
            {
                Text = "Description:",
                Location = new Point(10, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            pnlDetails.Controls.Add(lblDesc);
            yPos += 25;

            TextBox txtDesc = new TextBox
            {
                Text = evt.Description,
                Location = new Point(10, yPos),
                Size = new Size(330, 60),
                Multiline = true,
                ReadOnly = true,
                Font = new Font("Segoe UI", 9)
            };
            pnlDetails.Controls.Add(txtDesc);
        }

        private void AddDetailLabel(string label, string value, ref int yPos)
        {
            Label lblLabel = new Label
            {
                Text = label,
                Location = new Point(10, yPos),
                Size = new Size(80, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            Label lblValue = new Label
            {
                Text = value,
                Location = new Point(100, yPos),
                Size = new Size(240, 20),
                Font = new Font("Segoe UI", 9)
            };

            pnlDetails.Controls.Add(lblLabel);
            pnlDetails.Controls.Add(lblValue);
            yPos += 25;
        }

        private void LstRecommendations_DoubleClick(object sender, EventArgs e)
        {
            if (lstRecommendations.SelectedItem != null)
            {
                string selected = lstRecommendations.SelectedItem.ToString();
                string eventName = selected.Substring(selected.IndexOf(' ') + 1);
                eventName = eventName.Substring(0, eventName.LastIndexOf('(') - 1);

                // Find and display the event
                foreach (ListViewItem item in lvEvents.Items)
                {
                    Event evt = item.Tag as Event;
                    if (evt.Name == eventName)
                    {
                        item.Selected = true;
                        item.EnsureVisible();
                        break;
                    }
                }
            }
        }

        private void LstSearchHistory_DoubleClick(object sender, EventArgs e)
        {
            if (lstSearchHistory.SelectedItem != null)
            {
                string selected = lstSearchHistory.SelectedItem.ToString();
                string searchTerm = selected.Substring(selected.IndexOf(' ') + 1);
                txtSearch.Text = searchTerm;
                BtnSearch_Click(sender, e);
            }
        }

        private void BtnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbCategory.SelectedIndex = 0;
            dtpFromDate.Value = DateTime.Now;
            dtpToDate.Value = DateTime.Now.AddMonths(3);
            DisplayEvents();
            UpdateRecommendations();
        }

        private Color GetCategoryColor(string category)
        {
            switch (category)
            {
                case "Community": return Color.LightBlue;
                case "Government": return Color.LightGreen;
                case "Culture": return Color.LightPink;
                case "Infrastructure": return Color.LightGray;
                case "Education": return Color.LightYellow;
                case "Recreation": return Color.LightCyan;
                case "Health": return Color.LightSalmon;
                case "Entertainment": return Color.Lavender;
                case "Environment": return Color.PaleGreen;
                default: return Color.White;
            }
        }
    }

    /// <summary>
    /// Event data model
    /// </summary>
    public class Event
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public Event(string name, string category, DateTime date, string location, string description, string status)
        {
            Name = name;
            Category = category;
            Date = date;
            Location = location;
            Description = description;
            Status = status;
        }
    }
}
