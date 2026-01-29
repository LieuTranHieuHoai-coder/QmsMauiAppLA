using System;
using System.Collections.Generic;
using System.Text;

namespace QMS.ViewModels
{
    public class xPBSOrderManuMainView
    {
        public string SewingLine { get; set; }
        public string Style { get; set; }
        public string Customer { get; set; }
        public string Season { get; set; }
        public string BuyMonth { get; set; }
        public string StartDate { get; set; }
        public string PlanNo { get; set; }
        public string OrderNo { get; set; }
        public bool isChecked { get; set; } = false;
    }
}
