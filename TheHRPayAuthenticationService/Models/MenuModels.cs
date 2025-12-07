using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheHRPayAuthenticationService.Models
{
    public class MenuItem
    {
        public string Id { get; set; }
        public string? Title { get; set; }
        public string? Type { get; set; }
        public string? Translate { get; set; }
        public string? Icon { get; set; }
        public bool Hidden { get; set; }
        public string? Url { get; set; }
        public string? Classes { get; set; }
        public bool? ExactMatch { get; set; }
        public bool? External { get; set; }
        public int? Target { get; set; }
        public bool? Breadcrumbs { get; set; }
        public string? BadgeTitle { get; set; }
        public string? BadgeType { get; set; }
        public int? OrderId { get; set; }
        public string? ParentId { get; set; }
        public string? MenuType { get; set; }
    }

    public class MenuItemModel
    {
        public string? Id { get; set; }
        public string? ParentId { get; set; } // Nullable to allow no parent
        public string? Title { get; set; }
        public string? Type { get; set; }
        public string? Url { get; set; }
        public string? Icon { get; set; }
        public List<MenuItemModel> Children { get; set; } = new List<MenuItemModel>();
    }

    public class MenuTypesModel
    {
        public string MenuTypeName { get; set; }
        public string MenuTypeId { get; set; }

    }
}
