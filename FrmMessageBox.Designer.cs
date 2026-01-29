namespace WindowForm
{
    partial class FrmMessageBox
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
            this.btnShowMes = new System.Windows.Forms.Button();
            this.btnMessageWTitel = new System.Windows.Forms.Button();
            this.CheckBox = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnShowMes
            // 
            this.btnShowMes.Location = new System.Drawing.Point(45, 61);
            this.btnShowMes.Name = "btnShowMes";
            this.btnShowMes.Size = new System.Drawing.Size(262, 67);
            this.btnShowMes.TabIndex = 1;
            this.btnShowMes.Text = "ShowMessage";
            this.btnShowMes.UseVisualStyleBackColor = true;
            this.btnShowMes.Click += new System.EventHandler(this.btnShowMes_Click);
            // 
            // btnMessageWTitel
            // 
            this.btnMessageWTitel.Location = new System.Drawing.Point(378, 61);
            this.btnMessageWTitel.Name = "btnMessageWTitel";
            this.btnMessageWTitel.Size = new System.Drawing.Size(262, 67);
            this.btnMessageWTitel.TabIndex = 2;
            this.btnMessageWTitel.Text = "Message With Title";
            this.btnMessageWTitel.UseVisualStyleBackColor = true;
            this.btnMessageWTitel.Click += new System.EventHandler(this.btnMessageWTitel_Click);
            // 
            // CheckBox
            // 
            this.CheckBox.Location = new System.Drawing.Point(45, 175);
            this.CheckBox.Name = "CheckBox";
            this.CheckBox.Size = new System.Drawing.Size(328, 105);
            this.CheckBox.TabIndex = 3;
            this.CheckBox.Text = "Check Box/ Radio / Group";
            this.CheckBox.UseVisualStyleBackColor = true;
            this.CheckBox.Click += new System.EventHandler(this.CheckBox_Click);
            // 
            // FrmMessageBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.CheckBox);
            this.Controls.Add(this.btnMessageWTitel);
            this.Controls.Add(this.btnShowMes);
            this.Name = "FrmMessageBox";
            this.Text = "FrmMessageBox";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnShowMes;
        private System.Windows.Forms.Button btnMessageWTitel;
        private System.Windows.Forms.Button CheckBox;
    }
}