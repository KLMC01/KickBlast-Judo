CREATE TABLE Admins (
	NIC NVARCHAR(50) PRIMARY KEY,
    AdminName NVARCHAR(50)  NULL,
	Password NVARCHAR(50) NULL,
	ContactNo NVARCHAR(50)  NULL,
	Email NVARCHAR(50) NOT NULL,
	Gender NVARCHAR(50) NOT NULL,
);
INSERT INTO Admins(NIC, AdminNAme, Password, ContactNo, Email,Gender) 
VALUES ('@NIC','@AdminName', '@Password', '@ContactNo','@Email', '@Gender');
