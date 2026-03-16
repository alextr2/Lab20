using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OOP_Lab20
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double SolveLinear(double a, double b) // функція 
        {
            if (a == 0) // Перевірка: якщо коефіцієнт a дорівнює 0
                throw new DivideByZeroException("Ділення на нуль: a не може дорівнювати 0");  // Кидає виняток з повідомленням
            return -b / a; // Формула x = -b/a: повертає корінь лінійного рівняння ax+b=0
        }

        private void Linear_button_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(a_TextBox.Text); // Парсинг тексту з TextBox a в double (викине FormatException при помилці)
                double b = double.Parse(b_TextBox.Text);// Парсинг тексту з TextBox b в double (викине FormatException при помилці)
                double x = SolveLinear(a, b); // Виклик функції — обчислює корінь (викине DivideByZeroException при a=0)
                Linear_label.Text = $"Корінь x = {x:F2}"; // Виведення результату в Label з 2 знаками після коми
            }
            catch (FormatException) // Ловить помилку парсингу 
            {
                Linear_label.Text = "Помилка: невалідний формат числа";
            }
            catch (DivideByZeroException ex) // Ловить виняток ділення на нуль з функції SolveLinear
            {
                Linear_label.Text = ex.Message;
            }
            catch (Exception ex) // Ловить будь-який інший виняток (загальний catch)
            {
                Linear_label.Text = "Невідома помилка: " + ex.Message; 
            }
        }
    }
}
