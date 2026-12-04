using System;
using System.Web.UI;

namespace InventoryManagement
{
    public partial class GridColumnFilter : System.Web.UI.UserControl
    {
        // ID of the GridView to attach filters to
        public string TargetGridViewID { get; set; }

        // Comma-separated column indexes to exclude from filtering (e.g., "0" for Checkbox column)
        public string SkipColumnIndexes { get; set; } = "0";

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TargetGridViewID)) return;

            Control targetGrid = Parent.FindControl(TargetGridViewID);
            if (targetGrid != null)
            {
                string skipArray = $"[{SkipColumnIndexes}]";
                string script = $"initGridColumnFilter('{targetGrid.ClientID}', {skipArray});";

                // Works with both standard PostBacks and AJAX UpdatePanels
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "FilterInit_" + targetGrid.ClientID, script, true);
            }
        }

    }
}