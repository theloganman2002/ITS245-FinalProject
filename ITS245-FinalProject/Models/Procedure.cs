using System;
using System.Collections.Generic;
using System.Text;

namespace ITS245_FinalProject.Models
{
    internal class Procedure
    {
        public int PatientProcedureId { get; set; }

        public int? EncounterId { get; set; }

        public int PatientID { get; set; }

        public string DoctorId { get; set; } = "";

        public string ProcedureId { get; set; } = "";

        public string ProcedureName { get; set; } = "";

        public string ProcedureDescription { get; set; } = "";

        public DateTime PerformedDate { get; set; }

        public string Notes { get; set; } = "";

        public string Status { get; set; } = "Completed";
    }
}

