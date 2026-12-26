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
    public int GoodNodes(TreeNode root) {
        if(root == null)
            return 0;
        int count = 0;
        int maxSeenSoFar = root.val;
        return CountGoodNodes(root, ref count, maxSeenSoFar);
    }

    public int CountGoodNodes(TreeNode curr, ref int count, int maxSeenSoFar){
        if(curr == null)
            return 0;
        
        if(curr.val >= maxSeenSoFar){
            count++;
            maxSeenSoFar = curr.val;
        }

        CountGoodNodes(curr.left, ref count, maxSeenSoFar);
        CountGoodNodes(curr.right, ref count, maxSeenSoFar);

        return count;
    }
}