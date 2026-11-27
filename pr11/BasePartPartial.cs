using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace pr11
{
    public partial class basepart_
    {
       
        public string FullName => $"{manufacturer_?.name} {name}";
    }
}