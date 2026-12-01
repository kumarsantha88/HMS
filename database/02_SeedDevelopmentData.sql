USE HospitalManagementSystem;
IF NOT EXISTS(SELECT 1 FROM dbo.Patients WHERE MedicalRecordNumber='MRN-DEMO-001')
INSERT dbo.Patients(MedicalRecordNumber,FirstName,LastName,DateOfBirth,Gender,Phone) VALUES('MRN-DEMO-001','Jane','Doe','1990-04-12','Female','9000000001');
GO