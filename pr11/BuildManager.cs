using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr11
{
    public static class BuildManager
    {
        
        public static Dictionary<int, basepart_> SelectedParts = new Dictionary<int, basepart_>();

        public static decimal TotalPrice => SelectedParts.Values.Sum(p => p.price);

        public static void SelectPart(basepart_ part)
        {
            SelectedParts[part.parttypeid] = part;   
        }

        public static void Clear()
        {
            SelectedParts.Clear();
        }
    }
}