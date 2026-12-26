/*
// Definition for a Node.
public class Node {
    public int val;
    public Node left;
    public Node right;
    public Node next;

    public Node() {}

    public Node(int _val) {
        val = _val;
    }

    public Node(int _val, Node _left, Node _right, Node _next) {
        val = _val;
        left = _left;
        right = _right;
        next = _next;
    }
}
*/

public class Solution {
    public Node Connect(Node root) {
        if(root == null)
            return root;
        
        var q = new Queue<Node>();
        q.Enqueue(root);

        while(q.Count > 0){
            int processedNodesCount = 0;
            int currLevelNodesCount = q.Count;

            while(processedNodesCount < currLevelNodesCount){
                var curr = q.Dequeue();

                if(q.Count == 0 || processedNodesCount == currLevelNodesCount - 1){
                   curr.next = null; 
                }
                else{
                    var peek = q.Peek();
                    curr.next = peek;
                }

                if(curr.left != null)
                    q.Enqueue(curr.left);
                
                if(curr.right != null)
                    q.Enqueue(curr.right);
                
                processedNodesCount++;
            }
        }
        return root;
    }
}