using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment7._3._1
{
    internal class TreeNode
    {
        public int Value { get; set; }
        public TreeNode Left { get; set; }
        public TreeNode Right { get; set; }

        //constructore 
        public TreeNode(int value)
        {
            Value = value;
            Left = null;
            Right = null;
        }

    }

    class BST
    {
        public TreeNode Root { get; set; }
        public BST()
        {
            Root = null;
        }

        //method to search for a value in the BST
        public TreeNode SearchBST(TreeNode node, int value)
        {
            while (node != null)
            {
                if (value == node.Value) return node;
                node = value < node.Value ? node.Left : node.Right;
            }
            return null;
        }
    }
}
