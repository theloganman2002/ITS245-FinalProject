using System;
using System.Collections.Generic;
using System.Text;

namespace ITS245_FinalProject.Models
{
    internal class Problem
    {
        public int ProblemID { get; set; }
        public string ProblemDescription { get; set; }
        public string ProblemCode { get; set; }
        public string ProblemSeverity { get; set; }
        public string ClinicalStatus { get; set; }
        public string VerificationStatus { get; set; }
        public string OnsetNote { get; set; }
        public string OnsetDate { get; set; }
        public string ResolutionDate { get; set; }
        public int RecordedByProviderID { get; set; }
        public string RecordedDateTime { get; set; }
    }
}
