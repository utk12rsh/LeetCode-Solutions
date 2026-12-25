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
        
        var ans = new List<int>();
        var s = new Stack<(TreeNode, int)>();
        s.Push((root, 1));

        while(s.Count > 0){
            var(curr, depth) = s.Pop();

            if(depth > ans.Count)
                ans.Add(curr.val);
            
            if(curr.left != null)
                s.Push((curr.left, depth+1));
            
            if(curr.right != null)
                s.Push((curr.right, depth+1));
        }

        return ans;
    }
}