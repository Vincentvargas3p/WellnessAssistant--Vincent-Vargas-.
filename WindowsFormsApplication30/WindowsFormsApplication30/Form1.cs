using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormApplication12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPreview(object sender, EventArgs e)
        {
            btnPreview.Items.Clear();

            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your name.");
                return;
            }

            string mood = "";
            if (rbHappy.Checked) mood = "Happy";
            if (rbStressed.Checked) mood = "Stressed";
            if (rbSleepy.Checked) mood = "Sleepy";

            if (mood == "")
            {
                MessageBox.Show("Please select your mood.");
                return;
            }

            string feelings = "";
            if (chkInspired.Checked) feelings += "Inspired ";
            if (chkTired.Checked) feelings += "Tired ";
            if (chkExcited.Checked) feelings += "Excited ";

            btnPreview.Items.Add("Name: " + txtName.Text);
            btnPreview.Items.Add("Mood: " + mood);
            btnPreview.Items.Add("Additional Feelings: " + (feelings == "" ? "None" : feelings));

            if (cmbColor.SelectedIndex != -1)
                btnPreview.Items.Add("Favorite Color: " + cmbColor.SelectedItem.ToString());
            else
                btnPreview.Items.Add("Favorite Color: (None)");
        }

        private void btnGenerate(object sender, EventArgs e)
        {
            string mood = "";
            if (rbHappy.Checked) mood = "Happy";
            if (rbStressed.Checked) mood = "Stressed";
            if (rbSleepy.Checked) mood = "Sleepy";

            if (txtName.Text.Trim() == "" || mood == "" || cmbColor.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all fields before generating.");
                return;
            }
            Form2 frm = new Form2(txtName.Text, mood, cmbColor.SelectedItem.ToString());
            frm.ShowDialog(this);

            MessageBox.Show("Affirmation generated!");
        }

        private void btnClear(object sender, EventArgs e)
        {
            txtName.Clear();

            rbHappy.Checked = false;
            rbStressed.Checked = false;
            rbSleepy.Checked = false;

            chkInspired.Checked = false;
            chkTired.Checked = false;
            chkExcited.Checked = false;

            cmbColor.SelectedIndex = -1;
            btnPreview.Items.Clear();
        }
    }
}


