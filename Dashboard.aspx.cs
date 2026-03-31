using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Seat_Allocation.Models;

namespace Seat_Allocation
{
    public partial class Dashboard : System.Web.UI.Page
    {
        db_examEntities entities = new db_examEntities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            var classList = entities.tbl_Class
                .Select(c => new { c.Class_no })
                .ToList();

            gvDashboard.DataSource = classList;
            gvDashboard.DataBind();
        }

        protected void gvDashboard_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectClass")
            {
                string selectedClassNo = e.CommandArgument.ToString();
                Response.Redirect("ClassDetails.aspx?class_no=" + selectedClassNo);
            }
        }

        protected void gvDashboard_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string classNo = DataBinder.Eval(e.Row.DataItem, "Class_no").ToString();

                var classData = entities.tbl_Class.FirstOrDefault(c => c.Class_no == classNo);
                int capacity = classData?.Capacity ?? 0;
                int allocated = entities.tbl_classdet.Count(c => c.Class_id == classNo);

                LinkButton lnkClass = (LinkButton)e.Row.FindControl("lnkClassNo");

                if (lnkClass != null)
                {
                    if (allocated == 0)
                        lnkClass.Style["background-color"] = "#a5d6a7"; // green
                    else if (allocated < capacity)
                        lnkClass.Style["background-color"] = "#fff176"; // yellow
                    else
                    {
                        lnkClass.Style["background-color"] = "#ef9a9a"; // red
                        lnkClass.Enabled = false;
                        lnkClass.ToolTip = "Fully Allocated";
                    }

                    lnkClass.Style["color"] = "black";
                }
            }
        }
    }
}
