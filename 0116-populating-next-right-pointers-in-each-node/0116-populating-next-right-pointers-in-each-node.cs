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
        
        ConnectLeftToRight(root);
        ConnectRightToLeft(root);

        return root;
    }

    public void ConnectLeftToRight(Node curr){
        if(curr == null)
            return;
        
        if(curr.left != null && curr.right != null)
            curr.left.next = curr.right;
        
        ConnectLeftToRight(curr.left);
        ConnectLeftToRight(curr.right);
    }

    public void ConnectRightToLeft(Node curr){
        if(curr == null)
            return;
        
        if(curr.right != null && curr.next != null && curr.next.left != null){
            curr.right.next = curr.next.left;
        }

        ConnectRightToLeft(curr.left);
        ConnectRightToLeft(curr.right);
    }
}