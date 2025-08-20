namespace Assignment7._3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //root = new TreeNode<int>(4);

            var bst = new BST();
            // Adding nodes to the BST
            bst.Root = new TreeNode(4);
            bst.Root.Left = new TreeNode(2);
            bst.Root.Right = new TreeNode(6);
            bst.Root.Left.Left = new TreeNode(1);
            bst.Root.Left.Right = new TreeNode(3);

            //search for a value in the BST
            int searchValue = 5;
            TreeNode result = bst.SearchBST(bst.Root, searchValue);

            if (result != null)
            {
                Console.WriteLine($"Value {result.Value} found in the BST.");
            }
            else
            {
                Console.WriteLine("Value not found in the BST.");
            }

        }
    }
}
