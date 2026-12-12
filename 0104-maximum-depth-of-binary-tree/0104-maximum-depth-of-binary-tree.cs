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
    public int MaxDepth(TreeNode root) {
        if(root == null)
            return 0;
        
        int maxDepth = 0; 
        int depth = 0;
        MaxDepth(ref maxDepth, ref depth, root);
        return maxDepth;
    }

    public void MaxDepth(ref int maxDepth, ref int depth, TreeNode curr){
        if(curr == null){
            if(depth > maxDepth){
                maxDepth = depth;
            }
            return;
        }
        depth++;
        MaxDepth(ref maxDepth, ref depth, curr.left);
        MaxDepth(ref maxDepth, ref depth, curr.right);
        depth--;
    }
}