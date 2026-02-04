using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAgriPest.Models
{
    public class Disease
    {
        public int DiseaseID { get; set; }
        public string DiseaseName { get; set; }
        public int CropID { get; set; }
        public string CropName { get; set; }   // để hiển thị
        public string Symptoms { get; set; }
    }
}
