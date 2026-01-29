using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QmsMauiApp.Models.QmsModels
{
    public class SemiQtyDefect
    {
        public int id { get; set; }
        public string factory { get; set; }
        public string line { get; set; }
        public string defectcode { get; set; }
        public int qty { get; set; }
        public string createdate { get; set; }
        public string createby { get; set; }
        public string modifydate { get; set; }
        public string modifyby { get; set; }
        public string style { get; set; }
        public string colorname { get; set; }
        public string sizename { get; set; }
        public string orderno { get; set; }
        public string customer { get; set; }
        public string season { get; set; }
        public string bymonth { get; set; }
    }
}
