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
        bool isSymmetric = IsSymmetric(root.left, root.right);
        return isSymmetric;
    }

    public bool IsSymmetric(TreeNode left, TreeNode right){
        if(left == null && right == null)
            return true;
        
        if(left == null || right == null)
            return false;

        if(left.val != right.val)
            return false;
        
        bool outer = IsSymmetric(left.left, right.right);
        bool inner = IsSymmetric(left.right, right.left);

        return outer && inner;
    }
}