using System;
using System.Collections.Generic;
using System.Text;

namespace ITS245_FinalProject.Models
{
    public class Allergy
    {
        public int AllergyID { get; set; }
        public int PatientID { get; set; }
        public string AllergyName { get; set; }
        public string Symptoms { get; set; }
    }
}
