using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MotorbikeDB
{
    public partial class FormAddMot : Form
    {
        private ModelEF.MotorbikeDBEntities db = new ModelEF.MotorbikeDBEntities();
        private string selectedImagePath = "";

        public FormAddMot()
        {
            InitializeComponent();
        }

        private void FormAddMot_Load(object sender, EventArgs e)
        {
            var brands = db.Table_Motorbike.Select(m => m.Brand).Distinct().ToList();
            cbBrand.DataSource = brands;
        }

        private void pbImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;
                pbImage.Image = System.Drawing.Image.FromFile(selectedImagePath);
            }
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
                e.Handled = true;
        }

        private void txtHorsepower_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtMileage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
                e.Handled = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbBrand.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Заполните марку и модель.");
                return;
            }

            if (!float.TryParse(txtPrice.Text, out float price) ||
                !int.TryParse(txtHorsepower.Text, out int horsepower) ||
                !float.TryParse(txtMileage.Text, out float mileage))
            {
                MessageBox.Show("Некорректные числовые данные.");
                return;
            }

            if (string.IsNullOrEmpty(selectedImagePath))
            {
                MessageBox.Show("Выберите изображение.");
                return;
            }

            try
            {
                var newMotorbike = new ModelEF.Table_Motorbike
                {
                    Brand = cbBrand.Text,
                    Model = txtModel.Text,
                    Price = price,
                    Horsepower = horsepower,
                    Mileage = mileage,
                    Picture = ""
                };

                db.Table_Motorbike.Add(newMotorbike);
                db.SaveChanges();

                string ext = Path.GetExtension(selectedImagePath);
                string newFileName = newMotorbike.ID + ext;
                string destPath = Path.Combine(Application.StartupPath, "Pictures", newFileName);

                Directory.CreateDirectory(Path.Combine(Application.StartupPath, "Pictures"));
                File.Copy(selectedImagePath, destPath, true);
                newMotorbike.Picture = newFileName;
                db.SaveChanges();

                MessageBox.Show("Мотоцикл добавлен.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }
    }
}