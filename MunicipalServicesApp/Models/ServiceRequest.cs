using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServicesApp
{
    public class ServiceRequest
    {
        public string RequestId { get; set; }
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; } // 1 = High, 2 = Medium, 3 = Low
        public RequestStatus Status { get; set; }
        public DateTime SubmittedDate { get; set; }
        public DateTime? EstimatedCompletionDate { get; set; }
        public string AssignedDepartment { get; set; }
        public List<string> AttachedFiles { get; set; }

        public ServiceRequest()
        {
            RequestId = GenerateRequestId();
            SubmittedDate = DateTime.Now;
            Status = RequestStatus.Submitted;
            AttachedFiles = new List<string>();
            AssignDepartment();
        }

        private string GenerateRequestId()
        {
            return "REQ" + DateTime.Now.ToString("yyyyMMddHHmmss") +
                   new Random().Next(1000, 9999);
        }

        private void AssignDepartment()
        {
            // Auto-assign department based on category
            switch (Category)
            {
                case "Sanitation":
                    AssignedDepartment = "Waste Management";
                    break;
                case "Roads":
                    AssignedDepartment = "Public Works";
                    break;
                case "Utilities":
                    AssignedDepartment = "Water & Power";
                    break;
                case "Parks":
                    AssignedDepartment = "Parks & Recreation";
                    break;
                case "Safety":
                    AssignedDepartment = "Public Safety";
                    break;
                default:
                    AssignedDepartment = "General Services";
                    break;
            }

            // Set estimated completion based on priority
            int daysToAdd = Priority == 1 ? 7 : Priority == 2 ? 14 : 30;
            EstimatedCompletionDate = SubmittedDate.AddDays(daysToAdd);
        }

        public int CompareTo(ServiceRequest other)
        {
            // Compare by priority first, then by date
            int priorityCompare = this.Priority.CompareTo(other.Priority);
            if (priorityCompare != 0)
                return priorityCompare;

            return this.SubmittedDate.CompareTo(other.SubmittedDate);
        }
    }
}