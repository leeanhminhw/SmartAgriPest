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
    public partial class MedicineForm : Form
    {
        DataGridView dgv;
        TextBox txtName, txtActive, txtUsage, txtSafety;
        Button btnAdd, btnUpdate, btnDelete;

        int selectedId = -1;

        public MedicineForm()
        {
            InitializeComponent();
            InitUI();
            LoadMedicines();
        }

        private void InitUI()
        {
            this.Text = "Medicine Management";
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

            Label lblName = new Label { Text = "Medicine Name", Left = 10, Top = 330 };
            txtName = new TextBox { Left = 150, Top = 325, Width = 250 };

            Label lblActive = new Label { Text = "Active Ingredient", Left = 10, Top = 370 };
            txtActive = new TextBox { Left = 150, Top = 365, Width = 250 };

            Label lblUsage = new Label { Text = "Usage Instruction", Left = 10, Top = 410 };
            txtUsage = new TextBox
            {
                Left = 150,
                Top = 405,
                Width = 250,
                Height = 60,
                Multiline = true
            };

            Label lblSafety = new Label { Text = "Safety Period", Left = 10, Top = 480 };
            txtSafety = new TextBox { Left = 150, Top = 475, Width = 250 };

            btnAdd = new Button { Text = "Add", Left = 450, Top = 325 };
            btnUpdate = new Button { Text = "Update", Left = 450, Top = 365 };
            btnDelete = new Button { Text = "Delete", Left = 450, Top = 405 };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;

            Controls.AddRange(new Control[]
            {
                dgv,
                lblName, txtName,
                lblActive, txtActive,
                lblUsage, txtUsage,
                lblSafety, txtSafety,
                btnAdd, btnUpdate, btnDelete
            });
        }

        private void LoadMedicines()
        {
            dgv.DataSource = null;
            dgv.DataSource = MedicineDAL.GetAll();
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedId = (int)dgv.Rows[e.RowIndex].Cells["MedicineID"].Value;
            txtName.Text = dgv.Rows[e.RowIndex].Cells["MedicineName"].Value.ToString();
            txtActive.Text = dgv.Rows[e.RowIndex].Cells["ActiveIngredient"].Value.ToString();
            txtUsage.Text = dgv.Rows[e.RowIndex].Cells["UsageInstruction"].Value.ToString();
            txtSafety.Text = dgv.Rows[e.RowIndex].Cells["SafetyPeriod"].Value.ToString();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            MedicineDAL.Insert(
                txtName.Text,
                txtActive.Text,
                txtUsage.Text,
                txtSafety.Text
            );
            LoadMedicines();
            Clear();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == -1) return;

            MedicineDAL.Update(
                selectedId,
                txtName.Text,
                txtActive.Text,
                txtUsage.Text,
                txtSafety.Text
            );
            LoadMedicines();
            Clear();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1) return;

            MedicineDAL.Delete(selectedId);
            LoadMedicines();
            Clear();
        }

        private void Clear()
        {
            txtName.Clear();
            txtActive.Clear();
            txtUsage.Clear();
            txtSafety.Clear();
            selectedId = -1;
        }
    }
}

