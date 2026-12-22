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
        
        var q = new Queue<TreeNode>();
        int depth = 0;

        q.Enqueue(root);

        while(q.Count > 0){
            int currLevelNodesCount = q.Count;
            int currLevelProcessedNodesCount = 0;

            while(currLevelProcessedNodesCount < currLevelNodesCount){
                TreeNode curr = q.Dequeue();

                if(curr.left != null)
                    q.Enqueue(curr.left);
                

                if(curr.right != null)
                    q.Enqueue(curr.right);
                
                currLevelProcessedNodesCount++;
            }

            depth++;
        }

        return depth;
    }
}