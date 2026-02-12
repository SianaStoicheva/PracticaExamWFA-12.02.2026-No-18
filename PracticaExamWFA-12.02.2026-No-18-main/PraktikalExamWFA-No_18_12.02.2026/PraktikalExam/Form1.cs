using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PraktikalExam
{
    public partial class Form1 : Form
    {
        List<Person> person = new List<Person>();
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void buttInsert_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string middleName = txtMiddleName.Text;
            string lastName = txtLastName.Text;
            string egn = txtEGN.Text;
            string gender = "";
            string position = "";
            string workStatus = "";

            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Въведи име!");
                return;
            }
            if (string.IsNullOrEmpty(txtMiddleName.Text))
            {
                MessageBox.Show("Въведи презиме!");
                return;
            }
            if (string.IsNullOrEmpty(txtLastName.Text))
            {
                MessageBox.Show("Въведи фамилия!");
                return;
            }
            else if (string.IsNullOrEmpty(txtEGN.Text))
            {
                MessageBox.Show("Въведи ЕГН!");
                return;
            }
            if (txtEGN.Text.Length != 10)
            {
                MessageBox.Show("ЕГН трябва да е 10 цифри!");
                return;
            }

            if (rbFemale.Checked == true)
            {
                gender = "Жена";
            }
            else if (rbMale.Checked == true)
            {
                gender = "Мъж";
            }
            if (string.IsNullOrEmpty(gender))
            {
                MessageBox.Show("Моля въведете пол!");
                return;
            }

            if (cmbPosition.SelectedIndex == 0)
            {
                position = "Учащ";
            }
            else if (cmbPosition.SelectedIndex == 1)
            {
                position = "Държавен служител";
            }
            else if (cmbPosition.SelectedIndex == 2)
            {
                position = "Частен служител";
            }
            else if (cmbPosition.SelectedIndex == 3)
            {
                position = "Безработен";
            }
            if (string.IsNullOrEmpty(position))
            {
                MessageBox.Show("Моля, въведи длъжност!");
                return;
            }

            if (rbTeacher.Checked)
            {
                workStatus = "Учител";
            }
            else if (rbStudent.Checked)
            {
                workStatus = "Студент";
            }
            else if (rbWorker.Checked)
            {
                workStatus = "Работник";
            }
            else if (rbUnemployed.Checked)
            {
                workStatus = "Безработен";
            }
            if (string.IsNullOrEmpty(workStatus))
            {
                MessageBox.Show("Моля, въведи работен статус!");
                return;
            }

            Person p = new Person(name, middleName, lastName, egn, position, workStatus);
            person.Clear();
            person.Add(p);

            DialogResult result = MessageBox.Show("Искате ли да запазите данните?",
                "Потвърждение",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button3);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Данните са запазени успешно!",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1);
            }
            else if(result == DialogResult.No)
            {
                MessageBox.Show("Данните не са запазени!",
                    "Грешка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1);
            }
            else
            {
                MessageBox.Show("Отказ",
                    "Стоп",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop,
                    MessageBoxDefaultButton.Button1);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (person.Count == 0)
            {
                MessageBox.Show("Няма данни за отпечатване!", 
                    "Отпечатване",
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning, 
                    MessageBoxDefaultButton.Button1);
                return;
            }

            string allData = "";
            foreach (var p in person)
            {
                lstPersons.Items.Add($"{p.Name} {p.MiddleName} {p.LastName} {p.EGN} - {p.Position} - {p.WorkStatus}");

                allData += $"Име: {p.Name}\n" +
                           $"Презиме: {p.MiddleName}\n" +
                           $"Фамилия: {p.LastName}\n" +
                           $"EGN: {p.EGN}\n" +
                           $"Длъжност: {p.Position}\n" +
                           $"Работен статус: {p.WorkStatus}\n\n";
            }

            MessageBox.Show(allData, "Отпечатване на данни",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1);
        }

        

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Сигурни ли сте ,че искате да излезнете?",
               "Online Register",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question,
               MessageBoxDefaultButton.Button1
               );

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}

