using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAgriPest.Models
{
    public class TreatmentHistoryView
    {
        public string Username { get; set; }
        public string DiseaseName { get; set; }
        public string MedicineName { get; set; }
        public string DosageUsed { get; set; }
        public string Note { get; set; }
        public DateTime TreatmentDate { get; set; }
    }
}
