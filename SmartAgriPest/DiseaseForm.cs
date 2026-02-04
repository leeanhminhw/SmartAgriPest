using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SmartAgriPest.DAL;




namespace SmartAgriPest
{
    public partial class DiseaseForm : Form
    {
        DataGridView dgv;
        TextBox txtName, txtSymptoms;
        ComboBox cboCrop;
        Button btnAdd, btnUpdate, btnDelete;

        int selectedId = -1;

        public DiseaseForm()
        {
            InitializeComponent();
            InitUI();
            LoadCrops();
            LoadDiseases();
        }

        private void InitUI()
        {
            this.Text = "Disease Management";
            this.Width = 900;
            this.Height = 600;

            dgv = new DataGridView
            {
                Left = 10,
                Top = 10,
                Width = 850,
                Height = 300,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgv.CellClick += Dgv_CellClick;

            Label lblName = new Label { Text = "Disease Name", Left = 10, Top = 330 };
            txtName = new TextBox { Left = 120, Top = 325, Width = 250 };

            Label lblCrop = new Label { Text = "Crop", Left = 10, Top = 370 };
            cboCrop = new ComboBox { Left = 120, Top = 365, Width = 250 };

            Label lblSym = new Label { Text = "Symptoms", Left = 10, Top = 410 };
            txtSymptoms = new TextBox
            {
                Left = 120,
                Top = 405,
                Width = 250,
                Height = 80,
                Multiline = true
            };

            btnAdd = new Button { Text = "Add", Left = 420, Top = 325 };
            btnUpdate = new Button { Text = "Update", Left = 420, Top = 365 };
            btnDelete = new Button { Text = "Delete", Left = 420, Top = 405 };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;

            Controls.AddRange(new Control[]
            {
                dgv, lblName, txtName, lblCrop, cboCrop,
                lblSym, txtSymptoms, btnAdd, btnUpdate, btnDelete
            });
        }

        private void LoadCrops()
        {
            cboCrop.DataSource = null;
            cboCrop.DataSource = CropDAL.GetAll();
            cboCrop.DisplayMember = "CropName";
            cboCrop.ValueMember = "CropID";
        }

        private void LoadDiseases()
        {
            dgv.DataSource = null;
            dgv.DataSource = DiseaseDAL.GetAll();
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedId = (int)dgv.Rows[e.RowIndex].Cells["DiseaseID"].Value;
            txtName.Text = dgv.Rows[e.RowIndex].Cells["DiseaseName"].Value.ToString();
            txtSymptoms.Text = dgv.Rows[e.RowIndex].Cells["Symptoms"].Value.ToString();
            cboCrop.Text = dgv.Rows[e.RowIndex].Cells["CropName"].Value.ToString();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            DiseaseDAL.Insert(
                txtName.Text,
                (int)cboCrop.SelectedValue,
                txtSymptoms.Text
            );
            LoadDiseases();
            Clear();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == -1) return;

            DiseaseDAL.Update(
                selectedId,
                txtName.Text,
                (int)cboCrop.SelectedValue,
                txtSymptoms.Text
            );
            LoadDiseases();
            Clear();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1) return;

            DiseaseDAL.Delete(selectedId);
            LoadDiseases();
            Clear();
        }

        private void Clear()
        {
            txtName.Clear();
            txtSymptoms.Clear();
            selectedId = -1;
        }
    }
}
