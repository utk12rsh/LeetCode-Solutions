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

        var q = new Queue<(TreeNode, int)>();
        q.Enqueue((root, root.val));

        int count = 0;

        while(q.Count > 0){
            var(curr, maxSeenSoFar) = q.Dequeue();

            if(curr.val >= maxSeenSoFar)
                count++;
            
            if(curr.left != null)
                q.Enqueue((curr.left, Math.Max(curr.left.val, maxSeenSoFar)));
            
            if(curr.right != null)
                q.Enqueue((curr.right, Math.Max(curr.right.val, maxSeenSoFar)));
        }
        return count;
    }
}