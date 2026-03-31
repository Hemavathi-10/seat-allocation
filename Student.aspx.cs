using System;
using System.Linq;
using System.Web.UI;
using Seat_Allocation.Models;

namespace Seat_Allocation
{
    public partial class Student : System.Web.UI.Page
    {
        db_examEntities entities = new db_examEntities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDepartments();
                BindGrid();
                lblMessage.Text = "";
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string stuId = txtStuID.Text.Trim();
                string stuName = txtStuName.Text.Trim();
                int deptId = Convert.ToInt32(ddlDept.SelectedValue);
                bool isActive = chkActive.Checked;

                // Validate Student ID
                if (string.IsNullOrWhiteSpace(stuId))
                {
                    lblMessage.Text = "❌ Student ID is required!";
                    return;
                }

                // Check if Student ID already exists
                var exists = entities.tbl_Student.Any(s => s.Stu_id == stuId);
                if (exists)
                {
                    lblMessage.Text = "❌ Student ID already exists!";
                    return;
                }

                // Validate Student Name
                if (string.IsNullOrWhiteSpace(stuName))
                {
                    lblMessage.Text = "❌ Student Name is required!";
                    return;
                }

                // Validate Department
                if (deptId == 0)
                {
                    lblMessage.Text = "❌ Please select a Department!";
                    return;
                }

                var student = new tbl_Student
                {
                    Stu_id = stuId,
                    Stu_name = stuName,
                    Dept = deptId,
                    Active_flag = isActive
                };

                entities.tbl_Student.Add(student);
                entities.SaveChanges();

                BindGrid();
                ClearForm();
                lblMessage.Text = "✅ Student added successfully!";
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
                string stuId = txtStuID.Text.Trim();
                string stuName = txtStuName.Text.Trim();
                int deptId = Convert.ToInt32(ddlDept.SelectedValue);
                bool isActive = chkActive.Checked;

                var student = entities.tbl_Student.FirstOrDefault(s => s.Stu_id == stuId);

                if (student != null)
                {
                    student.Stu_name = stuName;
                    student.Dept = deptId;
                    student.Active_flag = isActive;
                    entities.SaveChanges();

                    BindGrid();
                    ClearForm();
                    txtStuID.Enabled = true;
                    lblMessage.Text = "✅ Student updated successfully!";
                }
                else
                {
                    lblMessage.Text = "❌ Student ID not found!";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"❌ Error: {ex.Message}";
            }
        }
        private void LoadDepartments()
        {
            var depts = entities.tbl_Dept
                        .Select(d => new { d.Dept_id, d.Dept_name })
                        .ToList();

            ddlDept.DataSource = depts;
            ddlDept.DataTextField = "Dept_name";
            ddlDept.DataValueField = "Dept_id";

            ddlDept.DataBind();
        }

            protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string stuId = txtStuID.Text.Trim();

                var student = entities.tbl_Student.FirstOrDefault(s => s.Stu_id == stuId);

                if (student != null)
                {
                    entities.tbl_Student.Remove(student);
                    entities.SaveChanges();

                    BindGrid();
                    ClearForm();
                    lblMessage.Text = "✅ Student deleted successfully!";
                }
                else
                {
                    lblMessage.Text = "❌ Student ID not found!";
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

        protected void gvStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtStuID.Enabled = false;

            var row = gvStudents.SelectedRow;
            txtStuID.Text = row.Cells[0].Text.Replace("&nbsp;", "").Trim();
            txtStuName.Text = row.Cells[1].Text.Replace("&nbsp;", "").Trim();
            

            string deptName = row.Cells[2].Text.Replace("&nbsp;", "").Trim();
            var deptId = entities.tbl_Dept
                          .Where(d => d.Dept_name == deptName)
                          .Select(d => d.Dept_id)
                          .FirstOrDefault();
            ddlDept.SelectedValue = deptId.ToString();
            bool activeText = Convert.ToBoolean( row.Cells[3].Text.Replace("&nbsp;", "").Trim());
            if (!(activeText = true))
            {
                chkActive.Checked = false;
            }
            else
            {
                chkActive.Checked = true;
            }
        }

        private void BindGrid()
        {
            //var data = entities.tbl_Student
            //             .Select(s => new
            //             {
            //                 StuID = s.Stu_id,
            //                 StuName = s.Stu_name,
            //                 Dept = s.Dept,
            //                 ActiveFlag = s.Active_flag
            //             })
            //             .ToList();

           
                var data = (from s in entities.tbl_Student
                            join d in entities.tbl_Dept
                            on s.Dept equals (int)d.Dept_id
                            where s.Active_flag==true
                            select new StudentViewModel
                            {
                                Stu_id= s.Stu_id,
                                Stu_name = s.Stu_name,
                                Dept_name = d.Dept_name,
                                ActiveFlag = (bool)s.Active_flag
                            }).ToList();

                gvStudents.DataSource = data;
                gvStudents.DataBind();
            }



            private void ClearForm()
        {
            txtStuID.Text = "";
            txtStuName.Text = "";
            ddlDept.SelectedIndex = 0;
            chkActive.Checked = false;
            gvStudents.SelectedIndex = -1;
            txtStuID.Enabled = true;
        }
    }
}
