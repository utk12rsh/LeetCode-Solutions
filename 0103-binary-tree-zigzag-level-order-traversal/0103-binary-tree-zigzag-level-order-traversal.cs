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
    public IList<IList<int>> ZigzagLevelOrder(TreeNode root) {
        var result = new List<IList<int>>();
        if(root == null)
            return result;
        
        var q = new Queue<TreeNode>();
        q.Enqueue(root);

        bool leftToRight = true;

        while(q.Count > 0){
            int currLevelCount = q.Count;
            var currLevel = new List<int>();
            int[] currLevelArr = new int[currLevelCount];

            for(int i = 0; i < currLevelCount; i++){
                int index = leftToRight ? i : currLevelCount - 1 - i;
                var curr = q.Dequeue();
                currLevelArr[index] = curr.val;

                if(curr.left != null)
                    q.Enqueue(curr.left);
                
                if(curr.right != null)
                    q.Enqueue(curr.right);

            }

            for(int i = 0; i < currLevelArr.Length; i++){
                currLevel.Add(currLevelArr[i]);
            }

            result.Add(currLevel);
            leftToRight = !leftToRight;
        }
        return result;
    }
}