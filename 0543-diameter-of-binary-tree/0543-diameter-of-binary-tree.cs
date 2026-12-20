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
    int diameter = 0;
    public int DiameterOfBinaryTree(TreeNode root) {
        Height(root);
        return diameter;
    }

    public int Height(TreeNode curr){
        if(curr == null)
            return 0;

        int left = Height(curr.left);
        int right = Height(curr.right);

        diameter = Math.Max(diameter, left+right);

        return 1 + Math.Max(left, right);
    }
}