using System;
using System.Windows.Forms;
using SmartAgriPest.Helpers;

namespace SmartAgriPest
{
    public partial class MainForm : Form
    {
        private string role;
        private MenuStrip menuMain;

        public MainForm(string role)
        {
            this.role = role;
            InitializeComponent();
            CreateMenu();
        }

        private void CreateMenu()
        {
            this.Text = "SmartAgriPest - Main";
            this.WindowState = FormWindowState.Maximized;

            menuMain = new MenuStrip();

          
            // ===== Admin Menu =====
            var menuAdmin = new ToolStripMenuItem("Admin");

            var mnuUserMgmt = new ToolStripMenuItem("User Management");
            mnuUserMgmt.Click += (s, e) =>
            {
                MessageBox.Show("User Management - coming soon");
                // new UserManagementForm().ShowDialog();
            };

            var mnuRoleMgmt = new ToolStripMenuItem("Role Management");
            mnuRoleMgmt.Click += (s, e) =>
            {
                MessageBox.Show("Role Management - coming soon");
            };

            var mnuSystem = new ToolStripMenuItem("System Settings");
            mnuSystem.Click += (s, e) =>
            {
                MessageBox.Show("System Settings - coming soon");
            };

            menuAdmin.DropDownItems.Add(mnuUserMgmt);
            menuAdmin.DropDownItems.Add(mnuRoleMgmt);
            menuAdmin.DropDownItems.Add(mnuSystem);

            // ================= MANAGER MENU =================
            var menuManager = new ToolStripMenuItem("Manager");

            var mnuDisease = new ToolStripMenuItem("Disease Management");
            mnuDisease.Click += (s, e) => new DiseaseForm().ShowDialog();

            var mnuMedicine = new ToolStripMenuItem("Medicine Management");
            mnuMedicine.Click += (s, e) => new MedicineForm().ShowDialog();

            var mnuTreatmentRule = new ToolStripMenuItem("Treatment Rule");
            mnuTreatmentRule.Click += (s, e) => new TreatmentRuleForm().ShowDialog();

            var mnuTreatmentHistory = new ToolStripMenuItem("Treatment History");
            mnuTreatmentHistory.Click += (s, e) => new TreatmentHistoryForm().ShowDialog();

            menuManager.DropDownItems.Add(mnuDisease);
            menuManager.DropDownItems.Add(mnuMedicine);
            menuManager.DropDownItems.Add(mnuTreatmentRule);
            menuManager.DropDownItems.Add(mnuTreatmentHistory);

            // ================= USER MENU =================
            var menuUser = new ToolStripMenuItem("User");

            // 🔹 Search Disease → dùng chung TreatmentRuleForm (chỉ xem + apply)
            var mnuSearchDisease = new ToolStripMenuItem("Search Disease");
            mnuSearchDisease.Click += (s, e) =>
            {
                new TreatmentRuleForm().ShowDialog();
            };

            // 🔹 My Treatment History (chỉ user)
            var mnuMyTreatmentHistory = new ToolStripMenuItem("My Treatment History");
            mnuMyTreatmentHistory.Click += (s, e) =>
            {
                new TreatmentHistoryForm().ShowDialog();
            };

            menuUser.DropDownItems.Add(mnuSearchDisease);
            menuUser.DropDownItems.Add(mnuMyTreatmentHistory);

            // ================= APPLY ROLE =================
            if (role == "Admin")
            {
                menuMain.Items.Add(menuAdmin);
            }
            else if (role == "Manager")
            {
                menuMain.Items.Add(menuManager);
            }
            else // User
            {
                menuMain.Items.Add(menuUser);
            }

            this.MainMenuStrip = menuMain;
            this.Controls.Add(menuMain);
        }
    }
}
