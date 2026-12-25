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

        private void calculateAreaBtn_Click(object sender, EventArgs e)
        {
            double radius;
            if (!double.TryParse(radiusTb.Text, out radius) || radius < 0)
            {
                areaTb.Text = "";
                MessageBox.Show("กรุณากรอกค่ารัศมีให้ถูกต้อง", "System",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            double area = Math.PI * Math.Pow(radius, 2);
            areaTb.Text = area.ToString("F2");
        }

        private void studentPic_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image|*.jpg;*.jpeg;*.png;*.bmp";
            if (dlg.ShowDialog() == DialogResult.OK)
                studentPic.ImageLocation = dlg.FileName;
        }

        private void studentPic_Paint(object sender, PaintEventArgs e)
        {
            if (studentPic.Image == null)
                TextRenderer.DrawText(e.Graphics, "คลิกเพื่อใส่รูป", Font,
                    studentPic.ClientRectangle, Color.Gray);
        }
    }
}
