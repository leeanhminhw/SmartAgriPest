using System;
using System.Windows.Forms;
using SmartAgriPest.DAL;
using SmartAgriPest.Helpers;

namespace SmartAgriPest
{
    public partial class TreatmentRuleForm : Form
    {
        ComboBox cboDisease, cboMedicine;
        TextBox txtDosage, txtFrequency, txtNote;
        DataGridView dgv;
        Button btnAddRule, btnApply;

        int selectedDiseaseId = -1;

        public TreatmentRuleForm()
        {
            InitializeComponent();

            InitUI();      // 1️⃣ tạo control
            LoadData();    // 2️⃣ load dữ liệu
            ApplyRole();   // 3️⃣ phân quyền (SAU KHI CÓ CONTROL)
        }

        private void ApplyRole()
        {
            if (UserSession.Role == "User")
            {
                btnAddRule.Visible = false;   // User không thêm/sửa rule
            }

            if (UserSession.Role == "Manager")
            {
                btnApply.Enabled = false;     // Manager không apply
            }
        }

        private void InitUI()
        {
            this.Text = "Treatment Rules";
            this.Width = 900;
            this.Height = 600;

            cboDisease = new ComboBox { Left = 10, Top = 10, Width = 300 };
            cboDisease.SelectedIndexChanged += (s, e) =>
            {
                if (cboDisease.SelectedValue is int id)
                {
                    selectedDiseaseId = id;
                    LoadRules();
                }
            };

            dgv = new DataGridView
            {
                Left = 10,
                Top = 50,
                Width = 850,
                Height = 250,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            cboMedicine = new ComboBox { Left = 10, Top = 320, Width = 300 };
            txtDosage = new TextBox { Left = 10, Top = 360, Width = 300 };
            txtFrequency = new TextBox { Left = 10, Top = 400, Width = 300 };
            txtNote = new TextBox { Left = 10, Top = 440, Width = 300, Height = 60, Multiline = true };

            btnAddRule = new Button { Text = "Add Rule", Left = 350, Top = 320 };
            btnAddRule.Click += BtnAddRule_Click;

            btnApply = new Button { Text = "Apply Treatment", Left = 350, Top = 360 };
            btnApply.Click += BtnApply_Click;

            Controls.AddRange(new Control[]
            {
                cboDisease, dgv, cboMedicine,
                txtDosage, txtFrequency, txtNote,
                btnAddRule, btnApply
            });
        }

        private void LoadData()
        {
            cboDisease.DataSource = DiseaseDAL.GetAll();
            cboDisease.DisplayMember = "DiseaseName";
            cboDisease.ValueMember = "DiseaseID";

            cboMedicine.DataSource = MedicineDAL.GetAll();
            cboMedicine.DisplayMember = "MedicineName";
            cboMedicine.ValueMember = "MedicineID";
        }

        private void LoadRules()
        {
            if (selectedDiseaseId <= 0) return;
            dgv.DataSource = TreatmentRuleDAL.GetByDisease(selectedDiseaseId);
        }

        private void BtnAddRule_Click(object sender, EventArgs e)
        {
            TreatmentRuleDAL.Insert(
                selectedDiseaseId,
                (int)cboMedicine.SelectedValue,
                txtDosage.Text,
                txtFrequency.Text,
                txtNote.Text
            );
            LoadRules();
        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;

            int medicineId = (int)dgv.CurrentRow.Cells["MedicineID"].Value;
            string dosage = dgv.CurrentRow.Cells["Dosage"].Value.ToString();

            TreatmentHistoryDAL.Insert(
                UserSession.UserID,
                selectedDiseaseId,
                medicineId,
                dosage,
                "Applied by user"
            );

            MessageBox.Show("Treatment applied and saved!");
        }
    }
}
