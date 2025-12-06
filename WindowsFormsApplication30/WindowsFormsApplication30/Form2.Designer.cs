namespace AffirmationApp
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
            this.lblGreeting = new System.Windows.Forms.Label();
            this.lblAffirmation = new System.Windows.Forms.Label();
            this.LBLCOLOR = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblGreeting
            // 
            this.lblGreeting.Location = new System.Drawing.Point(0, 0);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Size = new System.Drawing.Size(100, 23);
            this.lblGreeting.TabIndex = 2;
            // 
            // lblAffirmation
            // 
            this.lblAffirmation.Location = new System.Drawing.Point(0, 0);
            this.lblAffirmation.Name = "lblAffirmation";
            this.lblAffirmation.Size = new System.Drawing.Size(100, 23);
            this.lblAffirmation.TabIndex = 1;
            // 
            // LBLCOLOR
            // 
            this.LBLCOLOR.Location = new System.Drawing.Point(0, 0);
            this.LBLCOLOR.Name = "LBLCOLOR";
            this.LBLCOLOR.Size = new System.Drawing.Size(100, 23);
            this.LBLCOLOR.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(0, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 0;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // Form2
            // 
            this.ClientSize = new System.Drawing.Size(400, 200);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblAffirmation);
            this.Controls.Add(this.lblGreeting);
            this.Name = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load_1);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label LBLNAME;
        private System.Windows.Forms.Label LBLCOLOR;

    }
}