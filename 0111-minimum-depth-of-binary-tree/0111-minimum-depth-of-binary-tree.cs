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
    public int MinDepth(TreeNode root) {
        if(root == null)
            return 0;
        
        var q = new Queue<(TreeNode, int)>();
        q.Enqueue((root, 1));

        int minDepth = int.MaxValue;

        while(q.Count > 0){
            var(curr, depth) = q.Dequeue();

            if(curr.left == null && curr.right == null)
                minDepth = Math.Min(minDepth, depth);
            
            if(curr.left != null)
                q.Enqueue((curr.left, depth + 1));
            
            if(curr.right != null)
                q.Enqueue((curr.right, depth + 1));
        }

        return minDepth;
    }
}