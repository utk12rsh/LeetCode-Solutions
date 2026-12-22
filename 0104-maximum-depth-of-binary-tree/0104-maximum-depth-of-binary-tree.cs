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
        
        var s = new Stack<(TreeNode, int)>();
        s.Push((root, 1));
        int maxDepth = 0;

        while(s.Count > 0){
            var (curr, depth) = s.Pop();
            maxDepth = Math.Max(maxDepth, depth);

            if(curr.right != null)
                s.Push((curr.right, depth+1));
            
            if(curr.left != null)
                s.Push((curr.left, depth+1));
        }

        return maxDepth;
    }
}