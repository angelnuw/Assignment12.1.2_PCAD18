using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment12._1._2
{
    public class PalChecker
    {
        public bool IsPalindrome(List head)
        {
            if (head == null || head.next == null) return true;

            List slow = head;
            List fast = head;
            while (fast != null && fast.next != null)
            {
                slow = slow.next;
                fast = fast.next.next;
            }

            List prev = null;
            while (slow != null)
            {
                List temp = slow.next;
                slow.next = prev;
                prev = slow;
                slow = temp;
            }

            List left = head;
            List right = prev; 
            while (right != null)
            {
                if (left.val != right.val)
                {
                    return false;
                }
                left = left.next;
                right = right.next;
            }

            return true;
        }
    }
}
