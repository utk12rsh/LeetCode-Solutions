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
    public IList<int> RightSideView(TreeNode root) {
        if(root == null)
            return new List<int>();
        
        return RightSideView(root, 1, new List<int>());
    }

    public IList<int> RightSideView(TreeNode curr, int depth, List<int> ans){
        if(curr == null)
            return new List<int>();
        
        if(depth > ans.Count){
            ans.Add(curr.val);
        }

        RightSideView(curr.right, depth+1, ans);
        RightSideView(curr.left, depth+1, ans);
        return ans;
    }
}