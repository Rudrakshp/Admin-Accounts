using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AdminAccounts.Models
{
    public class MenuMaster : BaseEntity
    {
        public int? Parent_Menu_ID { get; set; }

        [DisplayName("Order No")]
        public int Order_No { get; set; }

        [Required]
        [DisplayName("Menu Key")]
        [MaxLength(45)]
        public string Menu_Key { get; set; }

        [Required]
        [DisplayName("Menu Name")]
        [MaxLength(45)]
        public string Menu_Name { get; set; } // Menu, Page

        [DisplayName("Menu Type")]
        [MaxLength(45)]
        public string? Menu_Type { get; set; }

        [MaxLength(45)]
        public string? Area { get; set; }

        [MaxLength(45)]
        public string? Controller { get; set; }

        [MaxLength(45)]
        public string? Action { get; set; }
            
        [MaxLength(45)]
        public string? Route { get; set; }

        [DisplayName("Is Only For Admin")]
        public bool Is_Only_For_Admin { get; set; }

        [DisplayName("Is Only For Super Admin")]
        public bool Is_Only_For_Super_Admin { get; set; }
    }
    public class MenuViewModel
    {
        public int Menu_ID { get; set; }
        public int? Parent_Menu_ID { get; set; }
        public string Menu_Name { get; set; }
        public string Menu_Type { get; set; }
        public string Project_Type { get; set; }
        public string? Area { get; set; }
        public string? Controller { get; set; }
        public string? Action { get; set; }
        public string? Route { get; set; }
        public bool Is_Only_For_Admin { get; set; }
        public bool Is_Only_For_Super_Admin { get; set; }
        public bool Is_Active { get; set; }
        public string Menu_Hierarchy { get; set; }
        public int? Order_No { get; set; }

        [MaxLength(45)]
        [DisplayName("Entry By")]
        public string? Entry_By { get; set; }

        [DisplayName("Entry Date")]
        public DateTime? Entry_Date { get; set; }

        [MaxLength(45)]
        [DisplayName("Modified By")]
        public string? Modified_By { get; set; }

        [DisplayName("Modified Date")]
        public DateTime? Modified_Date { get; set; }
    }
    public class JsTreeNode
    {
        public string id { get; set; }
        public string text { get; set; }

        [Required]
        [MaxLength(45)]
        [DisplayName("Menu Name")]
        public string Menu_Name { get; set; }

        [MaxLength(45)]
        [DisplayName("Menu Type")]
        public string? Menu_Type { get; set; }

        [DisplayName("Project Type")]
        [MaxLength(45)]
        public string? Project_Type { get; set; }

        [MaxLength(45)]
        public string? Area { get; set; }

        [MaxLength(45)]
        public string? Controller { get; set; }

        [MaxLength(45)]
        public string? Action { get; set; }

        [MaxLength(45)]
        public string? Route { get; set; }

        public NodeState state { get; set; }
        public List<JsTreeNode> children { get; set; } = new List<JsTreeNode>();
    }

    public class NodeState
    {
        public bool selected { get; set; }
    }
}
