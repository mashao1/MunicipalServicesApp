using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServicesApp
{
    public class ServiceRequestManager
    {
        private static ServiceRequestManager instance;
        private BinarySearchTree bst;
        private MinHeap priorityHeap;
        private Graph departmentGraph;
        private List<ServiceRequest> allRequests;

        private ServiceRequestManager()
        {
            bst = new BinarySearchTree();
            priorityHeap = new MinHeap();
            departmentGraph = new Graph();
            allRequests = new List<ServiceRequest>();
            GenerateSampleData();
        }

        public static ServiceRequestManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new ServiceRequestManager();
                return instance;
            }
        }

        public void AddRequest(ServiceRequest request)
        {
            allRequests.Add(request);
            bst.Insert(request);
            priorityHeap.Insert(request);
            departmentGraph.AddRequestToDepartment(request);
        }

        public ServiceRequest GetRequestById(string requestId)
        {
            return bst.Search(requestId);
        }

        public List<ServiceRequest> GetAllRequests()
        {
            return new List<ServiceRequest>(allRequests);
        }

        public List<ServiceRequest> GetAllRequestsSorted()
        {
            return bst.InOrderTraversal();
        }

        public List<ServiceRequest> GetPriorityRequests()
        {
            return priorityHeap.GetAll();
        }

        public void UpdateRequestStatus(string requestId, RequestStatus newStatus)
        {
            var request = GetRequestById(requestId);
            if (request != null)
            {
                request.Status = newStatus;
            }
        }

        public Dictionary<string, int> GetStatistics()
        {
            var stats = new Dictionary<string, int>
            {
                ["Total"] = allRequests.Count,
                ["Submitted"] = allRequests.Count(r => r.Status == RequestStatus.Submitted),
                ["InProgress"] = allRequests.Count(r => r.Status == RequestStatus.InProgress),
                ["Completed"] = allRequests.Count(r => r.Status == RequestStatus.Completed),
                ["Cancelled"] = allRequests.Count(r => r.Status == RequestStatus.Cancelled)
            };
            return stats;
        }

        public Graph GetDepartmentGraph()
        {
            return departmentGraph;
        }

        private void GenerateSampleData()
        {
            // Generate sample requests for testing
            var sampleRequests = new List<ServiceRequest>
            {
                new ServiceRequest
                {
                    Location = "123 Main St",
                    Category = "Sanitation",
                    Description = "Overflowing garbage bins",
                    Priority = 1
                },
                new ServiceRequest
                {
                    Location = "456 Oak Ave",
                    Category = "Roads",
                    Description = "Large pothole on main road",
                    Priority = 1
                },
                new ServiceRequest
                {
                    Location = "789 Pine Rd",
                    Category = "Utilities",
                    Description = "Water leak reported",
                    Priority = 2
                },
                new ServiceRequest
                {
                    Location = "321 Elm St",
                    Category = "Parks",
                    Description = "Broken playground equipment",
                    Priority = 3
                },
                new ServiceRequest
                {
                    Location = "654 Maple Dr",
                    Category = "Safety",
                    Description = "Streetlight not working",
                    Priority = 2
                }
            };

            foreach (var request in sampleRequests)
            {
                AddRequest(request);
            }

            // Update some statuses for variety
            if (allRequests.Count > 1)
                allRequests[1].Status = RequestStatus.InProgress;
            if (allRequests.Count > 3)
                allRequests[3].Status = RequestStatus.Completed;
        }
    }
}
