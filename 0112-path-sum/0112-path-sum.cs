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
    public bool HasPathSum(TreeNode root, int targetSum) {
        bool result = HasPathSum(root, targetSum, 0);
        return result;
    }

    public bool HasPathSum(TreeNode curr, int targetSum, int sum){
        if(curr == null) return false;

        sum += curr.val;

        if(curr.left == null && curr.right == null){
            return sum == targetSum;
        }

        bool leftSubtreeHasSum = HasPathSum(curr.left, targetSum, sum);
        bool rightSubtreeHasSum = HasPathSum(curr.right, targetSum, sum);

        return leftSubtreeHasSum || rightSubtreeHasSum;
    }
}