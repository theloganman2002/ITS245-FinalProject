using System;
using System.Collections.Generic;
using System.Text;

namespace ITS245_FinalProject.Models
{
    public class Patient
    {
        public int PatientID { get; set; }
        public string HospitalMR { get; set; }
        public string PtLastName { get; set; }
        public string PreviousLastName { get; set; }
        public string PtFirstName { get; set; }
        public string PtMiddleInitial { get; set; }
        public string Suffix { get; set; }
        public string HomeAddress { get; set; }
        public string HomeCity { get; set; }
        public string HomeState { get; set; }
        public string HomeZip { get; set; }
        public string Country { get; set; }
        public string Citizenship { get; set; }
        public string PtHomePhone { get; set; }
        public string EmergencyPhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public string SSN { get; set; }
        public DateTime DOB { get; set; }
        public string Gender { get; set; }
        public string EthnicAssociation { get; set; }
        public string Religion { get; set; }
        public string MaritalStatus { get; set; }
        public string EmploymentStatus { get; set; }
        public DateTime DateofExpire { get; set; }
        public string Referral { get; set; }
        public string CurrentPrimaryHCPId { get; set; }
        public string Comments { get; set; }
        public string DateEntered { get; set; }
        public string NextOfKinID { get; set; }
        public string NextOfKinRelationshipToPatient { get; set; }
        public int Age { get; set; }
        public bool deleted { get; set; }
    }
}
