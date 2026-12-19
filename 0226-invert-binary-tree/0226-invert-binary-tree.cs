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
    public TreeNode InvertTree(TreeNode root) {
        if(root == null)
            return root;

        var s = new Stack<TreeNode>();
        s.Push(root);

        while(s.Count > 0){
            TreeNode curr = s.Pop();
            
            TreeNode temp = curr.left;
            curr.left = curr.right;
            curr.right = temp;

            if(curr.left != null)
                s.Push(curr.left);
            
            if(curr.right != null)
                s.Push(curr.right);
        }

        return root;
    }
}