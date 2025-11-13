using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServicesApp
{
    public class Graph
    {
        private Dictionary<string, List<string>> adjacencyList;
        private Dictionary<string, List<ServiceRequest>> departmentRequests;

        public Graph()
        {
            adjacencyList = new Dictionary<string, List<string>>();
            departmentRequests = new Dictionary<string, List<ServiceRequest>>();
            InitializeDepartments();
        }

        private void InitializeDepartments()
        {
            // Define department relationships
            string[] departments = {
                "Waste Management",
                "Public Works",
                "Water & Power",
                "Parks & Recreation",
                "Public Safety",
                "General Services"
            };

            foreach (var dept in departments)
            {
                adjacencyList[dept] = new List<string>();
                departmentRequests[dept] = new List<ServiceRequest>();
            }

            // Define connections (departments that collaborate)
            AddEdge("Waste Management", "Public Works");
            AddEdge("Public Works", "Water & Power");
            AddEdge("Water & Power", "General Services");
            AddEdge("Parks & Recreation", "Public Works");
            AddEdge("Public Safety", "General Services");
            AddEdge("Public Safety", "Public Works");
        }

        public void AddEdge(string dept1, string dept2)
        {
            if (!adjacencyList[dept1].Contains(dept2))
                adjacencyList[dept1].Add(dept2);

            if (!adjacencyList[dept2].Contains(dept1))
                adjacencyList[dept2].Add(dept1);
        }

        public void AddRequestToDepartment(ServiceRequest request)
        {
            if (departmentRequests.ContainsKey(request.AssignedDepartment))
            {
                departmentRequests[request.AssignedDepartment].Add(request);
            }
        }

        public List<string> GetConnectedDepartments(string department)
        {
            return adjacencyList.ContainsKey(department)
                ? adjacencyList[department]
                : new List<string>();
        }

        public Dictionary<string, int> GetDepartmentStatistics()
        {
            var stats = new Dictionary<string, int>();
            foreach (var dept in departmentRequests.Keys)
            {
                stats[dept] = departmentRequests[dept].Count;
            }
            return stats;
        }

        public Dictionary<string, List<string>> GetAdjacencyList()
        {
            return adjacencyList;
        }

        public List<ServiceRequest> GetRequestsByDepartment(string department)
        {
            return departmentRequests.ContainsKey(department)
                ? departmentRequests[department]
                : new List<ServiceRequest>();
        }
    }
}
