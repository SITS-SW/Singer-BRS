using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.Utility.Utility
{
    public  class CurrentUser
    {
        public string FirstName { get; set; }
        public string UserId { get; set; }
        public string LastName { get; set; }
        public string MobileNo { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
        public string EmployeeType { get; set; }


        public bool MasterFiles { get; set; }
        public bool ReconcileStartUp { get; set; }
        public bool TransactionMatching { get; set; }
        public bool FileUpload { get; set; }
        public bool Transaction { get; set; }
        public bool RecBankMerch { get; set; }
        public bool RecCreditCardMerch { get; set; }
        public bool TnxBooking { get; set; }
        public bool TnxFreezing { get; set; }

    }
}
