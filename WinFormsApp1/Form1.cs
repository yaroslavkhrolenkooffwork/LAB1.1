using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)

        {
            // створення об'єкту класу табулювання
            Tabul tabul = new Tabul(); //Оголошення зміних
            double xn, xk, h, a;
            //Зчитування даних з форми
            xn = Convert.ToDouble(this.textBox1.Text);
            xk = Convert.ToDouble(this.textBox2.Text);
            h = Convert.ToDouble(this.textBox3.Text);
            a = Convert.ToDouble(this.textBox4.Text); 
            // Очищуємо грід та графік
            dataGridView1.Rows.Clear();
            chart1.Series[0].Points.Clear(); 
            tabul.tab(xn, xk, h, a);
             //у циклі заносимо дані у грид та на графік
            for (int i = 0; i < tabul.n; i++)
            {//Округлюємо дані до 2-х знаків після коми
                dataGridView1.Rows.Add(Math.Round(tabul.xy[i, 0], 2).ToString(), Math.Round(tabul.xy[i, 1], 3).ToString());
                chart1.Series[0].Points.AddXY(tabul.xy[i, 0], tabul.xy[i, 1]);
            }
        }
    }
    internal class Tabul
    {
        //Поле з результуючим масивом
        public double[,] xy = new double[1000, 2];
        // Реальна кількість елементів в масиві 
        public int n = 0;
        // Метои для обраунку функцій
        private double f1(double x)
        {
            return x + x + Math.Sin(7 * x);
        }
        private double f2(double x)
        {
            return Math.Abs(Math.Pow(x, 3) + Math.Pow(10, x));
        }
        private double f3(double x)
        {
            return Math.Abs(Math.Pow(2 * Math.Pow(x, 4) + x * x + 1, 1.0 / 7.0));
        }


        //метод табулювання
        public void tab(double xn , double xk, double h , double a)
        {
            double x = xn, y;
            int i = 0;
            while (x < xk)
            {
                if (x < 0)
                {
                    y = f1(x);
                }
                else
                {
                    if ((x >= 0) && (x < a))
                    {
                        y = f2(x);
                    }
                    else { y = f3(x); }
                }
                xy[i, 0] = x;
                xy[i, 1] = y;
                x = x + h;
                i++;
            }
            n = i;
        }
    }
}
