using System;
using System.Collections.Generic;
using System.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using Seat_Allocation.Models;
using System.Web.UI.WebControls;


namespace Seat_Allocation
{
    public partial class ClassDetails : System.Web.UI.Page
    {
        db_examEntities entities = new db_examEntities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDepartments();
                LoadClassDetails();
            }
        }

        private void LoadClassDetails()
        {
            string classNoQuery = Request.QueryString["class_no"];

            if (!string.IsNullOrEmpty(classNoQuery))
            {
                var classDetails = entities.tbl_Class.FirstOrDefault(c => c.Class_no == classNoQuery);

                if (classDetails != null)
                {
                    int allocatedCount = entities.tbl_classdet.Count(x => x.Class_id == classDetails.Class_no);
                    int capacity = (int)classDetails.Capacity;

                    if (allocatedCount >= capacity)
                    {
                        lblClassNo.Text = "❌ Students already fully allocated for Class: " + classDetails.Class_no;
                        lblClassNo.ForeColor = System.Drawing.Color.Red;
                        btnSubmit.Enabled = false;
                        ddlDept1.Enabled = false;
                        ddlDept2.Enabled = false;
                    }
                    else if (allocatedCount > 0)
                    {
                        lblClassNo.Text = $"⚠️ Class partially filled: {allocatedCount}/{capacity} students allocated for Class: {classDetails.Class_no}";
                        lblClassNo.ForeColor = System.Drawing.Color.Orange;
                        btnSubmit.Enabled = true;
                        ddlDept1.Enabled = true;
                        ddlDept2.Enabled = true;
                    }
                    else
                    {
                        lblClassNo.Text = "✅ Class Number Found: " + classDetails.Class_no;
                        lblClassNo.ForeColor = System.Drawing.Color.Green;
                        btnSubmit.Enabled = true;
                        ddlDept1.Enabled = true;
                        ddlDept2.Enabled = true;
                    }

                    ViewState["ClassNo"] = classDetails.Class_no;
                }
                else
                {
                    lblClassNo.Text = "❌ Class number not found in the database.";
                    lblClassNo.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                lblClassNo.Text = "❌ No class number provided in the query string.";
                lblClassNo.ForeColor = System.Drawing.Color.Red;
            }
        }


        private void LoadDepartments()
        {
            var depts = entities.tbl_Dept
                        .Select(d => new { d.Dept_id, d.Dept_name })
                        .ToList();

            ddlDept1.DataSource = depts;
            ddlDept1.DataTextField = "Dept_name";
            ddlDept1.DataValueField = "Dept_id";
            ddlDept1.DataBind();

            ddlDept2.DataSource = depts;
            ddlDept2.DataTextField = "Dept_name";
            ddlDept2.DataValueField = "Dept_id";
            ddlDept2.DataBind();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string selectedClassNo = ViewState["ClassNo"]?.ToString();
            if (string.IsNullOrEmpty(selectedClassNo))
                return;

            var selectedClass = entities.tbl_Class.FirstOrDefault(c => c.Class_no == selectedClassNo);
            if (selectedClass == null)
            {
                lblSelection.Text = "❗ Invalid class number.";
                lblSelection.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int capacity = (int)selectedClass.Capacity;
            int alreadyAllocatedCount = entities.tbl_classdet.Count(x => x.Class_id == selectedClassNo);
            int remainingSeats = capacity - alreadyAllocatedCount;

            if (remainingSeats <= 0)
            {
                lblSelection.Text = "❌ Class is already fully allocated.";
                lblSelection.ForeColor = System.Drawing.Color.Red;
                return;
            }

            long dept1 = Convert.ToInt64(ddlDept1.SelectedValue);
            long dept2 = Convert.ToInt64(ddlDept2.SelectedValue);

            // 🛡 Get all previously allocated student IDs (any class)
            var alreadyAllocatedStudentIds = entities.tbl_classdet
                .Select(x => x.Stu_id)
                .Distinct()
                .ToList();

            List<tbl_Student> combinedStudents = new List<tbl_Student>();

            if (dept1 == dept2)
            {
                // ✅ Single department - take in order
                combinedStudents = entities.tbl_Student
                    .Where(s => s.Dept == dept1
                             && s.Active_flag == true
                             && !alreadyAllocatedStudentIds.Contains(s.Stu_id))
                    .OrderBy(s => s.Stu_id) // ORDERED
                    .Take(remainingSeats)
                    .ToList();
            }
            else
            {
                int halfCapacity = remainingSeats / 2;

                // ✅ Get students in ORDER (NOT RANDOM)
                var dept1Students = entities.tbl_Student
                    .Where(s => s.Dept == dept1
                             && s.Active_flag == true
                             && !alreadyAllocatedStudentIds.Contains(s.Stu_id))
                    .OrderBy(s => s.Stu_id)
                    .Take(halfCapacity)
                    .ToList();

                var dept2Students = entities.tbl_Student
                    .Where(s => s.Dept == dept2
                             && s.Active_flag == true
                             && !alreadyAllocatedStudentIds.Contains(s.Stu_id))
                    .OrderBy(s => s.Stu_id)
                    .Take(remainingSeats - dept1Students.Count)
                    .ToList();

                // ✅ Interleave (CSE, AIDS, CSE, AIDS...)
                int max = Math.Max(dept1Students.Count, dept2Students.Count);

                for (int i = 0; i < max; i++)
                {
                    if (i < dept1Students.Count)
                        combinedStudents.Add(dept1Students[i]);

                    if (i < dept2Students.Count)
                        combinedStudents.Add(dept2Students[i]);
                }

                // Trim if extra
                combinedStudents = combinedStudents.Take(remainingSeats).ToList();
            }

            if (combinedStudents.Count == 0)
            {
                lblSelection.Text = "❗ No unallocated students available in selected departments.";
                lblSelection.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // 🪑 Generate seat numbers from existing max
            int columns = 5;
            var existingSeats = entities.tbl_classdet
                .Where(x => x.Class_id == selectedClassNo)
                .OrderBy(x => x.Table_no)
                .Select(x => x.Table_no)
                .ToList();

            int lastSeatIndex = 0;
            if (existingSeats.Any())
            {
                string lastSeat = existingSeats.Last(); // e.g. B5
                char rowChar = lastSeat[0];
                int colNum = int.Parse(lastSeat.Substring(1));
                lastSeatIndex = ((rowChar - 'A') * columns) + colNum;
            }

            List<string> seatNumbers = new List<string>();
            for (int i = lastSeatIndex; i < lastSeatIndex + combinedStudents.Count; i++)
            {
                char row = (char)('A' + (i / columns));
                int col = (i % columns) + 1;
                seatNumbers.Add($"{row}{col}");
            }

            // 💾 Save allocation
            for (int i = 0; i < combinedStudents.Count; i++)
            {
                var student = combinedStudents[i];
                var seat = seatNumbers[i];

                var detail = new tbl_classdet
                {
                    Class_id = selectedClassNo,
                    Stu_id = student.Stu_id,
                    Dept_id = student.Dept,
                    Active_flag = student.Active_flag,
                    Table_no = seat
                };

                entities.tbl_classdet.Add(detail);
            }

            entities.SaveChanges();

            // ✅ Display result
            gvShuffledStudents.DataSource = combinedStudents;
            gvShuffledStudents.DataBind();

            int totalNow = alreadyAllocatedCount + combinedStudents.Count;
            lblSelection.Text = $"✅ Departments: <b>{ddlDept1.SelectedItem.Text}</b> and <b>{ddlDept2.SelectedItem.Text}</b><br/>"
                              + $"✅ Class Capacity: <b>{capacity}</b><br/>"
                              + $"✅ Already Allocated: <b>{alreadyAllocatedCount}</b><br/>"
                              + $"✅ Newly Allocated: <b>{combinedStudents.Count}</b><br/>"
                              + $"✅ Total After Allocation: <b>{totalNow}</b>";

            lblSelection.ForeColor = totalNow >= capacity ? System.Drawing.Color.Red :
                                     alreadyAllocatedCount > 0 ? System.Drawing.Color.Orange :
                                     System.Drawing.Color.Green;
        }










        public class PageBorder : PdfPageEventHelper
    {
        public override void OnEndPage(PdfWriter writer, iTextSharp.text.Document document)
        {
            PdfContentByte cb = writer.DirectContent;
            cb.SetLineWidth(1f);
            cb.SetColorStroke(BaseColor.BLACK);

            float left = document.LeftMargin - 10;
            float bottom = document.BottomMargin - 10;
            float width = document.PageSize.Width - document.LeftMargin - document.RightMargin + 20;
            float height = document.PageSize.Height - document.TopMargin - document.BottomMargin + 20;

            cb.Rectangle(left, bottom, width, height);
            cb.Stroke();
        }
    }


        protected void btnGeneratePDF_Click(object sender, EventArgs e)
        {
            string classNo = ViewState["ClassNo"]?.ToString();
            if (string.IsNullOrEmpty(classNo))
            {
                lblSelection.Text = "❗ Invalid class.";
                lblSelection.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // Fetch all allocated students for this class from database
            var allocatedStudents = (from c in entities.tbl_classdet
                                     join s in entities.tbl_Student on c.Stu_id equals s.Stu_id
                                     join d in entities.tbl_Dept on (int)s.Dept equals d.Dept_id

                                     where c.Class_id == classNo
                                     orderby c.Table_no
                                     select new
                                     {
                                         s.Stu_id,
                                         s.Stu_name,
                                         DeptName = d.Dept_name,
                                         c.Table_no
                                     }).ToList();

            if (!allocatedStudents.Any())
            {
                lblSelection.Text = "❗ No students allocated to generate PDF.";
                lblSelection.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // Step 1: Create PDF (Landscape)
            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4.Rotate(), 40, 40, 40, 40);
            MemoryStream memoryStream = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, memoryStream);
            writer.PageEvent = new PageBorder(); // Custom page border class
            writer.CloseStream = false;
            pdfDoc.Open();

            // Step 2: Header
            PdfPTable headerTable = new PdfPTable(2);
            headerTable.TotalWidth = 500f;
            headerTable.LockedWidth = true;
            headerTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
            headerTable.SetWidths(new float[] { 1f, 4f });

            string imagePath = Server.MapPath("~/Images/college_logo.png");
            iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(imagePath);
            logo.ScaleAbsolute(70f, 70f);

            PdfPCell logoCell = new PdfPCell(logo);
            logoCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
            logoCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
            logoCell.VerticalAlignment = iTextSharp.text.Element.ALIGN_MIDDLE;
            headerTable.AddCell(logoCell);

            iTextSharp.text.Font headerFont = iTextSharp.text.FontFactory.GetFont("Arial", 16, iTextSharp.text.Font.BOLD);
            PdfPCell nameCell = new PdfPCell(new iTextSharp.text.Phrase("Velammal College of Engineering and Technology", headerFont));
            nameCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
            nameCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
            nameCell.VerticalAlignment = iTextSharp.text.Element.ALIGN_MIDDLE;
            headerTable.AddCell(nameCell);

            pdfDoc.Add(headerTable);
            pdfDoc.Add(new iTextSharp.text.Paragraph(" "));

            // Step 3: Title
            iTextSharp.text.Paragraph title = new iTextSharp.text.Paragraph(
                "Exam Hall Seat Allocation",
                iTextSharp.text.FontFactory.GetFont("Arial", 16, iTextSharp.text.Font.BOLD)
            );
            title.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            pdfDoc.Add(title);

            iTextSharp.text.Paragraph classPara = new iTextSharp.text.Paragraph(
                "Class Number: " + classNo,
                iTextSharp.text.FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD)
            );
            classPara.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            pdfDoc.Add(classPara);

            iTextSharp.text.Paragraph datePara = new iTextSharp.text.Paragraph(
                "Date: " + DateTime.Now.ToString("dd-MM-yyyy"),
                iTextSharp.text.FontFactory.GetFont("Arial", 12)
            );
            datePara.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
            pdfDoc.Add(datePara);

            pdfDoc.Add(new iTextSharp.text.Paragraph(" "));

            // Step 4: Seating Table
            int columns = 5;
            PdfPTable table = new PdfPTable(columns);
            table.WidthPercentage = 100;

            // Sort by seat number (e.g., A1, A2, ..., B1, ...)
            var sortedStudents = allocatedStudents.OrderBy(s => s.Table_no).ToList();

            foreach (var student in sortedStudents)
            {
                string cellText = $"{student.Stu_id}\n{student.Stu_name}\n{student.Table_no}\n{student.DeptName}";

                PdfPCell cell = new PdfPCell(new iTextSharp.text.Phrase(cellText, iTextSharp.text.FontFactory.GetFont("Arial", 11)));
                cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                cell.VerticalAlignment = iTextSharp.text.Element.ALIGN_MIDDLE;
                cell.MinimumHeight = 60f;
                cell.Border = iTextSharp.text.Rectangle.BOX;
                cell.BorderWidth = 1f;
                cell.BorderColor = iTextSharp.text.BaseColor.BLACK;
                table.AddCell(cell);
            }

            // Fill remaining empty cells to complete row
            int remaining = sortedStudents.Count() % columns;
            if (remaining != 0)
            {
                for (int i = 0; i < columns - remaining; i++)
                {
                    PdfPCell emptyCell = new PdfPCell(new iTextSharp.text.Phrase(""));
                    emptyCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    table.AddCell(emptyCell);
                }
            }

            pdfDoc.Add(table);
            pdfDoc.Close();

            // Step 5: Download
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", $"attachment; filename=SeatingGrid_{classNo}.pdf");
            Response.BinaryWrite(memoryStream.ToArray());
            Response.End();
        }





    }
}