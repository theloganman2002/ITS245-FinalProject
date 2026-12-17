DROP DATABASE IF EXISTS medrecdb;
CREATE DATABASE medrecdb;
USE medrecdb;

-- ADMIN ACCOUNT
INSERT INTO login (UserName, Password, Active, Deleted)
VALUES ('admin', 'password', 1, 0);

-- PATIENT PROBLEMS TABLE PATCH
ALTER TABLE patientproblems
ADD COLUMN deleted TINYINT(1) DEFAULT 0;

-- Student 1 - PatientReport requirements:

USE medrecdb;

-- Create patientimmunizations table
CREATE TABLE patientimmunizations (
    ImmunizationID INT AUTO_INCREMENT PRIMARY KEY,
    PatientID INT NOT NULL,
    VaccineName VARCHAR(128) NOT NULL,
    DateAdministered DATE,
    Dose VARCHAR(50),
    Notes VARCHAR(500),
    Deleted TINYINT DEFAULT 0
);

-- Insert sample immunization records
INSERT INTO patientimmunizations (
    PatientID,
    VaccineName,
    DateAdministered,
    Dose,
    Notes
)
VALUES
    (1, 'Influenza (Flu)', '2026-10-15', 'Annual dose', 'Sample flu immunization record'),
    (1, 'Tdap', '2025-08-20', 'Booster', 'Sample Tdap immunization record'),
    (1, 'MMR', '2024-06-10', 'Dose 2', 'Sample MMR immunization record'),
    (1, 'COVID-19', '2025-11-05', 'Updated dose', 'Sample COVID-19 immunization record');

-- Required Stored Procedures:
USE medrecdb;

DELIMITER $$

-- Student 1 Procedures:

-- GetPatientsByID
CREATE PROCEDURE GetPatientsByID()
BEGIN
    SELECT PatientID, PtFirstName, PtLastName, Age
    FROM medrecdb.patientdemographics
    WHERE deleted = 0;
END $$

-- GetProblemsByIDSP
CREATE PROCEDURE GetProblemsByIDSP(
    IN pid INT
)
BEGIN
    SELECT *
    FROM medrecdb.patientproblems
    WHERE PatientID = pid AND deleted = 0;
END $$

-- GetProcedures
CREATE PROCEDURE GetProcedures(
    IN p_PatientID INT
)
BEGIN
    SELECT PatientProcedureId,
        EncounterId,
        PatientID,
        DoctorId,
        ProcedureId,
        ProcedureName,
        ProcedureDescription,
        PerformedDate,
        Notes,
        Status
    FROM medrecdb.patientprocedure
    WHERE PatientID = p_PatientID
      AND Status <> 'Deleted'
    ORDER BY PerformedDate DESC;
END $$

-- InsertProcedure
CREATE PROCEDURE InsertProcedure(
    IN p_EncounterId INT,
    IN p_PatientID INT,
    IN p_DoctorId VARCHAR(75),
    IN p_ProcedureId VARCHAR(10),
    IN p_ProcedureName VARCHAR(128),
    IN p_ProcedureDescription VARCHAR(256),
    IN p_PerformedDate DATETIME,
    IN p_Notes VARCHAR(1000),
    IN p_Status VARCHAR(50)
)
BEGIN
    INSERT INTO medrecdb.patientprocedure (
        EncounterId,
        PatientID,
        DoctorId,
        ProcedureId,
        ProcedureName,
        ProcedureDescription,
        PerformedDate,
        Notes,
        Status
    )
    VALUES (
        p_EncounterId,
        p_PatientID,
        p_DoctorId,
        p_ProcedureId,
        p_ProcedureName,
        p_ProcedureDescription,
        p_PerformedDate,
        p_Notes,
        p_Status
    );
END $$

-- UpdateProcedure
CREATE PROCEDURE UpdateProcedure(
    IN p_PatientProcedureId BIGINT,
    IN p_EncounterId INT,
    IN p_PatientID INT,
    IN p_DoctorId VARCHAR(75),
    IN p_ProcedureId VARCHAR(10),
    IN p_ProcedureName VARCHAR(128),
    IN p_ProcedureDescription VARCHAR(256),
    IN p_PerformedDate DATETIME,
    IN p_Notes VARCHAR(1000),
    IN p_Status VARCHAR(50)
)
BEGIN
    UPDATE medrecdb.patientprocedure
    SET EncounterId = p_EncounterId,
        DoctorId = p_DoctorId,
        ProcedureId = p_ProcedureId,
        ProcedureName = p_ProcedureName,
        ProcedureDescription = p_ProcedureDescription,
        PerformedDate = p_PerformedDate,
        Notes = p_Notes,
        Status = p_Status
    WHERE PatientProcedureId = p_PatientProcedureId
      AND PatientID = p_PatientID
      AND Status <> 'Deleted';
END $$

-- Student 2 Procedures:

-- AddAllergySP
CREATE PROCEDURE AddAllergySP(
    IN pid INT,
    IN ALLERGY_NAME VARCHAR(50),
    IN ALLERGY_SYMPTOMS VARCHAR(500)
)
BEGIN
    INSERT INTO medrecdb.allergies (
        PatientID,
        Allergy,
        Symptoms
    )
    VALUES (
        pid,
        ALLERGY_NAME,
        ALLERGY_SYMPTOMS
    );
END $$

-- AddHistorySP
CREATE PROCEDURE AddHistorySP(
    IN pid INT,
    IN MARITALSTATUS VARCHAR(50),
    IN EDUCATION VARCHAR(50),
    IN BEHAVIORALHISTORY VARCHAR(254),
    IN TOBACCO VARCHAR(50),
    IN TOBACCOQUANTITY VARCHAR(75),
    IN TOBACCODURATION VARCHAR(75),
    IN ALCOHOL VARCHAR(50),
    IN ALCOHOLQUANTITY VARCHAR(75),
    IN ALCOHOLDURATION VARCHAR(75),
    IN DRUG VARCHAR(25),
    IN DRUGTYPE VARCHAR(254),
    IN DRUGDURATION VARCHAR(75),
    IN DIETARY VARCHAR(254),
    IN BLOODTYPE VARCHAR(10),
    IN RH VARCHAR(10),
    IN NUMOFCHILD INT,
    IN LMPSTATUS VARCHAR(128),
    IN MENSESMONTHLYYES TINYINT,
    IN MENSESMONTHLYNO TINYINT,
    IN MENSESFREQ VARCHAR(50),
    IN MEDHISTORYNOTES VARCHAR(4000),
    IN OBTAINEDBY VARCHAR(50)
)
BEGIN
    INSERT INTO medrecdb.generalmedicalhistory (
        PatientID,
        MaritalStatus,
        Education,
        BehavioralHistory,
        Tobacco,
        TobaccoQuantity,
        TobaccoDuration,
        Alcohol,
        AlcoholQuantity,
        AlcoholDuration,
        Drug,
        DrugType,
        DrugDuration,
        Dietary,
        BloodType,
        Rh,
        NumberOfChildren,
        LMPStatus,
        MensesMonthlyYes,
        MensesMonthlyNo,
        MensesFreq,
        MedicalHistoryNotes,
        HxObtainedBy
    )
    VALUES (
        pid,
        MARITALSTATUS,
        EDUCATION,
        BEHAVIORALHISTORY,
        TOBACCO,
        TOBACCOQUANTITY,
        TOBACCODURATION,
        ALCOHOL,
        ALCOHOLQUANTITY,
        ALCOHOLDURATION,
        DRUG,
        DRUGTYPE,
        DRUGDURATION,
        DIETARY,
        BLOODTYPE,
        RH,
        NUMOFCHILD,
        LMPSTATUS,
        MENSESMONTHLYYES,
        MENSESMONTHLYNO,
        MENSESFREQ,
        MEDHISTORYNOTES,
        OBTAINEDBY
    );
END $$

-- AddPatientSP
CREATE PROCEDURE AddPatientSP(
    IN HOSPITAL_MR VARCHAR(50),
    IN LAST_NAME VARCHAR(128),
    IN FIRST_NAME VARCHAR(128),
    IN MI VARCHAR(4),
    IN ADDRESS VARCHAR(128),
    IN CITY VARCHAR(128),
    IN STATE VARCHAR(50),
    IN ZIP VARCHAR(15),
    IN COUNTRY_ VARCHAR(75),
    IN CITIZEN VARCHAR(75),
    IN HOMEPHONE VARCHAR(14),
    IN EMERGENPHONE VARCHAR(14),
    IN EMAIL VARCHAR(128),
    IN SSN_ VARCHAR(12),
    IN DOB_ DATETIME,
    IN GENDER_ VARCHAR(50),
    IN ETHNIC VARCHAR(75),
    IN RELIGION_ VARCHAR(75),
    IN MARITAL VARCHAR(25),
    IN EMPLOY VARCHAR(50),
    IN REFERRAL_ VARCHAR(128),
    IN PRIMARY_ VARCHAR(128)
)
BEGIN
    INSERT INTO medrecdb.patientdemographics (
        HospitalMR,
        PtLastName,
        PtFirstName,
        PtMiddleInitial,
        HomeAddress,
        HomeCity,
        HomeState,
        HomeZip,
        Country,
        Citizenship,
        PtHomePhone,
        EmergencyPhoneNumber,
        EmailAddress,
        SSN,
        DOB,
        Gender,
        EthnicAssociation,
        Religion,
        MaritalStatus,
        EmploymentStatus,
        Referral,
        CurrentPrimaryHCPId
    )
    VALUES (
        HOSPITAL_MR,
        LAST_NAME,
        FIRST_NAME,
        MI,
        ADDRESS,
        CITY,
        STATE,
        ZIP,
        COUNTRY_,
        CITIZEN,
        HOMEPHONE,
        EMERGENPHONE,
        EMAIL,
        SSN_,
        DOB_,
        GENDER_,
        ETHNIC,
        RELIGION_,
        MARITAL,
        EMPLOY,
        REFERRAL_,
        PRIMARY_
    );
END $$

-- AddProblemSP
CREATE PROCEDURE AddProblemSP(
    IN pid INT,
    IN PROBLEM_DESCRIPTION VARCHAR(128),
    IN PROBLEM_CODE VARCHAR(10),
    IN PROBLEM_SEVERITY VARCHAR(50),
    IN CLINICAL_STATUS VARCHAR(50),
    IN VERIFICATION_STATUS VARCHAR(50),
    IN ONSET_NOTE VARCHAR(500),
    IN ONSET_DATE DATE,
    IN RESOLUTION_DATE DATE,
    IN RECORDED_PROVIDER_ID VARCHAR(50),
    IN RECORDED_DATE_TIME DATETIME
)
BEGIN
    INSERT INTO medrecdb.patientproblems (
        PatientID,
        ProblemDescription,
        ProblemCode,
        ProblemSeverity,
        ClinicalStatus,
        VerificationStatus,
        OnsetNote,
        OnsetDate,
        ResolutionDate,
        RecordedByProviderID,
        RecordedDateTime
    )
    VALUES (
        pid,
        PROBLEM_DESCRIPTION,
        PROBLEM_CODE,
        PROBLEM_SEVERITY,
        CLINICAL_STATUS,
        VERIFICATION_STATUS,
        ONSET_NOTE,
        ONSET_DATE,
        RESOLUTION_DATE,
        RECORDED_PROVIDER_ID,
        RECORDED_DATE_TIME
    );
END $$

-- DeleteAllergySP
CREATE PROCEDURE DeleteAllergySP(
    IN pid INT,
    IN ALLERGY_ID INT
)
BEGIN
    UPDATE medrecdb.allergies
    SET Deleted = 1
    WHERE PatientID = pid
      AND AllergyID = ALLERGY_ID;
END $$

-- DeleteHistorySP
CREATE PROCEDURE DeleteHistorySP(
    IN PATIENTID INT
)
BEGIN
    UPDATE medrecdb.generalmedicalhistory
    SET Deleted = 1
    WHERE PatientID = pid;
END $$

-- DeletePatientSP
CREATE PROCEDURE DeletePatientSP(
    IN pid INT
)
BEGIN
    UPDATE medrecdb.patientdemographics
    SET Deleted = 1
    WHERE PatientID = pid;
END $$

-- DeleteProblemSP
CREATE PROCEDURE DeleteProblemSP(
    IN PROBLEM_ID INT
)
BEGIN
    UPDATE medrecdb.patientproblems
    SET deleted = 1
    WHERE ProblemID = PROBLEM_ID;
END $$

-- FetchCredentials
CREATE PROCEDURE FetchCredentials(
    IN USER_NAME VARCHAR(75),
    IN PASS_WORD VARCHAR(25)
)
BEGIN
    SELECT *
    FROM medrecdb.login
    WHERE UserName = USER_NAME
      AND Password = PASS_WORD
      AND Active = 1
      AND Deleted = 0;
END $$

-- GetAllergies
CREATE PROCEDURE GetAllergies(
    IN pid INT
)
BEGIN
    SELECT *
    FROM medrecdb.allergies
    WHERE PatientID = pid AND Deleted = 0;
END $$

-- GetAllergiesSP
CREATE PROCEDURE GetAllergiesSP(
    IN pid INT
)
BEGIN
    SELECT *
    FROM medrecdb.allergies
    WHERE PatientID = pid AND Deleted = 0;
END $$

-- GetAllHistorySP
CREATE PROCEDURE GetAllHistorySP(
    IN pid INT
)
BEGIN
    SELECT *
    FROM medrecdb.generalmedicalhistory
    WHERE PatientID = pid AND deleted = 0;
END $$

-- GetAllPatientsSP
CREATE PROCEDURE GetAllPatientsSP()
BEGIN
    SELECT PatientID, PtFirstName, PtLastName, PtHomePhone
    FROM medrecdb.patientdemographics
    WHERE Deleted = 0;
END $$

-- GetPatientDemographicsSP
CREATE PROCEDURE GetPatientDemographicsSP(
    IN pid INT
)
BEGIN
    SELECT *
    FROM medrecdb.patientdemographics
    WHERE PatientID = pid AND Deleted = 0;
END $$

-- ModifyAllergySP
CREATE PROCEDURE ModifyAllergySP(
    IN ALLERGY_ID INT,
    IN ALLERGY_NAME VARCHAR(50),
    IN ALLERGY_SYMPTOMS VARCHAR(500)
)
BEGIN
    UPDATE medrecdb.allergies
    SET Allergy = ALLERGY_NAME,
        Symptoms = ALLERGY_SYMPTOMS
    WHERE AllergyID = ALLERGY_ID AND Deleted = 0;
END $$

-- ModifyHistorySP
CREATE PROCEDURE ModifyHistorySP(
    IN PATIENTID INT,
    IN MARITALSTATUS VARCHAR(50),
    IN EDUCATION VARCHAR(50),
    IN BEHAVIORALHISTORY VARCHAR(254),
    IN TOBACCO VARCHAR(50),
    IN TOBACCOQUANTITY VARCHAR(75),
    IN TOBACCODURATION VARCHAR(75),
    IN ALCOHOL VARCHAR(50),
    IN ALCOHOLQUANTITY VARCHAR(75),
    IN ALCOHOLDURATION VARCHAR(75),
    IN DRUG VARCHAR(25),
    IN DRUGTYPE VARCHAR(254),
    IN DRUGDURATION VARCHAR(75),
    IN DIETARY VARCHAR(254),
    IN BLOODTYPE VARCHAR(10),
    IN RH VARCHAR(10),
    IN NUMOFCHILD INT,
    IN LMPSTATUS VARCHAR(128),
    IN MENSESMONTHLYYES TINYINT,
    IN MENSESMONTHLYNO TINYINT,
    IN MENSESFREQ VARCHAR(50),
    IN MEDHISTORYNOTES VARCHAR(4000),
    IN OBTAINEDBY VARCHAR(50)
)
BEGIN
    UPDATE medrecdb.generalmedicalhistory
    SET MaritalStatus = MARITALSTATUS,
        Education = EDUCATION,
        BehavioralHistory = BEHAVIORALHISTORY,
        Tobacco = TOBACCO,
        TobaccoQuantity = TOBACCOQUANTITY,
        TobaccoDuration = TOBACCODURATION,
        Alcohol = ALCOHOL,
        AlcoholQuantity = ALCOHOLQUANTITY,
        AlcoholDuration = ALCOHOLDURATION,
        Drug = DRUG,
        DrugType = DRUGTYPE,
        DrugDuration = DRUGDURATION,
        Dietary = DIETARY,
        BloodType = BLOODTYPE,
        Rh = RH,
        NumberOfChildren = NUMOFCHILD,
        LMPStatus = LMPSTATUS,
        MensesMonthlyYes = MENSESMONTHLYYES,
        MensesMonthlyNo = MENSESMONTHLYNO,
        MensesFreq = MENSESFREQ,
        MedicalHistoryNotes = MEDHISTORYNOTES,
        HxObtainedBy = OBTAINEDBY
    WHERE PatientID = pid;
END $$

-- ModifyPatientSP
CREATE PROCEDURE ModifyPatientSP(
    IN pid INT,
    IN HOSPITAL_MR VARCHAR(50),
    IN LAST_NAME VARCHAR(128),
    IN FIRST_NAME VARCHAR(128),
    IN MI VARCHAR(4),
    IN ADDRESS VARCHAR(128),
    IN CITY VARCHAR(128),
    IN STATE VARCHAR(50),
    IN ZIP VARCHAR(15),
    IN COUNTRY_ VARCHAR(75),
    IN CITIZEN VARCHAR(75),
    IN HOMEPHONE VARCHAR(14),
    IN EMERGENPHONE VARCHAR(14),
    IN EMAIL VARCHAR(128),
    IN SSN_ VARCHAR(12),
    IN DOB_ DATETIME,
    IN GENDER_ VARCHAR(50),
    IN ETHNIC VARCHAR(75),
    IN RELIGION_ VARCHAR(75),
    IN MARITAL VARCHAR(25),
    IN EMPLOY VARCHAR(50),
    IN REFERRAL_ VARCHAR(128),
    IN PRIMARY_ VARCHAR(128)
)
BEGIN
    UPDATE medrecdb.patientdemographics
    SET HospitalMR = HOSPITAL_MR,
        PtLastName = LAST_NAME,
        PtFirstName = FIRST_NAME,
        PtMiddleInitial = MI,
        HomeAddress = ADDRESS,
        HomeCity = CITY,
        HomeState = STATE,
        HomeZip = ZIP,
        Country = COUNTRY_,
        Citizenship = CITIZEN,
        PtHomePhone = HOMEPHONE,
        EmergencyPhoneNumber = EMERGENPHONE,
        EmailAddress = EMAIL,
        SSN = SSN_,
        DOB = DOB_,
        Gender = GENDER_,
        EthnicAssociation = ETHNIC,
        Religion = RELIGION_,
        MaritalStatus = MARITAL,
        EmploymentStatus = EMPLOY,
        Referral = REFERRAL_,
        CurrentPrimaryHCPId = PRIMARY_
    WHERE PatientID = pid;
END $$

-- ModifyProblemSP
CREATE PROCEDURE ModifyProblemSP(
    IN PROBLEM_ID INT,
    IN PROBLEM_DESCRIPTION VARCHAR(128),
    IN PROBLEM_CODE VARCHAR(10),
    IN PROBLEM_SEVERITY VARCHAR(50),
    IN CLINICAL_STATUS VARCHAR(50),
    IN VERIFICATION_STATUS VARCHAR(50),
    IN ONSET_NOTE VARCHAR(500),
    IN ONSET_DATE DATE,
    IN RESOLUTION_DATE DATE,
    IN RECORDED_PROVIDER_ID VARCHAR(50),
    IN RECORDED_DATE_TIME DATETIME
)
BEGIN
    UPDATE medrecdb.patientproblems
    SET ProblemDescription = PROBLEM_DESCRIPTION,
        ProblemCode = PROBLEM_CODE,
        ProblemSeverity = PROBLEM_SEVERITY,
        ClinicalStatus = CLINICAL_STATUS,
        VerificationStatus = VERIFICATION_STATUS,
        OnsetNote = ONSET_NOTE,
        OnsetDate = ONSET_DATE,
        ResolutionDate = RESOLUTION_DATE,
        RecordedByProviderID = RECORDED_PROVIDER_ID,
        RecordedDateTime = RECORDED_DATE_TIME
    WHERE ProblemID = PROBLEM_ID;
END $$

DELIMITER ;
-- ---

-- Patient Demographics Table 
CREATE TABLE patientdemographics ( 
PatientID INT NOT NULL AUTO_INCREMENT, 
HospitalMR VARCHAR(50) DEFAULT NULL, 
PtLastName VARCHAR(128) DEFAULT NULL, 
PtPreviousLastName VARCHAR(128) DEFAULT NULL, 
PtFirstName VARCHAR(128) DEFAULT NULL, 
PtMiddleInitial VARCHAR(4) DEFAULT NULL, 
Suffix VARCHAR(10) DEFAULT NULL, 
HomeAddress VARCHAR(128) DEFAULT NULL, 
HomeCity VARCHAR(128) DEFAULT NULL, 
HomeState VARCHAR(50) DEFAULT NULL, 
HomeZip VARCHAR(15) DEFAULT NULL, 
Country VARCHAR(75) DEFAULT NULL, 
Citizenship VARCHAR(75) DEFAULT NULL, 
PtHomePhone VARCHAR(14) DEFAULT NULL, 
EmergencyPhoneNumber VARCHAR(14) DEFAULT NULL, 
EmailAddress VARCHAR(128) DEFAULT NULL, 
SSN VARCHAR(12) DEFAULT NULL, 
DOB DATETIME DEFAULT NULL, 
Gender VARCHAR(50) DEFAULT NULL,
EthnicAssociation VARCHAR(75) DEFAULT NULL, 
Religion VARCHAR(75) DEFAULT NULL, 
MaritalStatus VARCHAR(25) DEFAULT NULL, 
EmploymentStatus VARCHAR(50) DEFAULT NULL, 
DateofExpire datetime DEFAULT NULL, 
Referral VARCHAR(128) DEFAULT NULL, 
CurrentPrimaryHCPId VARCHAR(128) DEFAULT NULL, 
Comments VARCHAR(254) DEFAULT NULL, 
DateEntered DATETIME DEFAULT NULL, 
NextOfKinID VARCHAR(128)  DEFAULT NULL, 
NextOfKinRelationshipToPatient VARCHAR(50) DEFAULT NULL, 
Deleted TINYINT DEFAULT 0, 
PRIMARY KEY (PatientID), 
KEY I_LastName (PtLastName), 
KEY I_HomePhone (PtHomePhone)
) ;

-- General Medical History 
CREATE TABLE generalmedicalhistory ( 
  GeneralMedicalHistoryID INT NOT NULL AUTO_INCREMENT, 
  PatientID INT DEFAULT NULL, 
  MaritalStatus VARCHAR(25) DEFAULT NULL, 
  Education VARCHAR(50) DEFAULT NULL, 
  BehavioralHistory VARCHAR(254) DEFAULT NULL, 
  Tobacco VARCHAR(50) DEFAULT NULL, 
  TobaccoQuantity VARCHAR(75) DEFAULT NULL, 
  TobaccoDuration VARCHAR(75) DEFAULT NULL, 
  Alcohol VARCHAR(50) DEFAULT NULL, 
  AlcoholQuantity VARCHAR(75) DEFAULT NULL, 
  AlcoholDuration VARCHAR(75) DEFAULT NULL, 
  Drug VARCHAR(25) DEFAULT NULL, 
  DrugType VARCHAR(254) DEFAULT NULL, 
  DrugDuration VARCHAR(75) DEFAULT NULL, 
  Dietary VARCHAR(254) DEFAULT NULL, 
  BloodType VARCHAR(10) DEFAULT NULL, 
  Rh VARCHAR(10) DEFAULT NULL, 
  NumberOfChildren INT DEFAULT NULL, 
  LMPStatus VARCHAR(128) DEFAULT NULL, 
  MensesMonthlyYes TINYINT DEFAULT 0, 
  MensesMonthlyNo TINYINT DEFAULT 0, 
  MensesFreq VARCHAR(50) DEFAULT NULL, 
  MedicalHistoryNotes VARCHAR(4000) DEFAULT NULL, 
  HxObtainedBy VARCHAR(50) DEFAULT NULL, 
  Deleted TINYINT DEFAULT 0, 
  PRIMARY KEY (GeneralMedicalHistoryID), 
  KEY GeneralMedHxPatientIDIndex (PatientID) 
) ; 
 
-- Patient Problems
CREATE TABLE patientproblems ( 
    ProblemID INT NOT NULL AUTO_INCREMENT, 
    PatientID INT NOT NULL,                  -- Foreign key that links record to patient 
    ProblemDescription VARCHAR(128) NOT NULL,              -- Links to the standard ICD code description 
    ProblemCode VARCHAR(10),  -- ICD Code 
    ProblemSeverity VARCHAR(50), -- Mild, Moderate, Severe 
    ClinicalStatus VARCHAR(50) NOT NULL,           -- Active, Resolved, etc. 
    VerificationStatus VARCHAR(50) NOT NULL,       -- Confirmed, Suspected, etc. 
     
    OnsetNote VARCHAR(500) NULL,            -- Contextual notes (e.g., "Diagnosed during pregnancy") 
    OnsetDate DATE NULL,                     -- Approximate or exact date the condition started 
    ResolutionDate DATE NULL,                -- Date the condition was resolved/remitted 
     
    RecordedByProviderID VARCHAR(50) NOT NULL,       -- Name of Provider/Doctor table 
    RecordedDateTime DATETIME, 
    PRIMARY KEY (ProblemID), 
    KEY PatientProblems (PatientID) 
); 

CREATE TABLE patientprocedure ( 
PatientProcedureId BIGINT PRIMARY KEY AUTO_INCREMENT, 
EncounterId INT NULL,                             -- Foreign key to your Appointments table 
PatientId INT NOT NULL,                             
DoctorId VARCHAR(75) NOT NULL,                       
ProcedureId VARCHAR(10) NOT NULL,                           
ProcedureName VARCHAR(128),   
ProcedureDescription VARCHAR(256), -- Foreign key to your Patients table -- Healthcare Provider name that did the procedure -- CPT Procedure Code --CPT Procedure Name -- CPT Procedure Description 
PerformedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP, 
Notes VARCHAR(1000) NULL,                           -- Specific notes or complications during the procedure 
Status VARCHAR(50) NOT NULL DEFAULT 'Completed'    -- e.g., 'Scheduled', 'Completed', 'Cancelled' 
) ;

-- Login Form 
CREATE TABLE login ( 
LoginID INT NOT NULL AUTO_INCREMENT, 
UserName VARCHAR(75) DEFAULT NULL, 
Password VARCHAR(25) DEFAULT NULL, 
Active TINYINT DEFAULT 0, 
Deleted TINYINT DEFAULT 0,
PRIMARY KEY (LoginID) 
) ;

-- Extra Credit Student 1:  Allergy History Form and Table (10 pts) 
-- The form must display a list of allergies (only the allergy name). Upon selection of a allergy record from 
-- the list, display and fill in entry boxes for all the associated table fields.  This form must comply with the 
-- general form requirements specified above.
CREATE TABLE allergies (
AllergyID INT NOT NULL AUTO_INCREMENT,
PatientID INT DEFAULT NULL,
Allergy VARCHAR(50),
Symptoms VARCHAR(500),
PRIMARY KEY (AllergyID),
KEY I_PatientID (PatientID)
);

-- Patient Medications 
CREATE TABLE patientmedications ( 
MedicationID INT NOT NULL AUTO_INCREMENT, 
PatientID INT DEFAULT NULL, 
Medication VARCHAR(254) DEFAULT NULL, 
MedicationAmt VARCHAR(25) DEFAULT NULL, 
MedicationUnit VARCHAR(25) DEFAULT NULL, 
Instructions VARCHAR(1024) DEFAULT NULL, 
MedicationStartDate VARCHAR(25) DEFAULT NULL, 
MedicationEndDate VARCHAR(25) DEFAULT NULL, 
PrescriptionHCP VARCHAR(75) DEFAULT NULL, 
Deleted TINYINT DEFAULT 0, 
PRIMARY KEY (MedicationID), 
KEY I_PatientID (PatientID) 
) ;

-- Extra Credit Student 2:  Encounters Table  (10 pts) 
-- The form must display a list of encounter records. Upon selection of an encounter record from the list, 
-- display and fill in entry boxes for all the associated table fields.   
-- Encounters Table 
CREATE TABLE encounters (
PublicEncounterId CHAR(36) NOT NULL DEFAULT (UUID()), 
PatientId INT NOT NULL,
ProviderId VARCHAR(50) NOT NULL,
DepartmentId VARCHAR(50) NULL,
EncounterTypeId INT NOT NULL, -- e.g., 1=Inpatient, 2=Outpatient, 3=Emergency, 4=Telehealth  
EncounterStatusId INT NOT NULL, -- e.g., 1=Scheduled, 2=In-Progress, 3=Completed, 4=Cancelled  
AdmissionDate DATETIME NOT NULL,
DischargeDate DATETIME NULL,
ChiefComplaint VARCHAR(500) NULL,
CreatedDate DATETIME,
PRIMARY KEY (PublicEncounterId)
) ;