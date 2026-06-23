namespace qlquantrasua2
{
    partial class Fdieukhien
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
            this.btn_moForm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_moForm
            // 
            this.btn_moForm.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_moForm.Location = new System.Drawing.Point(133, 168);
            this.btn_moForm.Name = "btn_moForm";
            this.btn_moForm.Size = new System.Drawing.Size(207, 55);
            this.btn_moForm.TabIndex = 0;
            this.btn_moForm.Text = "Trang Đăng nhập";
            this.btn_moForm.UseVisualStyleBackColor = true;
            this.btn_moForm.Click += new System.EventHandler(this.btn_moForm_Click);
            // 
            // Fdieukhien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(556, 413);
            this.Controls.Add(this.btn_moForm);
            this.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "Fdieukhien";
            this.Text = "Form Điều Khiển";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_moForm;
    }
}

