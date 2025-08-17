namespace ElevatorTest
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
            btnStart = new Button();
            gvRequest = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            gvJob = new DataGridView();
            pbJob = new PictureBox();
            pbRequest = new PictureBox();
            pnlShaft = new Panel();
            btnDown4 = new Button();
            btnDown3 = new Button();
            btnUp3 = new Button();
            btnDown2 = new Button();
            btnUp2 = new Button();
            btnUp1 = new Button();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label4 = new Label();
            groupBox1 = new GroupBox();
            btnFloor4 = new Button();
            btnFloor3 = new Button();
            btnFloor2 = new Button();
            btnFloor1 = new Button();
            lblCurrentFloor = new Label();
            pbElevator = new PictureBox();
            lbl4 = new Label();
            gvSortedRequests = new DataGridView();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)gvRequest).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvJob).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbJob).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbRequest).BeginInit();
            pnlShaft.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbElevator).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvSortedRequests).BeginInit();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new Point(13, 20);
            btnStart.Margin = new Padding(4, 5, 4, 5);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(253, 38);
            btnStart.TabIndex = 0;
            btnStart.Text = "Test Çağrısı";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += button1_Click;
            // 
            // gvRequest
            // 
            gvRequest.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gvRequest.Location = new Point(866, 29);
            gvRequest.Margin = new Padding(4, 5, 4, 5);
            gvRequest.Name = "gvRequest";
            gvRequest.RowHeadersWidth = 62;
            gvRequest.Size = new Size(759, 382);
            gvRequest.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(783, 46);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(49, 25);
            label1.TabIndex = 2;
            label1.Text = "İstek";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(783, 471);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(59, 25);
            label2.TabIndex = 4;
            label2.Text = "Görev";
            // 
            // gvJob
            // 
            gvJob.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gvJob.Location = new Point(866, 471);
            gvJob.Margin = new Padding(4, 5, 4, 5);
            gvJob.Name = "gvJob";
            gvJob.RowHeadersWidth = 62;
            gvJob.Size = new Size(759, 382);
            gvJob.TabIndex = 3;
            // 
            // pbJob
            // 
            pbJob.Location = new Point(846, 454);
            pbJob.Margin = new Padding(4, 5, 4, 5);
            pbJob.Name = "pbJob";
            pbJob.Size = new Size(796, 418);
            pbJob.TabIndex = 5;
            pbJob.TabStop = false;
            // 
            // pbRequest
            // 
            pbRequest.Location = new Point(846, 14);
            pbRequest.Margin = new Padding(4, 5, 4, 5);
            pbRequest.Name = "pbRequest";
            pbRequest.Size = new Size(796, 418);
            pbRequest.TabIndex = 6;
            pbRequest.TabStop = false;
            // 
            // pnlShaft
            // 
            pnlShaft.Controls.Add(btnDown4);
            pnlShaft.Controls.Add(btnDown3);
            pnlShaft.Controls.Add(btnUp3);
            pnlShaft.Controls.Add(btnDown2);
            pnlShaft.Controls.Add(btnUp2);
            pnlShaft.Controls.Add(btnUp1);
            pnlShaft.Controls.Add(label8);
            pnlShaft.Controls.Add(label7);
            pnlShaft.Controls.Add(label6);
            pnlShaft.Controls.Add(label4);
            pnlShaft.Controls.Add(groupBox1);
            pnlShaft.Controls.Add(lblCurrentFloor);
            pnlShaft.Controls.Add(pbElevator);
            pnlShaft.Controls.Add(lbl4);
            pnlShaft.Location = new Point(36, 93);
            pnlShaft.Name = "pnlShaft";
            pnlShaft.Size = new Size(574, 915);
            pnlShaft.TabIndex = 7;
            // 
            // btnDown4
            // 
            btnDown4.Location = new Point(435, 125);
            btnDown4.Name = "btnDown4";
            btnDown4.Size = new Size(102, 34);
            btnDown4.TabIndex = 17;
            btnDown4.Tag = "4_Down";
            btnDown4.Text = "Down";
            btnDown4.UseVisualStyleBackColor = true;
            // 
            // btnDown3
            // 
            btnDown3.Location = new Point(435, 333);
            btnDown3.Name = "btnDown3";
            btnDown3.Size = new Size(102, 34);
            btnDown3.TabIndex = 16;
            btnDown3.Tag = "3_Down";
            btnDown3.Text = "Down";
            btnDown3.UseVisualStyleBackColor = true;
            // 
            // btnUp3
            // 
            btnUp3.Location = new Point(435, 293);
            btnUp3.Name = "btnUp3";
            btnUp3.Size = new Size(102, 34);
            btnUp3.TabIndex = 15;
            btnUp3.Tag = "3_Up";
            btnUp3.Text = "Up";
            btnUp3.UseVisualStyleBackColor = true;
            // 
            // btnDown2
            // 
            btnDown2.Location = new Point(435, 493);
            btnDown2.Name = "btnDown2";
            btnDown2.Size = new Size(102, 34);
            btnDown2.TabIndex = 14;
            btnDown2.Tag = "2_Down";
            btnDown2.Text = "Down";
            btnDown2.UseVisualStyleBackColor = true;
            // 
            // btnUp2
            // 
            btnUp2.Location = new Point(435, 453);
            btnUp2.Name = "btnUp2";
            btnUp2.Size = new Size(102, 34);
            btnUp2.TabIndex = 13;
            btnUp2.Tag = "2_Up";
            btnUp2.Text = "Up";
            btnUp2.UseVisualStyleBackColor = true;
            // 
            // btnUp1
            // 
            btnUp1.Location = new Point(435, 618);
            btnUp1.Name = "btnUp1";
            btnUp1.Size = new Size(102, 34);
            btnUp1.TabIndex = 12;
            btnUp1.Tag = "1_Up";
            btnUp1.Text = "Up";
            btnUp1.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(377, 134);
            label8.Name = "label8";
            label8.Size = new Size(52, 25);
            label8.TabIndex = 11;
            label8.Text = "Kat 4";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(377, 324);
            label7.Name = "label7";
            label7.Size = new Size(52, 25);
            label7.TabIndex = 10;
            label7.Text = "Kat 3";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(377, 486);
            label6.Name = "label6";
            label6.Size = new Size(52, 25);
            label6.TabIndex = 9;
            label6.Text = "Kat 2";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(377, 623);
            label4.Name = "label4";
            label4.Size = new Size(52, 25);
            label4.TabIndex = 7;
            label4.Text = "Kat 1";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnFloor4);
            groupBox1.Controls.Add(btnFloor3);
            groupBox1.Controls.Add(btnFloor2);
            groupBox1.Controls.Add(btnFloor1);
            groupBox1.Location = new Point(0, 694);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(127, 186);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            // 
            // btnFloor4
            // 
            btnFloor4.Location = new Point(6, 141);
            btnFloor4.Name = "btnFloor4";
            btnFloor4.Size = new Size(112, 34);
            btnFloor4.TabIndex = 10;
            btnFloor4.Text = "4";
            btnFloor4.UseVisualStyleBackColor = true;
            btnFloor4.Click += btnFloor4_Click;
            // 
            // btnFloor3
            // 
            btnFloor3.Location = new Point(6, 101);
            btnFloor3.Name = "btnFloor3";
            btnFloor3.Size = new Size(112, 34);
            btnFloor3.TabIndex = 9;
            btnFloor3.Text = "3";
            btnFloor3.UseVisualStyleBackColor = true;
            btnFloor3.Click += btnFloor3_Click;
            // 
            // btnFloor2
            // 
            btnFloor2.Location = new Point(6, 61);
            btnFloor2.Name = "btnFloor2";
            btnFloor2.Size = new Size(112, 34);
            btnFloor2.TabIndex = 8;
            btnFloor2.Text = "2";
            btnFloor2.UseVisualStyleBackColor = true;
            btnFloor2.Click += btnFloor2_Click;
            // 
            // btnFloor1
            // 
            btnFloor1.Location = new Point(6, 21);
            btnFloor1.Name = "btnFloor1";
            btnFloor1.Size = new Size(112, 34);
            btnFloor1.TabIndex = 7;
            btnFloor1.Text = "1";
            btnFloor1.UseVisualStyleBackColor = true;
            btnFloor1.Click += btnFloor1_Click;
            // 
            // lblCurrentFloor
            // 
            lblCurrentFloor.AutoSize = true;
            lblCurrentFloor.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblCurrentFloor.Location = new Point(222, 12);
            lblCurrentFloor.Name = "lblCurrentFloor";
            lblCurrentFloor.Size = new Size(67, 28);
            lblCurrentFloor.TabIndex = 5;
            lblCurrentFloor.Text = "Kat: 0";
            // 
            // pbElevator
            // 
            pbElevator.Image = (Image)resources.GetObject("pbElevator.Image");
            pbElevator.Location = new Point(152, 733);
            pbElevator.Name = "pbElevator";
            pbElevator.Size = new Size(111, 179);
            pbElevator.SizeMode = PictureBoxSizeMode.StretchImage;
            pbElevator.TabIndex = 4;
            pbElevator.TabStop = false;
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.Location = new Point(442, 134);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(0, 25);
            lbl4.TabIndex = 0;
            // 
            // gvSortedRequests
            // 
            gvSortedRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gvSortedRequests.Location = new Point(846, 903);
            gvSortedRequests.Name = "gvSortedRequests";
            gvSortedRequests.RowHeadersWidth = 62;
            gvSortedRequests.Size = new Size(779, 318);
            gvSortedRequests.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(722, 928);
            label3.Name = "label3";
            label3.Size = new Size(110, 25);
            label3.TabIndex = 9;
            label3.Text = "Sıralı İstekler";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1758, 1236);
            Controls.Add(label3);
            Controls.Add(gvSortedRequests);
            Controls.Add(pnlShaft);
            Controls.Add(label2);
            Controls.Add(gvJob);
            Controls.Add(label1);
            Controls.Add(gvRequest);
            Controls.Add(btnStart);
            Controls.Add(pbJob);
            Controls.Add(pbRequest);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)gvRequest).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvJob).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbJob).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbRequest).EndInit();
            pnlShaft.ResumeLayout(false);
            pnlShaft.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbElevator).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvSortedRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStart;
    private DataGridView gvRequest;
    private Label label1;
    private Label label2;
    private DataGridView gvJob;
    private PictureBox pbJob;
    private PictureBox pbRequest;
        private Panel pnlShaft;
        private Label lbl4;
        private PictureBox pbElevator;
        private Label lblCurrentFloor;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label4;
        private GroupBox groupBox1;
        private Button btnFloor4;
        private Button btnFloor3;
        private Button btnFloor2;
        private Button btnFloor1;
        private Button btnDown3;
        private Button btnUp3;
        private Button btnDown2;
        private Button btnUp2;
        private Button btnUp1;
        private Button btnDown4;
        private DataGridView gvSortedRequests;
        private Label label3;
    }
}
