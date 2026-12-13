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
        if(root == null)
            return false;
        
        var stack = new Stack<(TreeNode, int)>();
        stack.Push((root, root.val));

        while(stack.Count > 0){
            var(curr, sum) = stack.Pop();

            if(curr.left == null && curr.right == null){
                if(sum == targetSum){
                    return true;
                }
            }

            if(curr.right != null)
                stack.Push((curr.right, sum + curr.right.val));
            
            if(curr.left != null)
                stack.Push((curr.left, sum + curr.left.val));
        }

        return false;
    }
}