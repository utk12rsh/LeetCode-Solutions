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
    public int maxPathSum = int.MinValue;
    public int MaxPathSum(TreeNode root) {
        MaxPathSumBinaryTree(root);
        return maxPathSum;
    }

    public int MaxPathSumBinaryTree(TreeNode curr){
        if(curr == null) return 0;

        int left = MaxPathSumBinaryTree(curr.left);
        int right = MaxPathSumBinaryTree(curr.right);

        left = left < 0 ? 0 : left;
        right = right < 0 ? 0 : right;

        if(curr.val + left + right > maxPathSum)
            maxPathSum = curr.val + left + right;
        
        return curr.val + Math.Max(left, right);
    }
}