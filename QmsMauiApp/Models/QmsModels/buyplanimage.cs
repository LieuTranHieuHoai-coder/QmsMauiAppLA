using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QmsMauiApp.Models.QmsModels
{
    public class buyplanimage
    {
        public string customer { get; set; }
        public string style { get; set; }
        public string sourcedb { get; set; }
        public string orderno { get; set; }
        public string imageid { get; set; }
        public string imagedesc { get; set; }
        public string imageparent { get; set; }
        public string imagetype { get; set; }
        public byte[] imagebinary { get; set; }
        public string crc { get; set; }
        public string locked { get; set; }
        public string sysowner { get; set; }
        public string syscreatedate { get; set; }
        public string syslmuser { get; set; }
        public string syslmdate { get; set; }
        public string lastdt { get; set; }
        public string lastuid { get; set; }
    }
}
