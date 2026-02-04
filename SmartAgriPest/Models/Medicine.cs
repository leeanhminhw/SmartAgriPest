using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAgriPest.Models
{
    public class Medicine
    {
        public int MedicineID { get; set; }
        public string MedicineName { get; set; }
        public string ActiveIngredient { get; set; }
        public string UsageInstruction { get; set; }
        public string SafetyPeriod { get; set; }
    }
}
