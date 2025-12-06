using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MoodApp
{

    Form2 frm = new Form2(txtName.Text, mood, cmbColor.SelectedItem.ToString());
    frm.ShowDialog();

    public partial class Form2 : Form
    {
       
        public Form2(string name, string moodChoice, string favColor)
        {
            InitializeComponent();

            lblHello.Text = "Hello, " + name + "!";

            if (moodChoice == "Happy")
            lblAffirm.Text = "Keep shining! Your joy is contagious.";
            else if (moodChoice == "Stressed")
            lblAffirm.Text = "Take a deep breath. You are stronger than you think.";
            else if (moodChoice == "Sleepy")
            lblAffirm.Text = "Rest is productive too. Take it slow today.";

            lblColor.Text = "Your color today is " + favColor + "!";

            if (favColor == "Red") lblColor.ForeColor = Color.Red;
            if (favColor == "Blue") lblColor.ForeColor = Color.Blue;
            if (favColor == "Green") lblColor.ForeColor = Color.Green;
        }
    }
}