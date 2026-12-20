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
        var s = new Stack<TreeNode?>();
        s.Push(q);
        s.Push(p);

        while(s.Count > 0){
            TreeNode? pCurr = s.Pop();
            TreeNode? qCurr = s.Pop();

            if(pCurr == null && qCurr == null)
                continue;
            
            if(pCurr == null || qCurr == null)
                return false;
            
            if(pCurr.val != qCurr.val)
                return false;
            
            s.Push(qCurr.left);
            s.Push(pCurr.left);
            s.Push(qCurr.right);
            s.Push(pCurr.right);
        }

        return true;
    }
}