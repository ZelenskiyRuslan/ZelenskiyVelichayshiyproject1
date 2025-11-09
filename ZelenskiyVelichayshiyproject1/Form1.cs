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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            allBikes = DB.tabbike.ToList(); //уга буга
            bike = new List<tabbike>(allBikes); 
        }

        public static ModelDB DB = new ModelDB();
        private List<tabbike> allBikes;
        private List<tabbike> bike;

        private int AccNumber = 0;
        private void loading()
        {
            userControl11.Visible = false;
            userControl12.Visible = false;
            button1.Enabled = false;
            button2.Enabled = false;

            if (bike.Count == 0)
                return;
            if (AccNumber >= bike.Count) AccNumber = bike.Count - 1;
            if (AccNumber < 0) AccNumber = 0;
            if (bike.Count > AccNumber)
            {
                userControl11.Fill(bike[AccNumber]);
                userControl11.Visible = true;
            }
            if (bike.Count > AccNumber + 1)
            {
                userControl12.Fill(bike[AccNumber + 1]);
                userControl12.Visible = true;
            }
            button1.Enabled = AccNumber > 0;
            button2.Enabled = bike.Count > AccNumber + 2;
        }
        private void loading(bool incr)
        {
            if (incr)
            {
                if (bike.Count <= AccNumber + 2) return;
                AccNumber++;
            }
            else
            {
                if (AccNumber <= 0) return;
                AccNumber--;
            }

            loading();
        }
        private void Filter()
        {
            AccNumber = 0;

            string selected = comboBox1.SelectedItem?.ToString();

            if (selected == "Все" || string.IsNullOrEmpty(selected))
            {
                bike = new List<tabbike>(allBikes); 
            }
            else
            {
                bike = allBikes.Where(b => b.Model == selected).ToList();
            }

            loading();
        }

        private void Form1_Load(object sender, EventArgs e) // за это можно 5 ставить без проверки
        {
            var Models = allBikes
                .Select(b => b.Model)
                .Where(b => !string.IsNullOrEmpty(b))
                .Distinct()
                .OrderBy(b => b)
                .ToList();

            comboBox1.Items.Clear();
            comboBox1.Items.Add("Все");
            foreach (var Model in Models)
                comboBox1.Items.Add(Model);

            comboBox1.SelectedIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            loading();
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Filter();
        }

        private void ButtonLeft_Click(object sender, EventArgs e)
        {
            loading(false);
        }

        private void ButtonR_Click(object sender, EventArgs e)
        {
            loading(true);
        }
    }
}