using MASMauiApp.Models;
using MASMauiApp.Models.QmsModels;
using QMS.Models.PermitModels;
using QMS.Models.QcModels;
using QmsMauiApp.Models.QmsModels;

namespace QmsMauiApp.Global
{
    public class ObjClass
    {
        public static string errorMes {get;set;}
        public static string userid { get; set; }
        public static xUser LoggedUser { get; set; }
        public static List<AdminGroupPerm> Permisions { get; set; }
        public static string WorkingSite { get; set; }
        public static string WorkingFactory { get; set; }
        public static string WorkingLine { get; set; }
        public static string Style {  get; set; }

        public static List<QMS.ViewModels.xPBSOrderManuMainView> ListStyles = new List<QMS.ViewModels.xPBSOrderManuMainView>();
        public static string PlanNo { get; set; }
        public static string Customer { get; set;}
        public static string BuyMonth { get; set;}
        public static string Season { get; set; }
        public static string QcOrderNo { get; set;}
        public static string ColorName { get; set;}
        public static string SizeName { get; set;}
        public static string ImageID = "Front";
        public static int DirectionID = 0;
        public static string QcQrCode { get; set; }
        public static string DefineCode { get; set;}
        public static int Pcode { get; set; }
        public static string? SelectedLine { get; set; }
        public static string? ParentID { get; set; }
        public static string? PartID { get; set;}
        public static string? DPID { get; set; }
        public static string? RpFromDate { get; set; }
        public static string? RpToDate { get; set; }
        public static string? RpSew { get; set; }
        public static string? Key { get; set; } = "";
        public static xDefectImage xDefectImage { get; set; }   
        public static string? SaveWorker { get; set; }   
        public static string? ProdType { get; set; }
        public static List<buyplanimage> buyplanimages { get; set; }
        public static string? FullName { get; set; } = "";
        public static string? QrRecheck { get; set; }
        public static string DefaultSite { get; set; } = "QVN";
    }
}
