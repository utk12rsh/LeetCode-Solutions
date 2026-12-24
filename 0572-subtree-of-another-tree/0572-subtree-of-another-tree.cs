/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution {
    public bool IsSubtree(TreeNode root, TreeNode subRoot) {
        string rootSerialized = SerializeTree(root, new StringBuilder());
        string subRootSerialized = SerializeTree(subRoot, new StringBuilder());
        Console.WriteLine(rootSerialized);
        Console.WriteLine(subRootSerialized);
        return rootSerialized.Contains(subRootSerialized);
    }

    public string SerializeTree(TreeNode curr, StringBuilder sb){
        var s = new Stack<TreeNode>();
        s.Push(curr);

        while(s.Count > 0){
            var temp = s.Pop();
            sb.Append('@');
            sb.Append(temp.val.ToString());
            sb.Append('@');

            if(temp.right != null)
                s.Push(temp.right);
            else
                sb.Append("#r");
            
            if(temp.left != null)
                s.Push(temp.left);
            else
                sb.Append("#l");
        }
        return sb.ToString();
    }
}