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
    public bool IsSameTree(TreeNode p, TreeNode q) {
        var queue = new Queue<TreeNode?>();
        
        queue.Enqueue(p);
        queue.Enqueue(q);

        while(queue.Count > 0){
            TreeNode? pCurr = queue.Dequeue();
            TreeNode? qCurr = queue.Dequeue();

            if(pCurr == null && qCurr == null)
                continue;
            
            if(pCurr == null || qCurr == null)
                return false;
            
            if(pCurr.val != qCurr.val)
                return false;

            queue.Enqueue(pCurr.left);
            queue.Enqueue(qCurr.left);
            queue.Enqueue(pCurr.right);
            queue.Enqueue(qCurr.right);
        }

        return true;
    }
}