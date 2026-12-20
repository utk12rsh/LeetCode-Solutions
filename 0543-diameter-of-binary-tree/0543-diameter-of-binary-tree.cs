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
    public int DiameterOfBinaryTree(TreeNode root) {
        int diameter = 0;
        Height(root, ref diameter);
        return diameter;
    }

    public int Height(TreeNode curr, ref int diameter){
        if(curr == null)
            return 0;

        int left = Height(curr.left,ref diameter);
        int right = Height(curr.right,ref diameter);

        diameter = Math.Max(diameter, left+right);
        return 1 + Math.Max(left, right);
    }
}