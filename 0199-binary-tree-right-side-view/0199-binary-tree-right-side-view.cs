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
        var q = new Queue<(TreeNode, int)>();
        q.Enqueue((root, 1));

        while(q.Count > 0){
            int currLevelNodesCount = q.Count;
            int processedNodesCount = 0;
            while(processedNodesCount < currLevelNodesCount){
                var(curr, depth) = q.Dequeue();

                if(depth > ans.Count)
                    ans.Add(curr.val);
                
                if(curr.right != null)
                    q.Enqueue((curr.right, depth + 1));
                
                if(curr.left != null)
                    q.Enqueue((curr.left, depth + 1));
                
                processedNodesCount++;
            }
        }

        return ans;
    }
}