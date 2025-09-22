using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment12._1._2
{
    public class List
    {
        public int val;
        public List next;
        public List(int val = 0, List next = null)
        {
            this.val = val;
            this.next = next;
        }
    }
}
