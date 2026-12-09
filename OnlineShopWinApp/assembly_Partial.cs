using System.Linq;

namespace PCBuilder
{
    public partial class assembly_
    {
        public decimal TotalPrice
        {
            get { return partassembly_.Sum(x => x.basepart_.price); }
        }

        public string TotalPriceText
        {
            get { return TotalPrice.ToString("N0") + " руб"; }
        }

        public int PartsCount
        {
            get { return partassembly_.Count; }
        }
    }
}