CREATE TABLE Athletes_Details1 (
    KBJ_ID INTEGER IDENTITY(0,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    DoB dateTime NOT NULL,
	Gender NVARCHAR(50) NOT NULL,
	NIC NVARCHAR(50) NOT NULL,
	Address NVARCHAR(50) NOT NULL,
	ContactNo NVARCHAR(50) NOT NULL,
	Email NVARCHAR(50) NOT NULL,
	BodyWeight FLOAT NOT NULL,
	TrainingPlan NVARCHAR(50) NOT NULL,
	WeightCategory NVARCHAR(50) NOT NULL,
	Month NVARCHAR(20)  NULL,
    CoachingHours INT NOT NULL,
    AttendedCompetition NVARCHAR(10) NOT NULL,
    MonthlyTrainingFee DECIMAL(10,2)  NULL,
    PrivateCoachingFee DECIMAL(10,2)  NULL,
    CompetitionFee DECIMAL(10,2)  NULL,
    TotalMonthlyFee DECIMAL(10,2) NULL

);
INSERT INTO Athletes_Details( FirstName, LastName, DoB, Gender, NIC, Address, ContactNo, Email, BodyWeight, TrainingPlan, WeightCategory,
Month,CoachingHours,AttendedCompetition,MonthlyTrainingFee,PrivateCoachingFee,TotalMonthlyFee ) 
VALUES ('FirstName', 'SecondName', 'DoB','Gender', 'NIC', 'Address', 'ContactNo', 'Email', 'BodyWeight', 'TrainingPlan', 'WeightCategory',
'Month','CoachingHours','AttendedCompetition','MonthlyTrainingFee','PrivateCoachingFee','TotalMonthlyFee');
