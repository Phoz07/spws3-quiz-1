namespace quiz_1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            helloBtn = new Button();
            calculateAreaBtn = new Button();
            radiusTb = new TextBox();
            areaTb = new TextBox();
            radiusLb = new Label();
            areaLb = new Label();
            studentPic = new PictureBox();
            nameLb = new Label();
            studentIdLb = new Label();
            ((System.ComponentModel.ISupportInitialize)studentPic).BeginInit();
            SuspendLayout();
            // 
            // helloBtn
            // 
            helloBtn.Location = new Point(61, 84);
            helloBtn.Name = "helloBtn";
            helloBtn.Size = new Size(144, 55);
            helloBtn.TabIndex = 0;
            helloBtn.Text = "hello world";
            helloBtn.UseVisualStyleBackColor = true;
            helloBtn.Click += helloBtn_Click;
            helloBtn.MouseHover += helloBtn_MouseHover;
            // 
            // calculateAreaBtn
            // 
            calculateAreaBtn.Location = new Point(61, 360);
            calculateAreaBtn.Name = "calculateAreaBtn";
            calculateAreaBtn.Size = new Size(94, 29);
            calculateAreaBtn.TabIndex = 1;
            calculateAreaBtn.Text = "calculate";
            calculateAreaBtn.UseVisualStyleBackColor = true;
            calculateAreaBtn.Click += calculateAreaBtn_Click;
            // 
            // radiusTb
            // 
            radiusTb.Location = new Point(61, 312);
            radiusTb.Name = "radiusTb";
            radiusTb.Size = new Size(125, 27);
            radiusTb.TabIndex = 2;
            // 
            // areaTb
            // 
            areaTb.Location = new Point(232, 312);
            areaTb.Name = "areaTb";
            areaTb.Size = new Size(125, 27);
            areaTb.TabIndex = 3;
            // 
            // radiusLb
            // 
            radiusLb.AutoSize = true;
            radiusLb.Location = new Point(61, 276);
            radiusLb.Name = "radiusLb";
            radiusLb.Size = new Size(49, 20);
            radiusLb.TabIndex = 4;
            radiusLb.Text = "radius";
            // 
            // areaLb
            // 
            areaLb.AutoSize = true;
            areaLb.Location = new Point(232, 276);
            areaLb.Name = "areaLb";
            areaLb.Size = new Size(38, 20);
            areaLb.TabIndex = 5;
            areaLb.Text = "area";
            // 
            // studentPic
            // 
            studentPic.BorderStyle = BorderStyle.FixedSingle;
            studentPic.Cursor = Cursors.Hand;
            studentPic.Image = (Image)resources.GetObject("studentPic.Image");
            studentPic.Location = new Point(590, 40);
            studentPic.Name = "studentPic";
            studentPic.Size = new Size(160, 200);
            studentPic.SizeMode = PictureBoxSizeMode.Zoom;
            studentPic.TabIndex = 6;
            studentPic.TabStop = false;
            studentPic.Click += studentPic_Click;
            studentPic.Paint += studentPic_Paint;
            // 
            // nameLb
            // 
            nameLb.Location = new Point(410, 256);
            nameLb.Name = "nameLb";
            nameLb.Size = new Size(340, 30);
            nameLb.TabIndex = 7;
            nameLb.Text = "Name: Sakditad Pinkaew";
            nameLb.TextAlign = ContentAlignment.MiddleRight;
            // 
            // studentIdLb
            // 
            studentIdLb.Location = new Point(410, 290);
            studentIdLb.Name = "studentIdLb";
            studentIdLb.Size = new Size(340, 30);
            studentIdLb.TabIndex = 8;
            studentIdLb.Text = "Student ID: 67070174";
            studentIdLb.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(studentIdLb);
            Controls.Add(nameLb);
            Controls.Add(studentPic);
            Controls.Add(areaLb);
            Controls.Add(radiusLb);
            Controls.Add(areaTb);
            Controls.Add(radiusTb);
            Controls.Add(calculateAreaBtn);
            Controls.Add(helloBtn);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)studentPic).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button helloBtn;
        private Button calculateAreaBtn;
        private TextBox radiusTb;
        private TextBox areaTb;
        private Label radiusLb;
        private Label areaLb;
        private PictureBox studentPic;
        private Label nameLb;
        private Label studentIdLb;
    }
}
