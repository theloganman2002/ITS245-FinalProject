using System;
using System.Collections.Generic;
using System.Text;

namespace ITS245_FinalProject.Models
{
    public class Patient
    {
        public int PatientID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public bool deleted { get; set; }
    }
}
