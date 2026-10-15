using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Models
{
    public class DashboardAgingModel
    {
        public int THREEMONTHBSCOUNT { get; set; }
        public decimal? THREEMONTHBSAMOUNT { get; set; }
        public int SIXMONTHBSCOUNT { get; set; }
        public decimal? SIXMONTHBSAMOUNT { get; set; }
        public int TWELVEMONTHBSCOUNT { get; set; }
        public decimal? TWELVEMONTHBSAMOUNT { get; set; }
        public int OVER1YEARBSCOUNT { get; set; }
        public decimal? OVER1YEARBSAMOUNT { get; set; }
        public int THREEMONTHCCCOUNT { get; set; }
        public decimal? THREEMONTHCCAMOUNT { get; set; }
        public int SIXMONTHCCCOUNT { get; set; }
        public decimal? SIXMONTHCCAMOUNT { get; set; }
        public int TWELVEMONTHCCCOUNT { get; set; }
        public decimal? TWELVEMONTHCCAMOUNT { get; set; }
        public int OVER1YEARCCCOUNT { get; set; }
        public decimal? OVER1YEARCCAMOUNT { get; set; }

        public int THREEMONTHCHCOUNT { get; set; }
        public int THREEMONTHCHCOUNT_DEBIT { get; set; }

        public decimal? THREEMONTHCHAMOUNT { get; set; }
        public decimal? THREEMONTHCHAMOUNT_DEBIT { get; set; }

        public int SIXMONTHCHCOUNT { get; set; }
        public int SIXMONTHCHCOUNT_DEBIT { get; set; }

        public decimal? SIXMONTHCHAMOUNT { get; set; }
        public decimal? SIXMONTHCHAMOUNT_DEBIT { get; set; }

        public int TWELVEMONTHCHCOUNT { get; set; }
        public int TWELVEMONTHCHCOUNT_DEBIT { get; set; }

        public decimal? TWELVEMONTHCHAMOUNT { get; set; }
        public decimal? TWELVEMONTHCHAMOUNT_DEBIT { get; set; }

        public int OVER1YEARCHCOUNT { get; set; }
        public int OVER1YEARCHCOUNT_DEBIT { get; set; }

        public decimal? OVER1YEARCHAMOUNT { get; set; }
        public decimal? OVER1YEARCHAMOUNT_DEBIT { get; set; }

        public int THREEMONTHWUCOUNT { get; set; }
        public decimal? THREEMONTHWUAMOUNT { get; set; }
        public int SIXMONTHWUCOUNT { get; set; }
        public decimal? SIXMONTHWUAMOUNT { get; set; }
        public int TWELVEMONTHWUCOUNT { get; set; }
        public decimal? TWELVEMONTHWUAMOUNT { get; set; }
        public int OVER1YEARWUCOUNT { get; set; }
        public decimal? OVER1YEARWUAMOUNT { get; set; }

    }
}
