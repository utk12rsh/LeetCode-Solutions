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
        if(root == null) return 0;

        int maxDepth = 0;
        Queue<TreeNode> nodes = new Queue<TreeNode>();
        nodes.Enqueue(root);
        while(nodes.Count > 0){
            int processedNodesPerLevel = 0;
            int nodesCountPerLevel = nodes.Count;
            while(processedNodesPerLevel < nodesCountPerLevel){
                TreeNode currNode = nodes.Dequeue();
                if(currNode.left != null) 
                    nodes.Enqueue(currNode.left);
                if(currNode.right != null)
                    nodes.Enqueue(currNode.right); 
                processedNodesPerLevel++;
            }
            maxDepth++;
        }
        return maxDepth;
    }
}