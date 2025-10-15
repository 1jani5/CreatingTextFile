using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CreatingTextFile
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();

            panel1.BackColor = Color.FromArgb(100, Color.WhiteSmoke);

            cbProgram.Items.AddRange(new string[]
{
    "BS Computer Science",
    "BS Information Technology",
    "BS Information Systems",
    "BS Software Engineering",
    "BS Data Science",
    "BS Civil Engineering",
    "BS Electrical Engineering",
    "BS Mechanical Engineering",
    "BS Architecture",
    "BS Accountancy",
    "BS Business Administration",
    "BS Marketing Management",
    "BS Psychology",
    "BS Nursing",
    "BS Medical Technology",
    "BS Pharmacy",
    "BS Biology",
    "BS Mathematics",
    "BA Communication",
    "BA Political Science",
    "BA Economics",
    "BA English Language Studies",
    "Bachelor of Elementary Education",
    "Bachelor of Secondary Education"
});

            if (cbProgram.Items.Count > 0)
                cbProgram.SelectedIndex = 0;

            cbGender.Items.AddRange(new string[]
             {
    "Male",
    "Famale"
             });

            if (cbGender.Items.Count > 0)
                cbGender.SelectedIndex = 0;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string studentNo = txtStudentNo.Text;
            string lastName = txtLastName.Text;
            string firstName = txtFirstName.Text;
            string middleInitial = txtMI.Text;
            string program = cbProgram.Text;
            string gender = cbGender.Text;
            string age = txtAge.Text;
            string birthday = dtpBirthday.Text;
            string contactNo = txtContactNo.Text;

            // Combine into a formatted string
            string registrationInfo =
                "STUDENT REGISTRATION DETAILS\n" +
                "-----------------------------\n" +
                $"Student No.: {studentNo}\n" +
                $"Name: {lastName}, {firstName} {middleInitial}\n" +
                $"Program: {program}\n" +
                $"Gender: {gender}\n" +
                $"Age: {age}\n" +
                $"Birthday: {birthday}\n" +
                $"Contact No.: {contactNo}\n" +
                "-----------------------------\n";

            try
            {
                // 🔹 Get path to My Documents and use the same filename from FrmFileName
                string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string filePath = Path.Combine(docPath, FrmFileName.SetFileName);

                // 🔹 Append data to file
                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    writer.WriteLine(registrationInfo);
                }

                MessageBox.Show("Registration saved successfully to:\n" + filePath,
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving registration: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            this.Close();
        }

    }

    }

