namespace WindowForm
{
    partial class Form2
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
            this.btnShowPart1 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnMessageBox = new System.Windows.Forms.Button();
            this.btnWithImge = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnShowPart1
            // 
            this.btnShowPart1.Location = new System.Drawing.Point(78, 47);
            this.btnShowPart1.Name = "btnShowPart1";
            this.btnShowPart1.Size = new System.Drawing.Size(180, 81);
            this.btnShowPart1.TabIndex = 0;
            this.btnShowPart1.Text = "Show Form 1";
            this.btnShowPart1.UseVisualStyleBackColor = true;
            this.btnShowPart1.Click += new System.EventHandler(this.btnShowPart1_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(78, 207);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(180, 81);
            this.button1.TabIndex = 2;
            this.button1.Text = "Show as dialog";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnMessageBox
            // 
            this.btnMessageBox.Location = new System.Drawing.Point(363, 47);
            this.btnMessageBox.Name = "btnMessageBox";
            this.btnMessageBox.Size = new System.Drawing.Size(180, 81);
            this.btnMessageBox.TabIndex = 3;
            this.btnMessageBox.Text = "Show Form 1";
            this.btnMessageBox.UseVisualStyleBackColor = true;
            this.btnMessageBox.Click += new System.EventHandler(this.btnMessageBox_Click);
            // 
            // btnWithImge
            // 
            this.btnWithImge.Location = new System.Drawing.Point(363, 207);
            this.btnWithImge.Name = "btnWithImge";
            this.btnWithImge.Size = new System.Drawing.Size(180, 81);
            this.btnWithImge.TabIndex = 4;
            this.btnWithImge.Text = "Show Form with image";
            this.btnWithImge.UseVisualStyleBackColor = true;
            this.btnWithImge.Click += new System.EventHandler(this.button2_Click);
            // 
            // btn3
            // 
            this.btn3.Location = new System.Drawing.Point(644, 47);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(180, 81);
            this.btn3.TabIndex = 5;
            this.btn3.Text = "Default button";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.btn3_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(958, 360);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btnWithImge);
            this.Controls.Add(this.btnMessageBox);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnShowPart1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnShowPart1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnMessageBox;
        private System.Windows.Forms.Button btnWithImge;
        private System.Windows.Forms.Button btn3;
    }
}