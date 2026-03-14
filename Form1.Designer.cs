namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbtnCircle = new System.Windows.Forms.RadioButton();
            this.rbtnRectangle = new System.Windows.Forms.RadioButton();
            this.rbtnSquare = new System.Windows.Forms.RadioButton();
            this.grpSquare = new System.Windows.Forms.GroupBox();
            this.txtSideLength = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpRectangle = new System.Windows.Forms.GroupBox();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtLength = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Compute = new System.Windows.Forms.Button();
            this.grpCircle = new System.Windows.Forms.GroupBox();
            this.txtRadius = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.picCircle = new System.Windows.Forms.PictureBox();
            this.picSquare = new System.Windows.Forms.PictureBox();
            this.picRectangle = new System.Windows.Forms.PictureBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.grpSquare.SuspendLayout();
            this.grpRectangle.SuspendLayout();
            this.grpCircle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCircle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSquare)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRectangle)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbtnCircle);
            this.groupBox1.Controls.Add(this.rbtnRectangle);
            this.groupBox1.Controls.Add(this.rbtnSquare);
            this.groupBox1.Location = new System.Drawing.Point(38, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 131);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Shape";
            // 
            // rbtnCircle
            // 
            this.rbtnCircle.AutoSize = true;
            this.rbtnCircle.Location = new System.Drawing.Point(39, 93);
            this.rbtnCircle.Name = "rbtnCircle";
            this.rbtnCircle.Size = new System.Drawing.Size(51, 17);
            this.rbtnCircle.TabIndex = 3;
            this.rbtnCircle.TabStop = true;
            this.rbtnCircle.Text = "Circle";
            this.rbtnCircle.UseVisualStyleBackColor = true;
            this.rbtnCircle.CheckedChanged += new System.EventHandler(this.rbtnCircle_CheckedChanged);
            // 
            // rbtnRectangle
            // 
            this.rbtnRectangle.AutoSize = true;
            this.rbtnRectangle.Location = new System.Drawing.Point(39, 60);
            this.rbtnRectangle.Name = "rbtnRectangle";
            this.rbtnRectangle.Size = new System.Drawing.Size(74, 17);
            this.rbtnRectangle.TabIndex = 2;
            this.rbtnRectangle.TabStop = true;
            this.rbtnRectangle.Text = "Rectangle";
            this.rbtnRectangle.UseVisualStyleBackColor = true;
            this.rbtnRectangle.CheckedChanged += new System.EventHandler(this.rbtnRectangle_CheckedChanged);
            // 
            // rbtnSquare
            // 
            this.rbtnSquare.AutoSize = true;
            this.rbtnSquare.Location = new System.Drawing.Point(39, 28);
            this.rbtnSquare.Name = "rbtnSquare";
            this.rbtnSquare.Size = new System.Drawing.Size(59, 17);
            this.rbtnSquare.TabIndex = 1;
            this.rbtnSquare.TabStop = true;
            this.rbtnSquare.Text = "Square";
            this.rbtnSquare.UseVisualStyleBackColor = true;
            this.rbtnSquare.CheckedChanged += new System.EventHandler(this.rbtnSquare_CheckedChanged);
            // 
            // grpSquare
            // 
            this.grpSquare.Controls.Add(this.txtSideLength);
            this.grpSquare.Controls.Add(this.label1);
            this.grpSquare.Location = new System.Drawing.Point(38, 149);
            this.grpSquare.Name = "grpSquare";
            this.grpSquare.Size = new System.Drawing.Size(200, 82);
            this.grpSquare.TabIndex = 4;
            this.grpSquare.TabStop = false;
            this.grpSquare.Text = "Properties";
            this.grpSquare.Enter += new System.EventHandler(this.grpSquare_Enter);
            // 
            // txtSideLength
            // 
            this.txtSideLength.Location = new System.Drawing.Point(85, 34);
            this.txtSideLength.Name = "txtSideLength";
            this.txtSideLength.Size = new System.Drawing.Size(100, 20);
            this.txtSideLength.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Side Length";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // grpRectangle
            // 
            this.grpRectangle.Controls.Add(this.txtWidth);
            this.grpRectangle.Controls.Add(this.label3);
            this.grpRectangle.Controls.Add(this.txtLength);
            this.grpRectangle.Controls.Add(this.label2);
            this.grpRectangle.Location = new System.Drawing.Point(38, 243);
            this.grpRectangle.Name = "grpRectangle";
            this.grpRectangle.Size = new System.Drawing.Size(200, 113);
            this.grpRectangle.TabIndex = 6;
            this.grpRectangle.TabStop = false;
            this.grpRectangle.Text = "Properties";
            this.grpRectangle.Enter += new System.EventHandler(this.grpRectangle_Enter);
            // 
            // txtWidth
            // 
            this.txtWidth.Location = new System.Drawing.Point(76, 70);
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(100, 20);
            this.txtWidth.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Width";
            // 
            // txtLength
            // 
            this.txtLength.Location = new System.Drawing.Point(76, 34);
            this.txtLength.Name = "txtLength";
            this.txtLength.Size = new System.Drawing.Size(100, 20);
            this.txtLength.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Length";
            // 
            // Compute
            // 
            this.Compute.Location = new System.Drawing.Point(277, 168);
            this.Compute.Name = "Compute";
            this.Compute.Size = new System.Drawing.Size(75, 23);
            this.Compute.TabIndex = 7;
            this.Compute.Text = "Compute";
            this.Compute.UseVisualStyleBackColor = true;
            this.Compute.Click += new System.EventHandler(this.Compute_Click);
            // 
            // grpCircle
            // 
            this.grpCircle.Controls.Add(this.txtRadius);
            this.grpCircle.Controls.Add(this.label5);
            this.grpCircle.Location = new System.Drawing.Point(38, 362);
            this.grpCircle.Name = "grpCircle";
            this.grpCircle.Size = new System.Drawing.Size(200, 77);
            this.grpCircle.TabIndex = 8;
            this.grpCircle.TabStop = false;
            this.grpCircle.Text = "Properties";
            // 
            // txtRadius
            // 
            this.txtRadius.Location = new System.Drawing.Point(76, 34);
            this.txtRadius.Name = "txtRadius";
            this.txtRadius.Size = new System.Drawing.Size(100, 20);
            this.txtRadius.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 37);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Radius";
            // 
            // picCircle
            // 
            this.picCircle.ErrorImage = ((System.Drawing.Image)(resources.GetObject("picCircle.ErrorImage")));
            this.picCircle.Image = ((System.Drawing.Image)(resources.GetObject("picCircle.Image")));
            this.picCircle.Location = new System.Drawing.Point(277, 41);
            this.picCircle.Name = "picCircle";
            this.picCircle.Size = new System.Drawing.Size(128, 121);
            this.picCircle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCircle.TabIndex = 9;
            this.picCircle.TabStop = false;
            this.picCircle.Click += new System.EventHandler(this.picCircle_Click);
            // 
            // picSquare
            // 
            this.picSquare.ErrorImage = ((System.Drawing.Image)(resources.GetObject("picSquare.ErrorImage")));
            this.picSquare.Image = ((System.Drawing.Image)(resources.GetObject("picSquare.Image")));
            this.picSquare.Location = new System.Drawing.Point(277, 42);
            this.picSquare.Name = "picSquare";
            this.picSquare.Size = new System.Drawing.Size(128, 121);
            this.picSquare.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picSquare.TabIndex = 10;
            this.picSquare.TabStop = false;
            // 
            // picRectangle
            // 
            this.picRectangle.ErrorImage = ((System.Drawing.Image)(resources.GetObject("picRectangle.ErrorImage")));
            this.picRectangle.Image = ((System.Drawing.Image)(resources.GetObject("picRectangle.Image")));
            this.picRectangle.Location = new System.Drawing.Point(277, 42);
            this.picRectangle.Name = "picRectangle";
            this.picRectangle.Size = new System.Drawing.Size(128, 121);
            this.picRectangle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRectangle.TabIndex = 11;
            this.picRectangle.TabStop = false;
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(317, 253);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(35, 13);
            this.lblResult.TabIndex = 12;
            this.lblResult.Text = "label4";
            this.lblResult.Click += new System.EventHandler(this.lblResult_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.picCircle);
            this.Controls.Add(this.picRectangle);
            this.Controls.Add(this.picSquare);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.grpCircle);
            this.Controls.Add(this.Compute);
            this.Controls.Add(this.grpRectangle);
            this.Controls.Add(this.grpSquare);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpSquare.ResumeLayout(false);
            this.grpSquare.PerformLayout();
            this.grpRectangle.ResumeLayout(false);
            this.grpRectangle.PerformLayout();
            this.grpCircle.ResumeLayout(false);
            this.grpCircle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCircle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSquare)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRectangle)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbtnCircle;
        private System.Windows.Forms.RadioButton rbtnRectangle;
        private System.Windows.Forms.RadioButton rbtnSquare;
        private System.Windows.Forms.GroupBox grpSquare;
        private System.Windows.Forms.TextBox txtSideLength;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpRectangle;
        private System.Windows.Forms.TextBox txtLength;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtWidth;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button Compute;
        private System.Windows.Forms.GroupBox grpCircle;
        private System.Windows.Forms.TextBox txtRadius;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox picCircle;
        private System.Windows.Forms.PictureBox picSquare;
        private System.Windows.Forms.PictureBox picRectangle;
        private System.Windows.Forms.Label lblResult;
    }
}

