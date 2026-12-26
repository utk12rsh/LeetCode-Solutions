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
        
        var s = new Stack<(TreeNode, int)>();
        s.Push((root, root.val));

        int count = 0;

        while(s.Count > 0){
            var(curr, maxSeenSoFar) = s.Pop();
            
            if(curr.val >= maxSeenSoFar)
                count++;
            
            if(curr.right != null)
                s.Push((curr.right, Math.Max(curr.right.val, maxSeenSoFar)));
            
            if(curr.left != null)
                s.Push((curr.left, Math.Max(curr.left.val, maxSeenSoFar)));
        }
        return count;
    }
}