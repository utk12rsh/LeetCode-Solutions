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
        var pStack = new Stack<TreeNode?>();
        var qStack = new Stack<TreeNode?>();

        PreOrderOfP(p, pStack);
        PreOrderOfQ(q, qStack);

        if(pStack.Count != qStack.Count)
            return false;

        while(pStack.Count > 0){
            TreeNode? pCurr = pStack.Pop();
            TreeNode? qCurr = qStack.Pop();

            if(pCurr == null && qCurr == null)
                continue;
            
            if(pCurr == null || qCurr == null)
                return false;
            
            if(pCurr.val != qCurr.val)
                return false;
        }

        return true;
    }

    public void PreOrderOfP(TreeNode p, Stack<TreeNode?> pStack){
        if(p == null){
            pStack.Push(p);
            return;
        }

        pStack.Push(p);
        PreOrderOfP(p.left, pStack);
        PreOrderOfP(p.right, pStack);
    }

    public void PreOrderOfQ(TreeNode q, Stack<TreeNode?> qStack){
        if(q == null){
            qStack.Push(q);
            return;
        }

        qStack.Push(q);
        PreOrderOfQ(q.left, qStack);
        PreOrderOfQ(q.right, qStack);
    }
}