using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Добавляем операции в ListBox при загрузке формы
            listBox1.Items.Add("+");
            listBox1.Items.Add("-");
            listBox1.Items.Add("*");
            listBox1.Items.Add("/");

            // Устанавливаем начальные значения
            textBox1.Text = "0";
            textBox2.Text = "0";
            textBox3.Text = "0";

            // Выбираем первый элемент в списке
            listBox1.SelectedIndex = 0;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Проверяем, что есть выбранный элемент
            if (listBox1.SelectedItem == null)
                return;

            // Получаем выбранную операцию
            string operation = listBox1.SelectedItem.ToString();

            // Парсим числа из TextBox'ов
            if (double.TryParse(textBox1.Text, out double num1) &&
                double.TryParse(textBox2.Text, out double num2))
            {
                double result = 0;

                // Выполняем выбранную операцию
                switch (operation)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        // Проверка деления на ноль
                        if (num2 != 0)
                            result = num1 / num2;
                        else
                        {
                            textBox3.Text = "Ошибка: деление на ноль!";
                            return;
                        }
                        break;
                }

                // Выводим результат
                textBox3.Text = result.ToString();
            }
            else
            {
                textBox3.Text = "Ошибка: введите числа!";
            }
        }

        // Обработчики изменения текста в TextBox'ах для пересчета
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Пересчитываем результат при изменении первого числа
            if (listBox1.SelectedItem != null)
                listBox1_SelectedIndexChanged(sender, e);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // Пересчитываем результат при изменении второго числа
            if (listBox1.SelectedItem != null)
                listBox1_SelectedIndexChanged(sender, e);
        }
    }
}
