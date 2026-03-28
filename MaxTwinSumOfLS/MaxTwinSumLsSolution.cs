namespace MaxTwinSumOfLS
{
    internal class MaxTwinSumLsSolution
    {
        public int PairSum(ListNode head)
        {
            int len = 0;
            ListNode newLs = new ListNode();
            VELKOZ(0,ref len,head, ref newLs);
            int sums = 0;
            int res = VELKOZSUMS(sums, newLs, head);
            return res;
        }

        public ListNode VELKOZ( int num,ref int len, ListNode node, ref ListNode newList)
        {
            if (node == null)
            {
                return null;
            }
            len++;
            ListNode tail = VELKOZ(num+1, ref len, node.next, ref newList);

            if (num > 0 && num >= len/2)
            {
                if (tail == null)
                {
                    tail = node;
                    newList = tail;
                }
                else
                {
                    ListNode temp = tail;
                    node.next = null;
                    tail.next = node;
                    tail = tail.next;
                }
            }
            

            return tail;
        }

        public int VELKOZSUMS(int currentSum,ListNode node1,ListNode node2)
        {
            if (node1==null || node2 == null)
            {
                return currentSum;
            }
            int tempSum = node1.val + node2.val;

            if (tempSum>currentSum)
            {
                currentSum = tempSum;
            }
            int sum = VELKOZSUMS(currentSum,node1.next,node2.next);
            return sum;
        }

        
    }
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }
}
