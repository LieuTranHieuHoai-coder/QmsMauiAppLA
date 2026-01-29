using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QmsMauiApp.Models.QmsModels
{
    public class Version
    {
        public string ID { get; set; }
        public string LinkUpdate { get; set; }
        public string VersionUpdate { get; set; }
        public string Note { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedDate { get; set; }
    }
}
