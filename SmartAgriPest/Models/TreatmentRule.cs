using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAgriPest.Models
{
    public class TreatmentRule
    {
        public int RuleID { get; set; }
        public int DiseaseID { get; set; }
        public string DiseaseName { get; set; }
        public int MedicineID { get; set; }
        public string MedicineName { get; set; }
        public string Dosage { get; set; }
        public string Frequency { get; set; }
        public string Note { get; set; }
    }
}
