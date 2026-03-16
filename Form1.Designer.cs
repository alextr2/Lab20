namespace OOP_Lab20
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
            this.label1 = new System.Windows.Forms.Label();
            this.a_TextBox = new System.Windows.Forms.TextBox();
            this.b_TextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Linear_label = new System.Windows.Forms.Label();
            this.Linear_button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Лінійне рівняння ах + b = 0";
            // 
            // a_TextBox
            // 
            this.a_TextBox.Location = new System.Drawing.Point(34, 25);
            this.a_TextBox.Name = "a_TextBox";
            this.a_TextBox.Size = new System.Drawing.Size(100, 20);
            this.a_TextBox.TabIndex = 1;
            // 
            // b_TextBox
            // 
            this.b_TextBox.Location = new System.Drawing.Point(34, 51);
            this.b_TextBox.Name = "b_TextBox";
            this.b_TextBox.Size = new System.Drawing.Size(100, 20);
            this.b_TextBox.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(22, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "a =";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(22, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "b =";
            // 
            // Linear_label
            // 
            this.Linear_label.AutoSize = true;
            this.Linear_label.Location = new System.Drawing.Point(12, 103);
            this.Linear_label.Name = "Linear_label";
            this.Linear_label.Size = new System.Drawing.Size(10, 13);
            this.Linear_label.TabIndex = 7;
            this.Linear_label.Text = " ";
            // 
            // Linear_button
            // 
            this.Linear_button.Location = new System.Drawing.Point(59, 77);
            this.Linear_button.Name = "Linear_button";
            this.Linear_button.Size = new System.Drawing.Size(75, 23);
            this.Linear_button.TabIndex = 8;
            this.Linear_button.Text = "OK";
            this.Linear_button.UseVisualStyleBackColor = true;
            this.Linear_button.Click += new System.EventHandler(this.Linear_button_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Linear_button);
            this.Controls.Add(this.Linear_label);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.b_TextBox);
            this.Controls.Add(this.a_TextBox);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox a_TextBox;
        private System.Windows.Forms.TextBox b_TextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label Linear_label;
        private System.Windows.Forms.Button Linear_button;
    }
}

