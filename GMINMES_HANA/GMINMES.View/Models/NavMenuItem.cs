using System;

namespace GMINMES.View.Models
{
    public class NavMenuItem
    {
        public string HierId {get;set;}
        public String MenuId { get; set; }
        public string MenuName { get; set; }
        public string ParentMenuId { get; set; }
        public string ParentMenuName { get; set; }
        public string ViewId { get; set; }
        public string ViewName { get; set; }
        public string Assembly { get; set; }
        public string Namespace { get; set; }
        public string Instance { get; set; }
        public string LargeImage { get; set; }
        public string SmallImage { get; set; }
		public string Description { get; set; }
		public string RefData { get; set; }
        public int Permission { get; set; }
		public bool IsInq { get; set; }
		public bool IsEdt { get; set; }
		public bool IsDel { get; set; }
		public bool IsFix { get; set; }
		public bool IsPrt { get; set; }
    }
}
