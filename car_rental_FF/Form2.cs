using System;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace car_rental
{
    public partial class Form2 : Form
    {
        private Car selectedCar;

        public Form2(Car car, string text, string text1, string text2)
        {
            InitializeComponent();
            selectedCar = car;
            Text = text;
            LoadCarData();
        }

        private void LoadCarData()
        {
            textBox1.Text = selectedCar.Brand;
            textBox2.Text = selectedCar.Model;
            textBox5.Text = selectedCar.Year.ToString();
            textBox3.Text = selectedCar.DailyPrice.ToString();
        }
        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dateTimePicker2.Value < dateTimePicker1.Value)
            {
                MessageBox.Show("End date must be after start date.");
                return;
            }

            TimeSpan rentalDays = dateTimePicker2.Value.Date - dateTimePicker1.Value.Date;
            int days = rentalDays.Days + 1;

            decimal total = selectedCar.DailyPrice * days;
            textBox4.Text = total.ToString("0.00");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Please calculate the total price before completing the rental.",
                                "Incomplete Action",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Rental completed successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
