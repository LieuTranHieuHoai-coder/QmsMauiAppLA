using System;
using System.Collections.Generic;
using System.Text;

namespace QMS.Models.QcModels
{
    public class ButtonColorSize
    {
        public string Color { get; set; }
        public string Size { get; set; }
        public bool colorChecked { get; set; } = false;
        public bool sizeChecked { get; set; } = false;
    }
}
