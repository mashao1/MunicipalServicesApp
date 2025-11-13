using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServicesApp
{
    public class BSTNode
    {
        public ServiceRequest Data { get; set; }
        public BSTNode Left { get; set; }
        public BSTNode Right { get; set; }

        public BSTNode(ServiceRequest data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    public class BinarySearchTree
    {
        public BSTNode Root { get; private set; }

        public void Insert(ServiceRequest request)
        {
            Root = InsertRec(Root, request);
        }

        private BSTNode InsertRec(BSTNode root, ServiceRequest request)
        {
            if (root == null)
            {
                root = new BSTNode(request);
                return root;
            }

            // Compare by RequestId for BST ordering
            int comparison = string.Compare(request.RequestId, root.Data.RequestId);

            if (comparison < 0)
                root.Left = InsertRec(root.Left, request);
            else if (comparison > 0)
                root.Right = InsertRec(root.Right, request);

            return root;
        }

        public ServiceRequest Search(string requestId)
        {
            return SearchRec(Root, requestId);
        }

        private ServiceRequest SearchRec(BSTNode root, string requestId)
        {
            if (root == null)
                return null;

            int comparison = string.Compare(requestId, root.Data.RequestId);

            if (comparison == 0)
                return root.Data;
            else if (comparison < 0)
                return SearchRec(root.Left, requestId);
            else
                return SearchRec(root.Right, requestId);
        }

        public List<ServiceRequest> InOrderTraversal()
        {
            List<ServiceRequest> result = new List<ServiceRequest>();
            InOrderRec(Root, result);
            return result;
        }

        private void InOrderRec(BSTNode root, List<ServiceRequest> result)
        {
            if (root != null)
            {
                InOrderRec(root.Left, result);
                result.Add(root.Data);
                InOrderRec(root.Right, result);
            }
        }

        public List<ServiceRequest> PreOrderTraversal()
        {
            List<ServiceRequest> result = new List<ServiceRequest>();
            PreOrderRec(Root, result);
            return result;
        }

        private void PreOrderRec(BSTNode root, List<ServiceRequest> result)
        {
            if (root != null)
            {
                result.Add(root.Data);
                PreOrderRec(root.Left, result);
                PreOrderRec(root.Right, result);
            }
        }

        public List<ServiceRequest> PostOrderTraversal()
        {
            List<ServiceRequest> result = new List<ServiceRequest>();
            PostOrderRec(Root, result);
            return result;
        }

        private void PostOrderRec(BSTNode root, List<ServiceRequest> result)
        {
            if (root != null)
            {
                PostOrderRec(root.Left, result);
                PostOrderRec(root.Right, result);
                result.Add(root.Data);
            }
        }
    }
}