namespace quiz_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void helloBtn_Click(object sender, EventArgs e)
        {
            helloBtn.Text = "hello";
        }

        private void helloBtn_MouseHover(object sender, EventArgs e)
        {
            helloBtn.Text = "sawadee";
        }

        // พื้นที่วงกลม = π × r²
        private void calculateAreaBtn_Click(object sender, EventArgs e)
        {
            double radius;
            if (!double.TryParse(radiusTb.Text, out radius) || radius < 0)
            {
                areaTb.Text = "";
                MessageBox.Show("Please enter a valid radius", "System",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            double area = Math.PI * Math.Pow(radius, 2);
            areaTb.Text = area.ToString("F2");
        }

        // คลิกกรอบรูปเพื่อเลือกรูปนักศึกษา
        private void studentPic_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image|*.jpg;*.jpeg;*.png;*.bmp";
            if (dlg.ShowDialog() == DialogResult.OK)
                studentPic.ImageLocation = dlg.FileName;
        }

        // ยังไม่มีรูป: แสดงข้อความ placeholder ในกรอบ
        private void studentPic_Paint(object sender, PaintEventArgs e)
        {
            if (studentPic.Image == null)
                TextRenderer.DrawText(e.Graphics, "คลิกเพื่อใส่รูป", Font,
                    studentPic.ClientRectangle, Color.Gray);
        }
    }
}
