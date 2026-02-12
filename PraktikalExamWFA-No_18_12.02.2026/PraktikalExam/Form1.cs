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

namespace PraktikalExam
{
    public partial class Form1 : Form
    {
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

        private void buttInsert_Click(object sender, EventArgs e)
        {
            List<Person> person = new List<Person>();

            string name = lblName.Text;
            string middleName = lblSecoundName.Text;
            string lastName = lblThirdName.Text;
            string egn = lblEGN.Text;
            string gender = "";
            string position = "";
            string workStatus = "";

            if (lblName.Text == "")
            {
                MessageBox.Show("Име");
                return;
            }
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Въведи име!");
                return;
            }
            else if (lblSecoundName.Text == "")
            {
                MessageBox.Show("Презиме!");
                return;
            }
            if (string.IsNullOrEmpty(txtMiddleName.Text))
            {
                MessageBox.Show("Въведи презиме!");
                return;
            }
            else if (lblThirdName.Text == "")
            {
                MessageBox.Show("Фамилия");
                return;
            }
            if (string.IsNullOrEmpty(txtLastName.Text))
            {
                MessageBox.Show("Въведи фамилия!");
                return;
            }
            else if (txt1.Text == " ")
            {
                MessageBox.Show("ЕГН");
                return;
            }
            if (string.IsNullOrEmpty(lblEGN.Text))
            {
                MessageBox.Show("Въведи ЕГН!");
                return;
            }

            if (chFemale.Checked == true)
            {
                gender = "Жена";
            }
            else if (chMale.Checked == true)
            {
                gender = "Мъж";
            }
            if (string.IsNullOrEmpty(gender))
            {
                MessageBox.Show("Моля въведете пол!");
                return;
            }

            if (cmbChoice.SelectedIndex == 0)
            {
                position = "Учащ";
            }
            else if (cmbChoice.SelectedIndex == 1)
            {
                position = "Държавен служител";
            }
            else if (cmbChoice.SelectedIndex == 2)
            {
                position = "Частен служител";
            }
            else if (cmbChoice.SelectedIndex == 3)
            {
                position = "Безработен";
            }
            if (string.IsNullOrEmpty(position))
            {
                MessageBox.Show("Моля, въведи длъжност!");
                return;
            }

            if (rb1.Checked)
            {
                workStatus = "Учител";
            }
            else if (rbb2.Checked)
            {
                workStatus = "Студент";
            }
            else if (rbb3.Checked)
            {
                workStatus = "Работник";
            }
            else if (rbb4.Checked)
            {
                workStatus = "Безработен";
            }
            if (string.IsNullOrEmpty(workStatus))
            {
                MessageBox.Show("Моля, въведи работен статус!");
                return;
            }
             Person p = new Person(name, middleName, lastName, egn, position, workStatus);
            person.Add(p);
            list.Items.Add($"{name} {middleName} {lastName} - {position} - {workStatus} - {gender}");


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
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Данните не са запазени!",
                    "Грешка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<Person> person = new List<Person>();
            if (person.Count == 0)
            {
                MessageBox.Show("Няма данни за отпечатване!", "Отпечатване",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string allData = "";
            foreach (var p in person)
            {
                allData += $"Име: {p.Name}\n" +
                           $"Презиме: {p.MiddleName}\n" +
                           $"Фамилия: {p.LastName}\n" +
                           $"EGN: {p.EGN}\n" +
                           $"Длъжност: {p.Position}\n" +
                           $"Работен статус: {p.WorkStatus}\n\n";
            }

            MessageBox.Show(allData, "Отпечатване на данни", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }

}

