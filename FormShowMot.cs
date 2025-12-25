using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MotorbikeDB
{
    public partial class FormShowMot : Form
    {
        private ModelEF.MotorbikeDBEntities db = new ModelEF.MotorbikeDBEntities();

        public FormShowMot()
        {
            InitializeComponent();
        }

        private void FormShowMot_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            db.Table_Motorbike.Load();
            table_MotorbikeBindingSource.DataSource = db.Table_Motorbike.Local.ToBindingList();
            dgvMotorbikes.Columns["Picture"].Visible = false;
        }

        private void dgvMotorbikes_Click(object sender, EventArgs e)
        {
            if (dgvMotorbikes.SelectedRows.Count > 0)
            {
                string fileName = dgvMotorbikes.SelectedRows[0].Cells["Picture"].Value?.ToString();
                if (!string.IsNullOrEmpty(fileName))
                {
                    string path = Path.Combine(Application.StartupPath, "Pictures", fileName);
                    pbImage.Image = File.Exists(path) ? System.Drawing.Image.FromFile(path) : null;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormAddMot formAdd = new FormAddMot();
            formAdd.ShowDialog();
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMotorbikes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для удаления.");
                return;
            }

            int id = (int)dgvMotorbikes.SelectedRows[0].Cells["ID"].Value;
            var motorbike = db.Table_Motorbike.Find(id);

            if (motorbike != null)
            {
                DialogResult result = MessageBox.Show("Удалить выбранный мотоцикл?", "Подтверждение", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(motorbike.Picture))
                        {
                            string filePath = Path.Combine(Application.StartupPath, "Pictures", motorbike.Picture);
                            if (File.Exists(filePath))
                                File.Delete(filePath);
                        }

                        db.Table_Motorbike.Remove(motorbike);
                        db.SaveChanges();
                        LoadData();
                        pbImage.Image = null;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message);
                    }
                }
            }
        }
    }
}