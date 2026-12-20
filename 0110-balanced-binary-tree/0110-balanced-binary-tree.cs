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
    public bool IsBalanced(TreeNode root) {
        int result = Height(root);
        if(result == -1)
            return false;
        else
            return true;
    }

    public int Height(TreeNode curr){
        if(curr == null){
            return 0;
        }

        int left = Height(curr.left);
        int right = Height(curr.right);

        if(left == -1 || right == -1)
            return -1;

        if(Math.Abs(left-right) > 1)
            return -1;

        return 1 + Math.Max(left, right);
    }
}