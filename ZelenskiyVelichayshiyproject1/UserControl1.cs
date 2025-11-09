using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZelenskiyVelichayshiyproject1.DBFol;

namespace ZelenskiyVelichayshiyproject1
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }
        public void Fill (tabbike bike)
        {
            lab1.Text = bike.ID.ToString();
            lab2.Text = bike.Model;
            lab3.Text = bike.Brand;
            lab4.Text = bike.Price.ToString();
            lab5.Text = bike.Horsepower.ToString(); // привет
            lab6.Text = bike.Mileage.ToString();
            pictureBox1.Image = Image.FromFile($@"Pictures\{bike.Picture}");
        }
    }
}
