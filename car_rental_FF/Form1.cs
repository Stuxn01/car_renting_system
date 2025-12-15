using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace car_rental
{
    public partial class Form1 : Form
    {

        private List<Car> cars = new List<Car>();
        private int selectedCarIndex = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {


        }

        private void button3_Click(object sender, EventArgs e)
        {
            string brand = Microsoft.VisualBasic.Interaction.InputBox("Enter Brand:");
            string model = Microsoft.VisualBasic.Interaction.InputBox("Enter Model:");
            string yearText = Microsoft.VisualBasic.Interaction.InputBox("Enter Year:");
            string priceText = Microsoft.VisualBasic.Interaction.InputBox("Enter Daily Price:");

            if (!int.TryParse(yearText, out int year))
            {
                MessageBox.Show("Invalid year.");
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price))
            {
                MessageBox.Show("Invalid price.");
                return;
            }

            Car car = new Car()
            {
                Brand = brand,
                Model = model,
                Year = year,
                DailyPrice = price
            };

            cars.Add(car);

            RefreshCarList();
        }

        private void RefreshCarList()
        {
            listView1.Items.Clear();

            foreach (Car car in cars)
            {
                ListViewItem item = new ListViewItem(car.Brand);
                item.SubItems.Add(car.Model);
                item.SubItems.Add(car.Year.ToString());
                item.SubItems.Add(car.DailyPrice.ToString());
                listView1.Items.Add(item);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
        string.IsNullOrWhiteSpace(maskedTextBox1.Text) ||
        string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Please fill in all customer information before renting.");
                return;
            }

            if (comboBox1.SelectedItem != null &&
        comboBox1.SelectedItem.ToString() == "Unavailable")
            {
                MessageBox.Show("You can't rent a car without a license.",
                                "License Required",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a car to rent.");
                return;
            }

            int index = listView1.SelectedItems[0].Index;
            Car selectedCar = cars[index];

            Form2 rentForm = new Form2(
                selectedCar,
                textBox1.Text,
                maskedTextBox1.Text,
                comboBox1.Text
            );

            rentForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a car to delete.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this car?",
                                                  "Confirm Delete",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);

            if (result == DialogResult.No)
                return;

            int index = listView1.SelectedItems[0].Index;

            cars.RemoveAt(index);

            RefreshCarList();

            MessageBox.Show("Car deleted successfully.");
        }
    }
}
