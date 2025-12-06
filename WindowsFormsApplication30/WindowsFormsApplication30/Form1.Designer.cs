namespace WindowsFormApplication12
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
this.txtName = new System.Windows.Forms.TextBox();
this.gbMood = new System.Windows.Forms.GroupBox();
this.rbSleepy = new System.Windows.Forms.RadioButton();
this.rbStressed = new System.Windows.Forms.RadioButton();
this.rbHappy = new System.Windows.Forms.RadioButton();
this.chkInspired = new System.Windows.Forms.CheckBox();
this.label2 = new System.Windows.Forms.Label();
this.chkTired = new System.Windows.Forms.CheckBox();
this.chkExcited = new System.Windows.Forms.CheckBox();
this.cmbColor = new System.Windows.Forms.ComboBox();
this.label3 = new System.Windows.Forms.Label();
this.label4 = new System.Windows.Forms.Label();
this.lstPreview = new System.Windows.Forms.ListBox();
this.preview = new System.Windows.Forms.Button();
this.Generate = new System.Windows.Forms.Button();
this.close = new System.Windows.Forms.Button();
this.gbMood.SuspendLayout();
this.SuspendLayout();
// 
// label1
// 
this.label1.AutoSize = true;
this.label1.Location = new System.Drawing.Point(12, 9);
this.label1.Name = "label1";
this.label1.Size = new System.Drawing.Size(81, 15);
this.label1.TabIndex = 0;
this.label1.Text = "Enter Your Name:";
// 
// txtName
// 
this.txtName.Location = new System.Drawing.Point(99, 6);
this.txtName.Name = "txtName";
this.txtName.Size = new System.Drawing.Size(116, 20);
this.txtName.TabIndex = 1;
// 
// gbMood
// 
this.gbMood.Controls.Add(this.rbSleepy);
this.gbMood.Controls.Add(this.rbStressed);
this.gbMood.Controls.Add(this.rbHappy);
this.gbMood.Location = new System.Drawing.Point(15, 32);
this.gbMood.Name = "gbMood";
this.gbMood.Size = new System.Drawing.Size(363, 51);
this.gbMood.TabIndex = 2;
this.gbMood.TabStop = false;
this.gbMood.Text = "Choose Your Mood";
// 
// rbSleepy
// 
this.rbSleepy.AutoSize = true;
this.rbSleepy.Location = new System.Drawing.Point(165, 19);
this.rbSleepy.Name = "rbSleepy";
this.rbSleepy.Size = new System.Drawing.Size(54, 19);
this.rbSleepy.TabIndex = 2;
this.rbSleepy.TabStop = true;
this.rbSleepy.Text = "Sleepy";
this.rbSleepy.UseVisualStyleBackColor = true;
// 
// rbStressed
// 
this.rbStressed.AutoSize = true;
this.rbStressed.Location = new System.Drawing.Point(84, 19);
this.rbStressed.Name = "rbStressed";
this.rbStressed.Size = new System.Drawing.Size(61, 19);
this.rbStressed.TabIndex = 1;
this.rbStressed.TabStop = true;
this.rbStressed.Text = "Stressed";
this.rbStressed.UseVisualStyleBackColor = true;
// 
// rbHappy
// 
this.rbHappy.AutoSize = true;
this.rbHappy.Location = new System.Drawing.Point(16, 16);
this.rbHappy.Name = "rbHappy";
this.rbHappy.Size = new System.Drawing.Size(55, 19);
this.rbHappy.TabIndex = 0;
this.rbHappy.TabStop = true;
this.rbHappy.Text = "Happy ";
this.rbHappy.UseVisualStyleBackColor = true;
// 
// chkInspired
// 
this.chkInspired.AutoSize = true;
this.chkInspired.Location = new System.Drawing.Point(110, 95);
this.chkInspired.Name = "chkInspired";
this.chkInspired.Size = new System.Drawing.Size(58, 19);
this.chkInspired.TabIndex = 3;
this.chkInspired.Text = "Inspired";
this.chkInspired.UseVisualStyleBackColor = true;
// 
// label2
// 
this.label2.AutoSize = true;
this.label2.Location = new System.Drawing.Point(17, 95);
this.label2.Name = "label2";
this.label2.Size = new System.Drawing.Size(87, 15);
this.label2.TabIndex = 4;
this.label2.Text = "Additional Feelings:";
// 
// chkTired
// 
this.chkTired.AutoSize = true;
this.chkTired.Location = new System.Drawing.Point(174, 94);
this.chkTired.Name = "chkTired";
this.chkTired.Size = new System.Drawing.Size(47, 19);
this.chkTired.TabIndex = 5;
this.chkTired.Text = "Tired";
this.chkTired.UseVisualStyleBackColor = true;
// 
// chkExcited
// 
this.chkExcited.AutoSize = true;
this.chkExcited.Location = new System.Drawing.Point(227, 95);
this.chkExcited.Name = "chkExcited";
this.chkExcited.Size = new System.Drawing.Size(57, 19);
this.chkExcited.TabIndex = 6;
this.chkExcited.Text = "Excited";
this.chkExcited.UseVisualStyleBackColor = true;
// 
// cmbColor
// 
this.cmbColor.FormattingEnabled = true;
this.cmbColor.Items.AddRange(new object[] {
            "Red",
            " Blue",
            "Green"});
this.cmbColor.Location = new System.Drawing.Point(99, 124);
this.cmbColor.Name = "cmbColor";
this.cmbColor.Size = new System.Drawing.Size(185, 23);
this.cmbColor.TabIndex = 7;
// 
// label3
// 
this.label3.AutoSize = true;
this.label3.Location = new System.Drawing.Point(17, 124);
this.label3.Name = "label3";
this.label3.Size = new System.Drawing.Size(69, 15);
this.label3.TabIndex = 8;
this.label3.Text = "Favorite Color:";
// 
// label4
// 
this.label4.AutoSize = true;
this.label4.Location = new System.Drawing.Point(17, 164);
this.label4.Name = "label4";
this.label4.Size = new System.Drawing.Size(74, 15);
this.label4.TabIndex = 9;
this.label4.Text = "Your Selections:";
// 
// lstPreview
// 
this.lstPreview.FormattingEnabled = true;
this.lstPreview.ItemHeight = 15;
this.lstPreview.Location = new System.Drawing.Point(15, 197);
this.lstPreview.Name = "lstPreview";
this.lstPreview.Size = new System.Drawing.Size(238, 109);
this.lstPreview.TabIndex = 10;
// 
// preview
// 
this.preview.Location = new System.Drawing.Point(284, 183);
this.preview.Name = "preview";
this.preview.Size = new System.Drawing.Size(85, 37);
this.preview.TabIndex = 11;
this.preview.Text = "Preview";
this.preview.UseVisualStyleBackColor = true;
// 
// Generate
// 
this.Generate.Location = new System.Drawing.Point(284, 226);
this.Generate.Name = "Generate";
this.Generate.Size = new System.Drawing.Size(85, 31);
this.Generate.TabIndex = 12;
this.Generate.Text = "Generate";
this.Generate.UseVisualStyleBackColor = true;
this.Generate.Click += new System.EventHandler(this.button2_Click);
// 
// close
// 
this.close.Location = new System.Drawing.Point(284, 263);
this.close.Name = "close";
this.close.Size = new System.Drawing.Size(85, 32);
this.close.TabIndex = 13;
this.close.Text = "Close";
this.close.UseVisualStyleBackColor = true;
// 
// Form1
// 
this.AutoScaleDimensions = new System.Drawing.SizeF(5F, 15F);
this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
this.BackColor = System.Drawing.Color.LightBlue;
this.ClientSize = new System.Drawing.Size(390, 341);
this.Controls.Add(this.close);
this.Controls.Add(this.Generate);
this.Controls.Add(this.preview);
this.Controls.Add(this.lstPreview);
this.Controls.Add(this.label4);
this.Controls.Add(this.label3);
this.Controls.Add(this.cmbColor);
this.Controls.Add(this.chkExcited);
this.Controls.Add(this.chkTired);
this.Controls.Add(this.label2);
this.Controls.Add(this.chkInspired);
this.Controls.Add(this.gbMood);
this.Controls.Add(this.txtName);
this.Controls.Add(this.label1);
this.Font = new System.Drawing.Font("Arial Narrow", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
this.Name = "Form1";
this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
this.Text = "Form1";
this.gbMood.ResumeLayout(false);
this.gbMood.PerformLayout();
this.ResumeLayout(false);
this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.GroupBox gbMood;
        private System.Windows.Forms.RadioButton rbSleepy;
        private System.Windows.Forms.RadioButton rbStressed;
        private System.Windows.Forms.RadioButton rbHappy;
        private System.Windows.Forms.CheckBox chkInspired;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkTired;
        private System.Windows.Forms.CheckBox chkExcited;
        private System.Windows.Forms.ComboBox cmbColor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox lstPreview;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button preview;
        private System.Windows.Forms.Button Generate;
        private System.Windows.Forms.Button close;
    }
}

}

System.Windows.Forms.Button btnClear;
    }
}

rivate System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkTired;
        private System.Windows.Forms.CheckBox chkExcited;
        private System.Windows.Forms.ComboBox cmbColor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox IstPreview;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnClear;
    }
}

