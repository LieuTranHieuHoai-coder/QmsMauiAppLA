using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QmsMauiApp.Models.QmsModels
{
    public class Employee
    {
        public int ESysID { get; set; }
        public string EmpID { get; set; }
        public string HashCode { get; set; }
        public string EmpName { get; set; }
        public string FactoryCode { get; set; }
        public string DeptCode { get; set; }
        public string LineCode { get; set; }
        public string LocationCode { get; set; }
        public string SysAccCode { get; set; }
        public string Remark { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime ModifyDate { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
    }

}
