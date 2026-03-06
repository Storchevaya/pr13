using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr13_2_Storchevaya
{
    public partial class Form1 : Form
    {
        private DataGridViewColumn dataGridViewColumn1 = null;
        private DataGridViewColumn dataGridViewColumn2 = null;
        private DataGridViewColumn dataGridViewColumn3 = null;
        private DataGridViewColumn dataGridViewColumn4 = null;
        private DataGridViewColumn dataGridViewColumn5 = null;
        private IList<Student> listSt = new List<Student>();
        public Form1()
        {
            InitializeComponent();
            initDataGridView();
            DisplayStudent();
        }
        private void initDataGridView()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Add(getDataGridViewColumn1());
            dataGridView1.Columns.Add(getDataGridViewColumn2());
            dataGridView1.Columns.Add(getDataGridViewColumn3());
            dataGridView1.Columns.Add(getDataGridViewColumn4());
            dataGridView1.Columns.Add(getDataGridViewColumn5());
            dataGridView1.AutoResizeColumns();
        }
        private DataGridViewColumn getDataGridViewColumn1()
        {
            if (dataGridViewColumn1 == null)
            {
                dataGridViewColumn1 = new DataGridViewTextBoxColumn();
                dataGridViewColumn1.Name = "";
                dataGridViewColumn1.HeaderText = "Имя";
                dataGridViewColumn1.ValueType = typeof(string);
                dataGridViewColumn1.Width = dataGridView1.Width / 4;
            }
            return dataGridViewColumn1;
        }
        private DataGridViewColumn getDataGridViewColumn2()
        {
            if (dataGridViewColumn2 == null)
            {
                dataGridViewColumn2 = new DataGridViewTextBoxColumn();
                dataGridViewColumn2.Name = "";
                dataGridViewColumn2.HeaderText = "Фамилия";
                dataGridViewColumn2.ValueType = typeof(string);
                dataGridViewColumn2.Width = dataGridView1.Width / 4;
            }
            return dataGridViewColumn2;
        }
        private DataGridViewColumn getDataGridViewColumn3()
        {
            if (dataGridViewColumn3 == null)
            {
                dataGridViewColumn3 = new DataGridViewTextBoxColumn();
                dataGridViewColumn3.Name = "";
                dataGridViewColumn3.HeaderText = "Зачетка";
                dataGridViewColumn3.ValueType = typeof(string);
                dataGridViewColumn3.Width = dataGridView1.Width / 4;
            }
            return dataGridViewColumn3;
        }
        private DataGridViewColumn getDataGridViewColumn4()
        {
            if (dataGridViewColumn4 == null)
            {
                dataGridViewColumn4 = new DataGridViewTextBoxColumn();
                dataGridViewColumn4.Name = "";
                dataGridViewColumn4.HeaderText = "Возраст";
                dataGridViewColumn4.ValueType = typeof(int);
                dataGridViewColumn4.Width = dataGridView1.Width / 8;
            }
            return dataGridViewColumn4;
        }
        private DataGridViewColumn getDataGridViewColumn5()
        {
            if (dataGridViewColumn5 == null)
            {
                dataGridViewColumn5 = new DataGridViewTextBoxColumn();
                dataGridViewColumn5.Name = "";
                dataGridViewColumn5.HeaderText = "Номер группы";
                dataGridViewColumn5.ValueType = typeof(string);
                dataGridViewColumn5.Width = dataGridView1.Width / 4;
            }
            return dataGridViewColumn5;
        }
        private void AddStudent(Student student)
        {
            listSt.Add(student);
            DisplayStudent();
        }
        public void DeleteStudent(int index) //по индексу
        {
            if (index >= 0 && index <= listSt.Count)
            {
                listSt.RemoveAt(index);
                DisplayStudent();
            }
        }
        public void DisplayStudent()
        {
            dataGridView1.Rows.Clear();
            foreach (Student s in listSt)
            {
                DataGridViewRow row = new DataGridViewRow();
                DataGridViewTextBoxCell cell1 = new
                DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell2 = new
                DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell3 = new
                DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell4 = new
                DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell5 = new
                DataGridViewTextBoxCell();
                cell1.ValueType = typeof(string);
                cell1.Value = s.getName();
                cell2.ValueType = typeof(string);
                cell2.Value = s.getSurname();
                cell3.ValueType = typeof(string);
                cell3.Value = s.getRecordBookNumber();
                cell4.ValueType = typeof(int);
                cell4.Value = s.getAge();
                cell5.ValueType = typeof(string);
                cell5.Value = s.getGroup();
                row.Cells.Add(cell1);
                row.Cells.Add(cell2);
                row.Cells.Add(cell3);
                row.Cells.Add(cell4);
                row.Cells.Add(cell5);
                dataGridView1.Rows.Add(row);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите имя студента!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введите фамилию студента!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int recordBookNumber = (int)numericUpDown1.Value;
            string recordBookStr = recordBookNumber.ToString();
            if (recordBookNumber <=0)
            {
                MessageBox.Show("Номер зачетки не может быть меньше нуля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Введите группу студента!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int age = (int)numericUpDown2.Value;
            if (age < 16 || age > 100)
            {
                MessageBox.Show("Возраст должен быть 16-100", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string name = textBox1.Text.Trim();
            string surname = textBox2.Text.Trim();
            string group = textBox5.Text.Trim();
            foreach (Student s in listSt)
            {
                bool pers = s.getName() == name && s.getSurname() == surname;
                if (pers)
                {
                    if (s.getGroup() != group && !string.IsNullOrEmpty(group)) ;
                    {
                        MessageBox.Show($"Студент {name} {surname} уже учится в группе {s.getGroup()}!" + "Один студент не может учиться в двух группах одновременно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            foreach (Student s in listSt)
            {
                if(s.getRecordBookNumber() == recordBookStr)
                {
                    MessageBox.Show("Такой номер зачетки уже есть!");
                    return;
                }
            }
            try
            {
                Student newSt = new Student(name, surname, recordBookStr, age, group);
                AddStudent(newSt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении студента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите студента для удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int selectedIndex = dataGridView1.SelectedRows[0].Index;
            DialogResult dr = MessageBox.Show("Удалить студента?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    DeleteStudent(selectedIndex);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении студента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        /*private void EditSt(int index, Student upSt)
        {
            for(int i = 0; i < listSt.Count; i++)
            {
                if (i == index) continue;
                Student s = listSt[i];
                bool sameper = s.getName() == upSt.getName() && s.getSurname() == upSt.getSurname();
                if (sameper)
                {
                    MessageBox.Show($"Студент {s.getName()} {s.getSurname()} уже учится в группе {s.getGroup()}!" + "Один студент не может учиться в двух группах одновременно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            if (upSt.getAge() < 16 || upSt.getAge() > 100)
            {
                MessageBox.Show("Возраст должен быть 16-100", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Student old = listSt[index];
            string oldInfo = $"{old.getName()} {old.getSurname()}, группа {old.getGroup()}";
            listSt[index] = upSt;
            DisplayStudent();
        }*/

        private void button2_Click(object sender, EventArgs e)
        {
            int index = 0;
            Student upSt;
            for (int i = 0; i < listSt.Count; i++)
            {
                if (i == index) continue;
                Student s = listSt[i];
                bool sameper = s.getName() == upSt.getName() && s.getSurname() == upSt.getSurname();
                if (sameper)
                {
                    MessageBox.Show($"Студент {s.getName()} {s.getSurname()} уже учится в группе {s.getGroup()}!" + "Один студент не может учиться в двух группах одновременно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            if (upSt.getAge() < 16 || upSt.getAge() > 100)
            {
                MessageBox.Show("Возраст должен быть 16-100", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Student old = listSt[index];
            string oldInfo = $"{old.getName()} {old.getSurname()}, группа {old.getGroup()}";
            listSt[index] = upSt;
            DisplayStudent();
        }
    }
}