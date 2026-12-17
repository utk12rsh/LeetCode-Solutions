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
    public bool IsSymmetric(TreeNode root) {
        Stack<int?> preOrder = new Stack<int?>();
        Queue<int?> postOrder = new Queue<int?>();

        PreOrderTraversal(root, preOrder);
        PostOrderTraversal(root, postOrder);

        if(preOrder.Count != postOrder.Count)
            return false;
        
        while(preOrder.Count > 0 && postOrder.Count > 0){
            int? pre = preOrder.Pop();
            int? post = postOrder.Dequeue();

            if(pre != post)
                return false;
        }

        return true;

    }

    public void PreOrderTraversal(TreeNode curr, Stack<int?> preOrder){
        if(curr == null){
            preOrder.Push(null);
            return;
        }

        preOrder.Push(curr.val);
        PreOrderTraversal(curr.left, preOrder);
        PreOrderTraversal(curr.right, preOrder);
    }

    public void PostOrderTraversal(TreeNode curr, Queue<int?> postOrder){
        if(curr == null){
            postOrder.Enqueue(null);
            return;
        }

        PostOrderTraversal(curr.left, postOrder);
        PostOrderTraversal(curr.right, postOrder);

        postOrder.Enqueue(curr.val);
    }
}