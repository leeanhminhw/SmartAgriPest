using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


using SmartAgriPest.DAL;
using SmartAgriPest.Helpers;

namespace SmartAgriPest
{
    public partial class TreatmentHistoryForm : Form
    {
        private DataGridView dgvHistory;

        public TreatmentHistoryForm()
        {
            InitializeComponent();
            InitGrid();
            LoadData();
        }

        private void InitGrid()
        {
            dgvHistory = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            this.Controls.Add(dgvHistory);
        }

        private void LoadData()
        {
            if (UserSession.Role == "Admin" || UserSession.Role == "Manager")
                dgvHistory.DataSource = TreatmentHistoryDAL.GetHistory();
            else
                dgvHistory.DataSource = TreatmentHistoryDAL.GetHistory(UserSession.UserID);
        }
    }
}
