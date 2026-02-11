using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr_12_grachev
{
    public partial class Form1 : Form
    {
        private Sportsman[] sportsmen = new Sportsman[10];
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            sportsmen[0] = new Sportsman("Иван", "Иванович", "Иванов", "Мужской", new DateTime(1990, 5, 21), 180, 75.5, "Футбол");
            sportsmen[1] = new Sportsman("Петр", "Петрович", "Петров", "Мужской", new DateTime(1985, 3, 10), 175, 80.2, "Хоккей");
            sportsmen[2] = new Sportsman("Сидор", "Сидорович", "Сидоров", "Мужской", new DateTime(1975, 7, 15), 170, 85.0, "Бокс");
            sportsmen[3] = new Sportsman("Анна", "Алексеевна", "Антонова", "Женский", new DateTime(1995, 11, 2), 165, 55.5, "Теннис");
            sportsmen[4] = new Sportsman("Мария", "Ивановна", "Морозова", "Женский", new DateTime(2000, 1, 19), 160, 50.0, "Плавание");
            sportsmen[5] = new Sportsman("Алексей", "Сергеевич", "Смирнов", "Мужской", new DateTime(1982, 9, 9), 182, 88.3, "Баскетбол");
            sportsmen[6] = new Sportsman("Елена", "Владимировна", "Волкова", "Женский", new DateTime(1978, 4, 23), 168, 70.0, "Волейбол");
            sportsmen[7] = new Sportsman("Дмитрий", "Олегович", "Кузнецов", "Мужской", new DateTime(1992, 12, 1), 177, 72.4, "Бег");
            sportsmen[8] = new Sportsman("Ольга", "Павловна", "Павлова", "Женский", new DateTime(1988, 6, 17), 162, 58.9, "Гимнастика");
            sportsmen[9] = new Sportsman("Николай", "Федорович", "Федоров", "Мужской", new DateTime(1970, 8, 30), 169, 90.0, "Тяжелая атлетика");


            dataGridView1.Rows.Clear();
            foreach (var s in sportsmen)
            {
                dataGridView1.Rows.Add(s.LastName, s.FirstName, s.Gender, s.Age, s.Sport);
            }
        }

        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;
                if (index >= 0 && index < sportsmen.Length)
                {
                    listBoxInfo.Items.Clear();
                    listBoxInfo.Items.Add(sportsmen[index].GetInfo());
                }
            }
        }
        private void btnBroca_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;
                if (index >= 0 && index < sportsmen.Length)
                {
                    double ideal = sportsmen[index].IdealWeightBroca();
                    listBoxInfo.Items.Add($"Идеальный вес (Брока): {ideal:F1} кг");
                }
            }
        }
        private void btnCooper_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;
                if (index >= 0 && index < sportsmen.Length)
                {
                    double ideal = sportsmen[index].IdealWeightCooper();
                    listBoxInfo.Items.Add($"Идеальный вес (Купер): {ideal:F1} кг");
                }
            }
        }
        private void btnBMI_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;
                if (index >= 0 && index < sportsmen.Length)
                {
                    double bmi = sportsmen[index].BMI();
                    string category = sportsmen[index].BMICategory();
                    listBoxInfo.Items.Add($"ИМТ: {bmi:F2} — {category}");
                }
            }
        }
    }
}
