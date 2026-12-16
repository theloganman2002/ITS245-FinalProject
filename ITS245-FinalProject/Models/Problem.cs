using System;
using System.Collections.Generic;
using System.Text;

namespace ITS245_FinalProject.Models
{
    public class Problem
    {
        public int ProblemID { get; set; }
        public int PatientID { get; set; }
        public string ProblemDescription { get; set; }
        public string ProblemCode { get; set; }
        public string ProblemSeverity { get; set; }
        public string ClinicalStatus { get; set; }
        public string VerificationStatus { get; set; }
        public string OnsetNote { get; set; }
        public DateTime? OnsetDate { get; set; }
        public DateTime? ResolutionDate { get; set; }
        public int RecordedByProviderID { get; set; }
        public DateTime? RecordedDateTime { get; set; }
        public bool deleted { get; set; }
    }
}
