using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using Seat_Allocation.Models;
namespace Seat_Allocation
{
    public partial class ClassPage : System.Web.UI.Page
    {
        db_examEntities entities = new db_examEntities();
        private static DataTable dtClasses;

        public object Class { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //InitializeTable();
                BindGrid();
                lblMessage.Text = "";
              

            }
            txtClassNo.Enabled = true;
        }

        //private void InitializeTable()
        //{
        //    if (dtClasses == null)
        //    {
        //        dtClasses = new DataTable();
        //        dtClasses.Columns.Add("ClassNo", typeof(int));
        //        dtClasses.Columns.Add("Capacity", typeof(int));
        //        dtClasses.Columns.Add("ActiveFlag", typeof(string));
        //        dtClasses.PrimaryKey = new DataColumn[] { dtClasses.Columns["ClassNo"] };
        //    }
        //}

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string classNo = txtClassNo.Text.Trim();
                int capacity = int.Parse(txtCapacity.Text.Trim());
                string active = chkActive.Checked ? "Yes" : "No";

                if (string.IsNullOrWhiteSpace(txtClassNo.Text))
                {
                    lblMessage.Text = "❌ Class No is required!";
                    return;
                }
                
                //if (!int.TryParse(txtClassNo.Text.Trim(), out  classNo))
                //{
                //    lblMessage.Text = "❌ Class No must be a valid number!";
                //    return;
                //}

                if (classNo == "0" )
                {
                    lblMessage.Text = "❌ Class No must be a positive number!";
                    return;
                }

                // Validate Capacity
                if (!int.TryParse(txtCapacity.Text.Trim(), out int Capacity) || capacity <= 0)
                {
                    lblMessage.Text = "❌ Capacity must be a positive number!";
                    return;
                }

                // Check if ClassNo already exists in DB
                var classNoStr = txtClassNo.Text.Trim();

                var exists = entities.tbl_Class.Any(c => c.Class_no == classNoStr);

                if (exists)
                {
                    lblMessage.Text = "❌ Class No already exists!";
                    return;
                }

                else
                {
                    
                    var Class = new tbl_Class
                    {
                        Class_no = txtClassNo.Text,
                        Capacity = Convert.ToInt32(txtCapacity.Text),
                        Active_flag = chkActive.Checked ? true : false,
                    };
                    entities.tbl_Class.Add(Class);
                    entities.SaveChanges();

                }

             
                BindGrid();
                ClearForm();
                lblMessage.Text = "✅ Class added!";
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
                string classNo = txtClassNo.Text.Trim();
               

                    var classEntity = entities.tbl_Class.FirstOrDefault(c => c.Class_no == classNo.ToString());

                if (classEntity != null)
                {
                    classEntity.Capacity = int.Parse(txtCapacity.Text.Trim());
                    classEntity.Active_flag= chkActive.Checked ? true : false;
                    entities.SaveChanges();
                    
                    BindGrid();
                    ClearForm();
                    txtClassNo.Enabled = true;
                    lblMessage.Text = "✅ Class updated!";
                }
                else
                {
                    lblMessage.Text = "❌ Class No not found!";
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
                //if (!int.TryParse(txtClassNo.Text.Trim(), out int classNo))
                //{
                //    lblMessage.Text = "❌ Please enter a valid Class No!";
                //    return;
                //}
                string class_No = txtClassNo.Text.Trim();

                var classToDelete = entities.tbl_Class.FirstOrDefault(c => c.Class_no == class_No);


                if (classToDelete != null)
                {
                    entities.tbl_Class.Remove(classToDelete);
                    entities.SaveChanges();
                    txtClassNo.Enabled = true;
                    BindGrid();
                    ClearForm();
                    lblMessage.Text = "✅ Class deleted!";
                }
                else
                {
                    txtClassNo.Enabled = true;
                    lblMessage.Text = "❌ Class No not found in database!";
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

        protected void gvClasses_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtClassNo.Enabled = false;
            var row = gvClasses.SelectedRow;
            txtClassNo.Text = row.Cells[0].Text.Replace("&nbsp;", "").Trim();
            txtCapacity.Text = row.Cells[1].Text.Replace("&nbsp;", "").Trim();
            string activeText = row.Cells[2].Text.Replace("&nbsp;", "").Trim();

            chkActive.Checked = activeText.Equals("Yes", StringComparison.OrdinalIgnoreCase)
                             || activeText.Equals("True", StringComparison.OrdinalIgnoreCase);

        }

        private void BindGrid()
        {
            var data = entities.tbl_Class
                         .Select(c => new
                         {
                             c.Class_no,
                             c.Capacity,
                             c.Active_flag
                         })
                         .ToList();
            gvClasses.DataSource = data;
            gvClasses.DataBind();
           
        }

        private void ClearForm()
        {
            txtClassNo.Text = "";
            txtCapacity.Text = "";
            chkActive.Checked = false;
            gvClasses.SelectedIndex = -1;
        }
    }
}
