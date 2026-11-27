using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr11
{
    public partial class assembly_
    {
        public decimal TotalPrice
        {
            get
            {
                if (partassembly_ == null) return 0;
                return partassembly_.Sum(pa => pa.basepart_.price);
            }
        }
    }
}