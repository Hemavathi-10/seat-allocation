namespace Seat_Allocation
{
    internal class Paragraph
    {
        private string v;

        public Paragraph(string v)
        {
            this.v = v;
        }

        public Paragraph(string v, iTextSharp.text.Font font)
        {
            this.v = v;
        }

        public int Alignment { get; internal set; }
    }
}