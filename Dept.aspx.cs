using System;
using System.Linq;
using System.Web.UI;
using Seat_Allocation.Models;

namespace Seat_Allocation
{
    public partial class Dept : System.Web.UI.Page
    {
        db_examEntities entities = new db_examEntities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
                lblMessage.Text = "";
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string deptName = txtDeptName.Text.Trim();
                bool isActive = chkActive.Checked;

                // Validate
                if (string.IsNullOrWhiteSpace(deptName))
                {
                    lblMessage.Text = "❌ Department Name is required!";
                    return;
                }

                // Check if department already exists
                var exists = entities.tbl_Dept.Any(d => d.Dept_name == deptName);
                if (exists)
                {
                    lblMessage.Text = "❌ Department already exists!";
                    return;
                }

                var dept = new tbl_Dept
                {
                    Dept_name = deptName,
                    Active_flag = isActive
                };

                entities.tbl_Dept.Add(dept);
                entities.SaveChanges();

                BindGrid();
                ClearForm();
                lblMessage.Text = "✅ Department added successfully!";
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"❌ Error: {ex.Message}";
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string deptName = txtDeptName.Text.Trim();
                bool isActive = chkActive.Checked;

                var dept = entities.tbl_Dept.FirstOrDefault(d => d.Dept_name == deptName);
                if (dept != null)
                {
                    dept.Active_flag = isActive;
                    entities.SaveChanges();

                    BindGrid();
                    ClearForm();
                    lblMessage.Text = "✅ Department updated successfully!";
                }
                else
                {
                    lblMessage.Text = "❌ Department not found!";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"❌ Error: {ex.Message}";
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string deptName = txtDeptName.Text.Trim();

                var dept = entities.tbl_Dept.FirstOrDefault(d => d.Dept_name == deptName);
                if (dept != null)
                {
                    entities.tbl_Dept.Remove(dept);
                    entities.SaveChanges();

                    BindGrid();
                    ClearForm();
                    lblMessage.Text = "✅ Department deleted successfully!";
                }
                else
                {
                    lblMessage.Text = "❌ Department not found!";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"❌ Error: {ex.Message}";
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblMessage.Text = "";
        }

        protected void gvDept_SelectedIndexChanged(object sender, EventArgs e)
        {
            var row = gvDept.SelectedRow;
            txtDeptName.Text = row.Cells[0].Text.Replace("&nbsp;", "").Trim();

            string activeText = row.Cells[1].Text.Replace("&nbsp;", "").Trim();
            chkActive.Checked = activeText.Equals("Yes", StringComparison.OrdinalIgnoreCase)
                             || activeText.Equals("True", StringComparison.OrdinalIgnoreCase);
        }

        private void BindGrid()
        {
            var data = entities.tbl_Dept
                         .Select(d => new
                         {
                             DeptName = d.Dept_name,
                             ActiveFlag = (bool)d.Active_flag ? "Yes" : "No"
                         })
                         .ToList();

            gvDept.DataSource = data;
            gvDept.DataBind();
        }

        private void ClearForm()
        {
            txtDeptName.Text = "";
            chkActive.Checked = false;
            gvDept.SelectedIndex = -1;
        }
    }
}
