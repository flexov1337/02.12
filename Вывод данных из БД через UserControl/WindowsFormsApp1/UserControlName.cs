using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.FolderforModel;

namespace WindowsFormsApp1.FolderforModel
{

    public partial class UserControlName : UserControl
    {
        public UserControlName()
        {
            InitializeComponent();
        }
        public void Fill(Table_Motorbike Motorbike)
        {
            labellDData.Text = Motorbike.ID.ToString();
            labelModelData.Text = Motorbike.Model;
            labelBrandData.Text = Motorbike.Brand;
            labelPriceData.Text = Motorbike.Price.ToString();
            labelHorsepowerData.Text = Motorbike.Horsepower.ToString();
            labelMileageData.Text = Motorbike.Mielage.ToString();
            pictureBox1.Image = Image.FromFile($@"Pictures\{Motorbike.PIcture}");
        }

        private void labelBrandData_Click(object sender, EventArgs e)
        {

        }

        private void labelModelData_Click(object sender, EventArgs e)
        {

        }

        private void UserControlName_Load(object sender, EventArgs e)
        {

        }

        private void labelPriceData_Click(object sender, EventArgs e)
        {

        }

        private void labelHorsepowerData_Click(object sender, EventArgs e)
        {

        }
    }
    }