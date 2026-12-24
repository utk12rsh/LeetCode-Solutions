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

        return rootSerialized.Contains(subRootSerialized);
    }

    public string SerializeTree(TreeNode curr, StringBuilder sb){
        if(curr == null){
            sb.Append('#');
            return sb.ToString();
        }
        
        sb.Append('@');
        sb.Append(curr.val.ToString());
        sb.Append('@');

        SerializeTree(curr.left, sb);
        SerializeTree(curr.right, sb);

        return sb.ToString();
    }
}