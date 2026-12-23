USE [master]
GO

IF DB_ID('DVLD') IS NULL
BEGIN
    CREATE DATABASE [DVLD]
END
GO

USE [DVLD]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[People](
    [PersonID] [int] IDENTITY(1,1) NOT NULL,
    [NationalNo] [nvarchar](20) NOT NULL,
    [FirstName] [nvarchar](20) NOT NULL,
    [SecondName] [nvarchar](20) NOT NULL,
    [ThirdName] [nvarchar](20) NULL,
    [LastName] [nvarchar](20) NOT NULL,
    [DateOfBirth] [datetime] NOT NULL,
    [Gendor] [tinyint] NOT NULL,
    [Address] [nvarchar](500) NOT NULL,
    [Phone] [nvarchar](20) NOT NULL,
    [Email] [nvarchar](50) NULL,
    [NationalityCountryID] [int] NOT NULL,
    [ImagePath] [nvarchar](250) NULL,
    CONSTRAINT [PK_People] PRIMARY KEY CLUSTERED ([PersonID] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[DetainedLicenses](
    [DetainID] [int] IDENTITY(1,1) NOT NULL,
    [LicenseID] [int] NOT NULL,
    [DetainDate] [smalldatetime] NOT NULL,
    [FineFees] [smallmoney] NOT NULL,
    [CreatedByUserID] [int] NOT NULL,
    [IsReleased] [bit] NOT NULL,
    [ReleaseDate] [smalldatetime] NULL,
    [ReleasedByUserID] [int] NULL,
    [ReleaseApplicationID] [int] NULL,
    CONSTRAINT [PK_DetainedLicenses] PRIMARY KEY CLUSTERED ([DetainID] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Licenses](
    [LicenseID] [int] IDENTITY(1,1) NOT NULL,
    [ApplicationID] [int] NOT NULL,
    [DriverID] [int] NOT NULL,
    [LicenseClass] [int] NOT NULL,
    [IssueDate] [datetime] NOT NULL,
    [ExpirationDate] [datetime] NOT NULL,
    [Notes] [nvarchar](500) NULL,
    [PaidFees] [smallmoney] NOT NULL,
    [IsActive] [bit] NOT NULL,
    [IssueReason] [tinyint] NOT NULL,
    [CreatedByUserID] [int] NOT NULL,
    CONSTRAINT [PK_Licenses] PRIMARY KEY CLUSTERED ([LicenseID] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Drivers](
    [DriverID] [int] IDENTITY(1,1) NOT NULL,
    [PersonID] [int] NOT NULL,
    [CreatedByUserID] [int] NOT NULL,
    [CreatedDate] [smalldatetime] NOT NULL,
    CONSTRAINT [PK_Drivers_1] PRIMARY KEY CLUSTERED ([DriverID] ASC)
) ON [PRIMARY]
GO

CREATE VIEW [dbo].[DetainedLicenses_View]
AS
SELECT dbo.DetainedLicenses.DetainID, dbo.DetainedLicenses.LicenseID, dbo.DetainedLicenses.DetainDate,
       dbo.DetainedLicenses.IsReleased, dbo.DetainedLicenses.FineFees, dbo.DetainedLicenses.ReleaseDate,
       dbo.People.NationalNo,
       dbo.People.FirstName + ' ' + dbo.People.SecondName + ' ' + ISNULL(dbo.People.ThirdName, ' ') + ' ' + dbo.People.LastName AS FullName,
       dbo.DetainedLicenses.ReleaseApplicationID
FROM dbo.People
INNER JOIN dbo.Drivers ON dbo.People.PersonID = dbo.Drivers.PersonID
INNER JOIN dbo.Licenses ON dbo.Drivers.DriverID = dbo.Licenses.DriverID
RIGHT OUTER JOIN dbo.DetainedLicenses ON dbo.Licenses.LicenseID = dbo.DetainedLicenses.LicenseID
GO

CREATE TABLE [dbo].[Applications](
    [ApplicationID] [int] IDENTITY(1,1) NOT NULL,
    [ApplicantPersonID] [int] NOT NULL,
    [ApplicationDate] [datetime] NOT NULL,
    [ApplicationTypeID] [int] NOT NULL,
    [ApplicationStatus] [tinyint] NOT NULL,
    [LastStatusDate] [datetime] NOT NULL,
    [PaidFees] [smallmoney] NOT NULL,
    [CreatedByUserID] [int] NOT NULL,
    CONSTRAINT [PK_Applications] PRIMARY KEY CLUSTERED ([ApplicationID] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[LocalDrivingLicenseApplications](
    [LocalDrivingLicenseApplicationID] [int] IDENTITY(1,1) NOT NULL,
    [ApplicationID] [int] NOT NULL,
    [LicenseClassID] [int] NOT NULL,
    CONSTRAINT [PK_DrivingLicsenseApplications] PRIMARY KEY CLUSTERED ([LocalDrivingLicenseApplicationID] ASC)
) ON [PRIMARY]
GO

CREATE VIEW [dbo].[LocalDrivingLicenseFullApplications_View]
AS
SELECT dbo.Applications.ApplicationID, dbo.Applications.ApplicantPersonID, dbo.Applications.ApplicationDate,
       dbo.Applications.ApplicationTypeID, dbo.Applications.ApplicationStatus, dbo.Applications.LastStatusDate,
       dbo.Applications.PaidFees, dbo.Applications.CreatedByUserID,
       dbo.LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,
       dbo.LocalDrivingLicenseApplications.LicenseClassID
FROM dbo.Applications
INNER JOIN dbo.LocalDrivingLicenseApplications ON dbo.Applications.ApplicationID = dbo.LocalDrivingLicenseApplications.ApplicationID
GO

CREATE TABLE [dbo].[TestAppointments](
    [TestAppointmentID] [int] IDENTITY(1,1) NOT NULL,
    [TestTypeID] [int] NOT NULL,
    [LocalDrivingLicenseApplicationID] [int] NOT NULL,
    [AppointmentDate] [smalldatetime] NOT NULL,
    [PaidFees] [smallmoney] NOT NULL,
    [CreatedByUserID] [int] NOT NULL,
    [IsLocked] [bit] NOT NULL,
    [RetakeTestApplicationID] [int] NULL,
    CONSTRAINT [PK_TestAppointments] PRIMARY KEY CLUSTERED ([TestAppointmentID] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Tests](
    [TestID] [int] IDENTITY(1,1) NOT NULL,
    [TestAppointmentID] [int] NOT NULL,
    [TestResult] [bit] NOT NULL,
    [Notes] [nvarchar](500) NULL,
    [CreatedByUserID] [int] NOT NULL,
    CONSTRAINT [PK_Tests] PRIMARY KEY CLUSTERED ([TestID] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[LicenseClasses](
    [LicenseClassID] [int] IDENTITY(1,1) NOT NULL,
    [ClassName] [nvarchar](50) NOT NULL,
    [ClassDescription] [nvarchar](500) NOT NULL,
    [MinimumAllowedAge] [tinyint] NOT NULL,
    [DefaultValidityLength] [tinyint] NOT NULL,
    [ClassFees] [smallmoney] NOT NULL,
    CONSTRAINT [PK_LicenseClasses] PRIMARY KEY CLUSTERED ([LicenseClassID] ASC)
) ON [PRIMARY]
GO

CREATE VIEW [dbo].[LocalDrivingLicenseApplications_View]
AS
SELECT dbo.LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,
       dbo.LicenseClasses.ClassName,
       dbo.People.NationalNo,
       dbo.People.FirstName + ' ' + dbo.People.SecondName + ' ' + ISNULL(dbo.People.ThirdName, '') + ' ' + dbo.People.LastName AS FullName,
       dbo.Applications.ApplicationDate,
       (
           SELECT COUNT(dbo.TestAppointments.TestTypeID) AS PassedTestCount
           FROM dbo.Tests
           INNER JOIN dbo.TestAppointments ON dbo.Tests.TestAppointmentID = dbo.TestAppointments.TestAppointmentID
           WHERE dbo.TestAppointments.LocalDrivingLicenseApplicationID = dbo.LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
             AND dbo.Tests.TestResult = 1
       ) AS PassedTestCount,
       CASE
           WHEN Applications.ApplicationStatus = 1 THEN 'New'
           WHEN Applications.ApplicationStatus = 2 THEN 'Cancelled'
           WHEN Applications.ApplicationStatus = 3 THEN 'Completed'
       END AS Status
FROM dbo.LocalDrivingLicenseApplications
INNER JOIN dbo.Applications ON dbo.LocalDrivingLicenseApplications.ApplicationID = dbo.Applications.ApplicationID
INNER JOIN dbo.LicenseClasses ON dbo.LocalDrivingLicenseApplications.LicenseClassID = dbo.LicenseClasses.LicenseClassID
INNER JOIN dbo.People ON dbo.Applications.ApplicantPersonID = dbo.People.PersonID
GO

CREATE TABLE [dbo].[TestTypes](
    [TestTypeID] [int] IDENTITY(1,1) NOT NULL,
    [TestTypeTitle] [nvarchar](100) NOT NULL,
    [TestTypeDescription] [nvarchar](500) NOT NULL,
    [TestTypeFees] [smallmoney] NOT NULL,
    CONSTRAINT [PK_TestTypes] PRIMARY KEY CLUSTERED ([TestTypeID] ASC)
) ON [PRIMARY]
GO

CREATE VIEW [dbo].[TestAppointments_View]
AS
SELECT dbo.TestAppointments.TestAppointmentID, dbo.TestAppointments.LocalDrivingLicenseApplicationID,
       dbo.TestTypes.TestTypeTitle, dbo.LicenseClasses.ClassName, dbo.TestAppointments.AppointmentDate,
       dbo.TestAppointments.PaidFees,
       dbo.People.FirstName + ' ' + dbo.People.SecondName + ' ' + ISNULL(dbo.People.ThirdName, '') + ' ' + dbo.People.LastName AS FullName,
       dbo.TestAppointments.IsLocked
FROM dbo.TestAppointments
INNER JOIN dbo.TestTypes ON dbo.TestAppointments.TestTypeID = dbo.TestTypes.TestTypeID
INNER JOIN dbo.LocalDrivingLicenseApplications ON dbo.TestAppointments.LocalDrivingLicenseApplicationID = dbo.LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
INNER JOIN dbo.Applications ON dbo.LocalDrivingLicenseApplications.ApplicationID = dbo.Applications.ApplicationID
INNER JOIN dbo.People ON dbo.Applications.ApplicantPersonID = dbo.People.PersonID
INNER JOIN dbo.LicenseClasses ON dbo.LocalDrivingLicenseApplications.LicenseClassID = dbo.LicenseClasses.LicenseClassID
GO

CREATE VIEW [dbo].[Drivers_View]
AS
SELECT dbo.Drivers.DriverID, dbo.Drivers.PersonID, dbo.People.NationalNo,
       dbo.People.FirstName + ' ' + dbo.People.SecondName + ' ' + ISNULL(dbo.People.ThirdName, '') + ' ' + dbo.People.LastName AS FullName,
       dbo.Drivers.CreatedDate,
       (
           SELECT COUNT(LicenseID) AS NumberOfActiveLicenses
           FROM dbo.Licenses
           WHERE IsActive = 1 AND DriverID = dbo.Drivers.DriverID
       ) AS NumberOfActiveLicenses
FROM dbo.Drivers
INNER JOIN dbo.People ON dbo.Drivers.PersonID = dbo.People.PersonID
GO

CREATE TABLE [dbo].[ApplicationTypes](
    [ApplicationTypeID] [int] IDENTITY(1,1) NOT NULL,
    [ApplicationTypeTitle] [nvarchar](150) NOT NULL,
    [ApplicationFees] [smallmoney] NOT NULL,
    CONSTRAINT [PK_ApplicationTypes] PRIMARY KEY CLUSTERED ([ApplicationTypeID] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Countries](
    [CountryID] [int] IDENTITY(1,1) NOT NULL,
    [CountryName] [nvarchar](50) NOT NULL,
    CONSTRAINT [PK__Countrie__10D160BFDBD6933F] PRIMARY KEY CLUSTERED ([CountryID] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[InternationalLicenses](
    [InternationalLicenseID] [int] IDENTITY(1,1) NOT NULL,
    [ApplicationID] [int] NOT NULL,
    [DriverID] [int] NOT NULL,
    [IssuedUsingLocalLicenseID] [int] NOT NULL,
    [IssueDate] [smalldatetime] NOT NULL,
    [ExpirationDate] [smalldatetime] NOT NULL,
    [IsActive] [bit] NOT NULL,
    [CreatedByUserID] [int] NOT NULL,
    CONSTRAINT [PK_InternationalLicenses] PRIMARY KEY CLUSTERED ([InternationalLicenseID] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Users](
    [UserID] [int] IDENTITY(1,1) NOT NULL,
    [PersonID] [int] NOT NULL,
    [UserName] [nvarchar](20) NOT NULL,
    [Password] [nvarchar](20) NOT NULL,
    [IsActive] [bit] NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserID] ASC)
) ON [PRIMARY]
GO

-- Constraints & Defaults
ALTER TABLE [dbo].[People] ADD CONSTRAINT [UQ_People_NationalNo] UNIQUE NONCLUSTERED ([NationalNo] ASC)
GO
ALTER TABLE [dbo].[Applications] ADD CONSTRAINT [DF_Applications_ApplicationStatus] DEFAULT ((1)) FOR [ApplicationStatus]
GO
ALTER TABLE [dbo].[ApplicationTypes] ADD CONSTRAINT [DF_ApplicationTypes_Fees] DEFAULT ((0)) FOR [ApplicationFees]
GO
ALTER TABLE [dbo].[DetainedLicenses] ADD CONSTRAINT [DF_DetainedLicenses_IsReleased] DEFAULT ((0)) FOR [IsReleased]
GO
ALTER TABLE [dbo].[LicenseClasses] ADD CONSTRAINT [DF_LicenseClasses_Age] DEFAULT ((18)) FOR [MinimumAllowedAge]
GO
ALTER TABLE [dbo].[LicenseClasses] ADD CONSTRAINT [DF_LicenseClasses_DefaultPeriodLength] DEFAULT ((1)) FOR [DefaultValidityLength]
GO
ALTER TABLE [dbo].[LicenseClasses] ADD CONSTRAINT [DF_LicenseClasses_ClassFees] DEFAULT ((0)) FOR [ClassFees]
GO
ALTER TABLE [dbo].[Licenses] ADD CONSTRAINT [DF_Licenses_IsActive] DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Licenses] ADD CONSTRAINT [DF_Licenses_IssueReason] DEFAULT ((1)) FOR [IssueReason]
GO
ALTER TABLE [dbo].[People] ADD CONSTRAINT [DF_People_Gendor] DEFAULT ((0)) FOR [Gendor]
GO
ALTER TABLE [dbo].[TestAppointments] ADD CONSTRAINT [DF_TestAppointments_AppointmentLocked] DEFAULT ((0)) FOR [IsLocked]
GO

-- Foreign Keys
ALTER TABLE [dbo].[People] WITH CHECK ADD CONSTRAINT [FK_People_Countries1] FOREIGN KEY([NationalityCountryID]) REFERENCES [dbo].[Countries] ([CountryID])
GO
ALTER TABLE [dbo].[Users] WITH CHECK ADD CONSTRAINT [FK_Users_People] FOREIGN KEY([PersonID]) REFERENCES [dbo].[People] ([PersonID])
GO
ALTER TABLE [dbo].[Applications] WITH CHECK ADD CONSTRAINT [FK_Applications_ApplicationTypes] FOREIGN KEY([ApplicationTypeID]) REFERENCES [dbo].[ApplicationTypes] ([ApplicationTypeID])
GO
ALTER TABLE [dbo].[Applications] WITH CHECK ADD CONSTRAINT [FK_Applications_People] FOREIGN KEY([ApplicantPersonID]) REFERENCES [dbo].[People] ([PersonID])
GO
ALTER TABLE [dbo].[Applications] WITH CHECK ADD CONSTRAINT [FK_Applications_Users] FOREIGN KEY([CreatedByUserID]) REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[LocalDrivingLicenseApplications] WITH CHECK ADD CONSTRAINT [FK_DrivingLicsenseApplications_Applications] FOREIGN KEY([ApplicationID]) REFERENCES [dbo].[Applications] ([ApplicationID])
GO
ALTER TABLE [dbo].[LocalDrivingLicenseApplications] WITH CHECK ADD CONSTRAINT [FK_DrivingLicsenseApplications_LicenseClasses] FOREIGN KEY([LicenseClassID]) REFERENCES [dbo].[LicenseClasses] ([LicenseClassID])
GO
ALTER TABLE [dbo].[TestAppointments] WITH CHECK ADD CONSTRAINT [FK_TestAppointments_Applications] FOREIGN KEY([RetakeTestApplicationID]) REFERENCES [dbo].[Applications] ([ApplicationID])
GO
ALTER TABLE [dbo].[TestAppointments] WITH CHECK ADD CONSTRAINT [FK_TestAppointments_LocalDrivingLicenseApplications] FOREIGN KEY([LocalDrivingLicenseApplicationID]) REFERENCES [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID])
GO
ALTER TABLE [dbo].[TestAppointments] WITH CHECK ADD CONSTRAINT [FK_TestAppointments_TestTypes] FOREIGN KEY([TestTypeID]) REFERENCES [dbo].[TestTypes] ([TestTypeID])
GO
ALTER TABLE [dbo].[TestAppointments] WITH CHECK ADD CONSTRAINT [FK_TestAppointments_Users] FOREIGN KEY([CreatedByUserID]) REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Tests] WITH CHECK ADD CONSTRAINT [FK_Tests_TestAppointments] FOREIGN KEY([TestAppointmentID]) REFERENCES [dbo].[TestAppointments] ([TestAppointmentID])
GO
ALTER TABLE [dbo].[Tests] WITH CHECK ADD CONSTRAINT [FK_Tests_Users] FOREIGN KEY([CreatedByUserID]) REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Drivers] WITH CHECK ADD CONSTRAINT [FK_Drivers_People] FOREIGN KEY([PersonID]) REFERENCES [dbo].[People] ([PersonID])
GO
ALTER TABLE [dbo].[Drivers] WITH CHECK ADD CONSTRAINT [FK_Drivers_Users] FOREIGN KEY([CreatedByUserID]) REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Licenses] WITH CHECK ADD CONSTRAINT [FK_Licenses_Applications] FOREIGN KEY([ApplicationID]) REFERENCES [dbo].[Applications] ([ApplicationID])
GO
ALTER TABLE [dbo].[Licenses] WITH CHECK ADD CONSTRAINT [FK_Licenses_Drivers] FOREIGN KEY([DriverID]) REFERENCES [dbo].[Drivers] ([DriverID])
GO
ALTER TABLE [dbo].[Licenses] WITH CHECK ADD CONSTRAINT [FK_Licenses_LicenseClasses] FOREIGN KEY([LicenseClass]) REFERENCES [dbo].[LicenseClasses] ([LicenseClassID])
GO
ALTER TABLE [dbo].[Licenses] WITH CHECK ADD CONSTRAINT [FK_Licenses_Users] FOREIGN KEY([CreatedByUserID]) REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[InternationalLicenses] WITH CHECK ADD CONSTRAINT [FK_InternationalLicenses_Applications] FOREIGN KEY([ApplicationID]) REFERENCES [dbo].[Applications] ([ApplicationID])
GO
ALTER TABLE [dbo].[InternationalLicenses] WITH CHECK ADD CONSTRAINT [FK_InternationalLicenses_Drivers] FOREIGN KEY([DriverID]) REFERENCES [dbo].[Drivers] ([DriverID])
GO
ALTER TABLE [dbo].[InternationalLicenses] WITH CHECK ADD CONSTRAINT [FK_InternationalLicenses_Licenses] FOREIGN KEY([IssuedUsingLocalLicenseID]) REFERENCES [dbo].[Licenses] ([LicenseID])
GO
ALTER TABLE [dbo].[InternationalLicenses] WITH CHECK ADD CONSTRAINT [FK_InternationalLicenses_Users] FOREIGN KEY([CreatedByUserID]) REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[DetainedLicenses] WITH CHECK ADD CONSTRAINT [FK_DetainedLicenses_Applications] FOREIGN KEY([ReleaseApplicationID]) REFERENCES [dbo].[Applications] ([ApplicationID])
GO
ALTER TABLE [dbo].[DetainedLicenses] WITH CHECK ADD CONSTRAINT [FK_DetainedLicenses_Licenses] FOREIGN KEY([LicenseID]) REFERENCES [dbo].[Licenses] ([LicenseID])
GO
ALTER TABLE [dbo].[DetainedLicenses] WITH CHECK ADD CONSTRAINT [FK_DetainedLicenses_Users] FOREIGN KEY([CreatedByUserID]) REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[DetainedLicenses] WITH CHECK ADD CONSTRAINT [FK_DetainedLicenses_Users1] FOREIGN KEY([ReleasedByUserID]) REFERENCES [dbo].[Users] ([UserID])
GO

-- Seed Countries (1..193)
SET IDENTITY_INSERT [dbo].[Countries] ON
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (1, N'Afghanistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (2, N'Albania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (3, N'Algeria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (4, N'Andorra')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (5, N'Angola')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (6, N'Antigua and Barbuda')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (7, N'Argentina')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (8, N'Armenia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (9, N'Austria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (10, N'Azerbaijan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (11, N'Bahrain')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (12, N'Bangladesh')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (13, N'Barbados')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (14, N'Belarus')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (15, N'Belgium')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (16, N'Belize')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (17, N'Benin')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (18, N'Bhutan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (19, N'Bolivia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (20, N'Bosnia and Herzegovina')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (21, N'Botswana')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (22, N'Brazil')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (23, N'Brunei')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (24, N'Bulgaria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (25, N'Burkina Faso')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (26, N'Burundi')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (27, N'Cabo Verde')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (28, N'Cambodia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (29, N'Cameroon')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (30, N'Canada')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (31, N'Central African Republic')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (32, N'Chad')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (33, N'Channel Islands')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (34, N'Chile')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (35, N'China')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (36, N'Colombia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (37, N'Comoros')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (38, N'Congo')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (39, N'Costa Rica')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (40, N'Côte d''Ivoire')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (41, N'Croatia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (42, N'Cuba')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (43, N'Cyprus')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (44, N'Czech Republic')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (45, N'Denmark')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (46, N'Djibouti')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (47, N'Dominica')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (48, N'Dominican Republic')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (49, N'DR Congo')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (50, N'Ecuador')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (51, N'Egypt')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (52, N'El Salvador')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (53, N'Equatorial Guinea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (54, N'Eritrea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (55, N'Estonia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (56, N'Eswatini')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (57, N'Ethiopia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (58, N'Faeroe Islands')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (59, N'Finland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (60, N'France')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (61, N'French Guiana')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (62, N'Gabon')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (63, N'Gambia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (64, N'Georgia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (65, N'Germany')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (66, N'Ghana')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (67, N'Gibraltar')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (68, N'Greece')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (69, N'Grenada')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (70, N'Guatemala')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (71, N'Guinea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (72, N'Guinea-Bissau')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (73, N'Guyana')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (74, N'Haiti')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (75, N'Holy See')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (76, N'Honduras')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (77, N'Hong Kong')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (78, N'Hungary')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (79, N'Iceland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (80, N'India')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (81, N'Indonesia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (82, N'Iran')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (83, N'Iraq')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (84, N'Ireland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (85, N'Isle of Man')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (86, N'Israel')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (87, N'Italy')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (88, N'Jamaica')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (89, N'Japan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (90, N'Jordan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (91, N'Kazakhstan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (92, N'Kenya')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (93, N'Kuwait')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (94, N'Kyrgyzstan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (95, N'Laos')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (96, N'Latvia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (97, N'Lebanon')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (98, N'Lesotho')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (99, N'Liberia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (100, N'Libya')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (101, N'Liechtenstein')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (102, N'Lithuania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (103, N'Luxembourg')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (104, N'Macao')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (105, N'Madagascar')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (106, N'Malawi')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (107, N'Malaysia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (108, N'Maldives')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (109, N'Mali')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (110, N'Malta')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (111, N'Mauritania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (112, N'Mauritius')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (113, N'Mayotte')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (114, N'Mexico')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (115, N'Moldova')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (116, N'Monaco')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (117, N'Mongolia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (118, N'Montenegro')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (119, N'Morocco')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (120, N'Mozambique')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (121, N'Myanmar')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (122, N'Namibia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (123, N'Nepal')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (124, N'Netherlands')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (125, N'Nicaragua')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (126, N'Niger')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (127, N'Nigeria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (128, N'North Korea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (129, N'North Macedonia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (130, N'Norway')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (131, N'Oman')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (132, N'Pakistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (133, N'Panama')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (134, N'Paraguay')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (135, N'Peru')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (136, N'Philippines')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (137, N'Poland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (138, N'Portugal')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (139, N'Qatar')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (140, N'Réunion')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (141, N'Romania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (142, N'Russia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (143, N'Rwanda')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (144, N'Saint Helena')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (145, N'Saint Kitts and Nevis')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (146, N'Saint Lucia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (147, N'Saint Vincent and the Grenadines')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (148, N'San Marino')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (149, N'Sao Tome & Principe')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (150, N'Saudi Arabia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (151, N'Senegal')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (152, N'Serbia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (153, N'Seychelles')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (154, N'Sierra Leone')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (155, N'Singapore')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (156, N'Slovakia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (157, N'Slovenia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (158, N'Somalia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (159, N'South Africa')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (160, N'South Korea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (161, N'South Sudan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (162, N'Spain')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (163, N'Sri Lanka')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (164, N'State of Palestine')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (165, N'Sudan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (166, N'Suriname')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (167, N'Sweden')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (168, N'Switzerland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (169, N'Syria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (170, N'Taiwan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (171, N'Tajikistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (172, N'Tanzania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (173, N'Thailand')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (174, N'The Bahamas')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (175, N'Timor-Leste')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (176, N'Togo')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (177, N'Trinidad and Tobago')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (178, N'Tunisia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (179, N'Turkey')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (180, N'Turkmenistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (181, N'Uganda')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (182, N'Ukraine')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (183, N'United Arab Emirates')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (184, N'United Kingdom')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (185, N'United States')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (186, N'Uruguay')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (187, N'Uzbekistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (188, N'Venezuela')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (189, N'Vietnam')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (190, N'Western Sahara')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (191, N'Yemen')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (192, N'Zambia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (193, N'Zimbabwe')
SET IDENTITY_INSERT [dbo].[Countries] OFF
GO

-- Seed ApplicationTypes (Fees matching DVLD production database)
SET IDENTITY_INSERT [dbo].[ApplicationTypes] ON
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (1, N'New Local Driving License Service', 20.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (2, N'Renew Driving License Service', 15.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (3, N'Replacement for a Lost Driving License', 25.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (4, N'Replacement for a Damaged Driving License', 20.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (5, N'Release Detained Driving Licsense', 15.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (6, N'New International License', 50.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (7, N'Retake Test', 5.0000)
SET IDENTITY_INSERT [dbo].[ApplicationTypes] OFF
GO

-- Seed TestTypes
SET IDENTITY_INSERT [dbo].[TestTypes] ON
INSERT [dbo].[TestTypes] ([TestTypeID], [TestTypeTitle], [TestTypeDescription], [TestTypeFees]) VALUES (1, N'Vision Test', N'This assesses the applicant''s visual acuity to ensure they have sufficient vision to drive safely.', 20.0000)
INSERT [dbo].[TestTypes] ([TestTypeID], [TestTypeTitle], [TestTypeDescription], [TestTypeFees]) VALUES (2, N'Written (Theory) Test', N'This test assesses the applicant''s knowledge of traffic rules, road signs, and driving regulations. It typically consists of multiple-choice questions, and the applicant must select the correct answer(s). The written test aims to ensure that the applicant understands the rules of the road and can apply them in various driving scenarios.', 25.0000)
INSERT [dbo].[TestTypes] ([TestTypeID], [TestTypeTitle], [TestTypeDescription], [TestTypeFees]) VALUES (3, N'Practical (Street) Test', N'This test evaluates the applicant''s driving skills and ability to operate a motor vehicle safely on public roads. A licensed examiner accompanies the applicant in the vehicle and observes their driving performance.', 40.0000)
SET IDENTITY_INSERT [dbo].[TestTypes] OFF
GO

-- Seed LicenseClasses
SET IDENTITY_INSERT [dbo].[LicenseClasses] ON
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (1, N'Class 1 - Small Motorcycle', N'It allows the driver to drive small motorcycles, It is suitable for motorcycles with small capacity and limited power.', 18, 5, 15.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (2, N'Class 2 - Heavy Motorcycle License', N'Heavy Motorcycle License (Large Motorcycle License)', 21, 5, 30.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (3, N'Class 3 - Ordinary driving license', N'Ordinary driving license (car licence)', 18, 10, 20.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (4, N'Class 4 - Commercial', N'Commercial driving license (taxi/limousine)', 21, 10, 200.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (5, N'Class 5 - Agricultural', N'Agricultural and work vehicles used in farming or construction, (tractors / tillage machinery)', 21, 10, 50.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (6, N'Class 6 - Small and medium bus', N'Small and medium bus license', 21, 10, 250.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (7, N'Class 7 - Truck and heavy vehicle', N'Truck and heavy vehicle license', 21, 10, 300.0000)
SET IDENTITY_INSERT [dbo].[LicenseClasses] OFF
GO

-- Seed People
SET IDENTITY_INSERT [dbo].[People] ON
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gendor], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (1, N'N1', N'Mohammed1', N'Saqer', N'Mussa', N'Abu-Hadhoud', CAST(N'1977-11-06T00:00:00.000' AS DateTime), 0, N'Amman Jubaiha1', N'999876', N'Msaqer@gmail.com', 90, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gendor], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (1023, N'N2', N'Omar', N'Mohammed', N'Saqer', N'Abu-Hadhoud', CAST(N'2005-06-01T20:13:44.000' AS DateTime), 0, N'Amman 20091-Street', N'07992992', N'Omar@g.com', 90, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gendor], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (1025, N'n4', N'Khalid', N'ALi', N'Maher', N'hamed', CAST(N'2005-09-24T13:32:14.183' AS DateTime), 0, N'Amman - Uni street 8938', N'566543', N'Kh@k.com', 90, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gendor], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (1027, N'uu', N'u', N'uu2', N'uu', N'uu', CAST(N'2005-10-09T14:14:07.923' AS DateTime), 0, N'ggg', N'dfgdfg', NULL, 90, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gendor], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (1029, N'N10', N'Mahmoud', N'Omar', N'Ali', N'Almajed', CAST(N'2005-10-09T21:07:38.747' AS DateTime), 0, N'Amman - 209928 -1', N'0729928822', N'M@Gmail.com', 90, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gendor], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (1030, N'n312', N'Yassin', N'Walid', N'khalaf', N'Konafa', CAST(N'2007-06-01T00:00:00.000' AS DateTime), 0, N'Sonaagd3nas', N'01150404503', N'konafayassin@Gmail.com', 51, N'H:\Sona\30706012600237 1x1.jpg')
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gendor], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (1036, N'Fa7l', N'Ziad', N'El-Sayed', N'Sediak', N'Abu-Saif', CAST(N'2007-06-08T16:16:00.000' AS DateTime), 0, N'Fi El-Tamlik', N'15648654', N'Ziizo2@gmail.com', 51, NULL)
SET IDENTITY_INSERT [dbo].[People] OFF
GO

-- Seed Users
SET IDENTITY_INSERT [dbo].[Users] ON
INSERT [dbo].[Users] ([UserID], [PersonID], [UserName], [Password], [IsActive]) VALUES (1, 1, N'Msaqer77', N'1234', 1)
INSERT [dbo].[Users] ([UserID], [PersonID], [UserName], [Password], [IsActive]) VALUES (15, 1025, N'user4', N'1234', 1)
INSERT [dbo].[Users] ([UserID], [PersonID], [UserName], [Password], [IsActive]) VALUES (17, 1023, N'Omar1', N'12', 0)
INSERT [dbo].[Users] ([UserID], [PersonID], [UserName], [Password], [IsActive]) VALUES (19, 1030, N'Sona', N'1234', 1)
SET IDENTITY_INSERT [dbo].[Users] OFF
GO

-- Seed Drivers
SET IDENTITY_INSERT [dbo].[Drivers] ON
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (8, 1, 1, CAST(N'2023-09-24T03:26:00' AS SmallDateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (9, 1025, 1, CAST(N'2023-09-24T13:53:00' AS SmallDateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (10, 1023, 1, CAST(N'2023-10-01T19:27:00' AS SmallDateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (11, 1029, 1, CAST(N'2023-10-09T21:54:00' AS SmallDateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (12, 1030, 19, CAST(N'2026-12-05T16:12:00' AS SmallDateTime))
SET IDENTITY_INSERT [dbo].[Drivers] OFF
GO

-- Seed Applications
SET IDENTITY_INSERT [dbo].[Applications] ON
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (110, 1, CAST(N'2023-10-07T10:46:17.370' AS DateTime), 1, 3, CAST(N'2023-10-07T11:05:08.973' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (111, 1, CAST(N'2023-10-07T10:59:57.793' AS DateTime), 7, 3, CAST(N'2023-10-07T10:59:57.793' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (112, 1, CAST(N'2023-10-07T11:03:54.203' AS DateTime), 7, 3, CAST(N'2023-10-07T11:03:54.203' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (113, 1025, CAST(N'2023-10-07T11:07:05.810' AS DateTime), 1, 3, CAST(N'2023-10-07T11:08:12.973' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (114, 1025, CAST(N'2023-10-07T11:08:39.550' AS DateTime), 6, 3, CAST(N'2023-10-07T11:08:39.550' AS DateTime), 50.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (115, 1025, CAST(N'2023-10-07T11:16:55.240' AS DateTime), 1, 1, CAST(N'2023-10-07T11:16:55.240' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (116, 1025, CAST(N'2023-10-07T11:17:19.480' AS DateTime), 7, 3, CAST(N'2023-10-07T11:17:19.480' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (117, 1025, CAST(N'2023-10-07T11:31:43.170' AS DateTime), 7, 3, CAST(N'2023-10-07T11:31:43.170' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (118, 1025, CAST(N'2023-10-07T11:39:05.807' AS DateTime), 7, 3, CAST(N'2023-10-07T11:39:05.807' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (119, 1029, CAST(N'2023-10-09T21:22:40.437' AS DateTime), 1, 2, CAST(N'2023-10-09T21:25:49.577' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (121, 1029, CAST(N'2023-10-09T21:26:21.627' AS DateTime), 1, 3, CAST(N'2023-10-09T21:54:15.067' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (123, 1029, CAST(N'2023-10-09T21:48:05.250' AS DateTime), 7, 3, CAST(N'2023-10-09T21:48:05.250' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (124, 1029, CAST(N'2023-10-09T21:52:45.667' AS DateTime), 7, 3, CAST(N'2023-10-09T21:52:45.667' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (125, 1029, CAST(N'2023-10-09T21:53:10.573' AS DateTime), 7, 3, CAST(N'2023-10-09T21:53:10.573' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (126, 1029, CAST(N'2023-10-09T22:26:05.903' AS DateTime), 6, 3, CAST(N'2023-10-09T22:26:05.903' AS DateTime), 51.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (127, 1029, CAST(N'2023-10-10T08:43:53.223' AS DateTime), 2, 3, CAST(N'2023-10-10T08:43:53.223' AS DateTime), 7.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (128, 1029, CAST(N'2023-10-10T09:02:34.023' AS DateTime), 4, 3, CAST(N'2023-10-10T09:02:34.023' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (129, 1029, CAST(N'2023-10-10T09:05:13.233' AS DateTime), 3, 3, CAST(N'2023-10-10T09:05:13.233' AS DateTime), 10.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (130, 1029, CAST(N'2023-10-10T09:19:58.013' AS DateTime), 5, 3, CAST(N'2023-10-10T09:19:58.013' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (131, 1029, CAST(N'2023-10-10T09:23:02.750' AS DateTime), 5, 3, CAST(N'2023-10-10T09:23:02.750' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (132, 1030, CAST(N'2026-12-05T07:24:45.540' AS DateTime), 1, 3, CAST(N'2026-12-05T16:11:52.570' AS DateTime), 15.0000, 19)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (133, 1030, CAST(N'2026-12-05T16:13:35.273' AS DateTime), 6, 3, CAST(N'2026-12-05T16:13:35.273' AS DateTime), 51.0000, 19)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (134, 1030, CAST(N'2026-12-06T14:04:38.517' AS DateTime), 1, 1, CAST(N'2026-12-06T14:04:38.517' AS DateTime), 15.0000, 19)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (135, 1030, CAST(N'2026-12-06T14:08:35.437' AS DateTime), 1, 1, CAST(N'2026-12-06T14:08:35.437' AS DateTime), 30.0000, 19)
SET IDENTITY_INSERT [dbo].[Applications] OFF
GO

-- Seed LocalDrivingLicenseApplications
SET IDENTITY_INSERT [dbo].[LocalDrivingLicenseApplications] ON
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (36, 110, 1)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (37, 113, 3)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (38, 115, 2)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (39, 119, 3)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (41, 121, 3)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (43, 132, 3)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (44, 134, 1)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (45, 135, 2)
SET IDENTITY_INSERT [dbo].[LocalDrivingLicenseApplications] OFF
GO

-- Seed TestAppointments
SET IDENTITY_INSERT [dbo].[TestAppointments] ON
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (108, 1, 36, CAST(N'2023-10-07T10:46:00' AS SmallDateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (109, 1, 36, CAST(N'2023-10-20T11:00:00' AS SmallDateTime), 10.0000, 1, 1, 111)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (110, 2, 36, CAST(N'2023-10-07T11:01:00' AS SmallDateTime), 20.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (111, 2, 36, CAST(N'2023-10-07T11:04:00' AS SmallDateTime), 20.0000, 1, 1, 112)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (112, 3, 36, CAST(N'2023-10-07T11:05:00' AS SmallDateTime), 30.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (113, 1, 37, CAST(N'2023-10-07T11:07:00' AS SmallDateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (114, 2, 37, CAST(N'2023-10-07T11:08:00' AS SmallDateTime), 20.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (115, 3, 37, CAST(N'2023-10-07T11:08:00' AS SmallDateTime), 30.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (116, 1, 38, CAST(N'2023-10-07T11:17:00' AS SmallDateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (117, 1, 38, CAST(N'2023-10-07T11:17:00' AS SmallDateTime), 10.0000, 1, 1, 116)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (118, 2, 38, CAST(N'2023-10-07T11:31:00' AS SmallDateTime), 20.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (119, 2, 38, CAST(N'2023-10-07T11:32:00' AS SmallDateTime), 20.0000, 1, 1, 117)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (120, 3, 38, CAST(N'2023-10-07T11:39:00' AS SmallDateTime), 30.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (121, 3, 38, CAST(N'2023-10-07T11:39:00' AS SmallDateTime), 30.0000, 1, 0, 118)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (122, 1, 41, CAST(N'2023-10-10T21:44:00' AS SmallDateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (123, 1, 41, CAST(N'2023-10-09T21:48:00' AS SmallDateTime), 10.0000, 1, 1, 123)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (124, 2, 41, CAST(N'2023-10-19T21:51:00' AS SmallDateTime), 20.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (125, 3, 41, CAST(N'2023-10-20T21:52:00' AS SmallDateTime), 35.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (126, 3, 41, CAST(N'2023-10-09T21:52:00' AS SmallDateTime), 35.0000, 1, 1, 124)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (127, 3, 41, CAST(N'2023-10-21T21:53:00' AS SmallDateTime), 35.0000, 1, 1, 125)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (128, 1, 43, CAST(N'2026-12-05T16:10:00' AS SmallDateTime), 20.0000, 19, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (129, 2, 43, CAST(N'2026-12-05T16:11:00' AS SmallDateTime), 25.0000, 19, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (130, 3, 43, CAST(N'2026-12-05T16:11:00' AS SmallDateTime), 40.0000, 19, 1, NULL)
SET IDENTITY_INSERT [dbo].[TestAppointments] OFF
GO

-- Seed Tests
SET IDENTITY_INSERT [dbo].[Tests] ON
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (64, 108, 0, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (65, 109, 1, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (66, 110, 0, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (67, 111, 1, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (68, 112, 1, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (69, 113, 1, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (70, 114, 1, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (71, 115, 1, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (72, 116, 0, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (73, 117, 1, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (74, 118, 0, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (75, 119, 1, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (76, 120, 0, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (77, 122, 0, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (78, 123, 1, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (79, 124, 1, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (80, 125, 0, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (81, 126, 0, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (82, 127, 1, NULL, 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (83, 128, 1, NULL, 19)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (84, 129, 1, NULL, 19)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (85, 130, 1, NULL, 19)
SET IDENTITY_INSERT [dbo].[Tests] OFF
GO

-- Seed Licenses
SET IDENTITY_INSERT [dbo].[Licenses] ON
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (23, 110, 8, 1, CAST(N'2023-10-07T11:05:08.970' AS DateTime), CAST(N'2028-10-07T11:05:08.970' AS DateTime), NULL, 15.0000, 1, 1, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (24, 113, 9, 3, CAST(N'2023-10-07T11:08:12.973' AS DateTime), CAST(N'2033-10-07T11:08:12.973' AS DateTime), NULL, 20.0000, 1, 1, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (25, 121, 11, 3, CAST(N'2021-10-09T21:54:15.063' AS DateTime), CAST(N'2022-10-09T21:54:15.063' AS DateTime), NULL, 20.0000, 0, 1, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (26, 127, 11, 3, CAST(N'2023-10-10T08:43:53.227' AS DateTime), CAST(N'2033-10-10T08:43:53.227' AS DateTime), NULL, 20.0000, 0, 2, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (27, 128, 11, 3, CAST(N'2023-10-10T09:02:34.040' AS DateTime), CAST(N'2033-10-10T08:43:53.227' AS DateTime), NULL, 0.0000, 0, 3, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (28, 129, 11, 3, CAST(N'2023-10-10T09:05:13.243' AS DateTime), CAST(N'2033-10-10T08:43:53.227' AS DateTime), NULL, 0.0000, 1, 4, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (29, 132, 12, 3, CAST(N'2026-12-05T16:11:52.570' AS DateTime), CAST(N'2036-12-05T16:11:52.570' AS DateTime), NULL, 20.0000, 1, 1, 19)
SET IDENTITY_INSERT [dbo].[Licenses] OFF
GO

-- Seed InternationalLicenses
SET IDENTITY_INSERT [dbo].[InternationalLicenses] ON
INSERT [dbo].[InternationalLicenses] ([InternationalLicenseID], [ApplicationID], [DriverID], [IssuedUsingLocalLicenseID], [IssueDate], [ExpirationDate], [IsActive], [CreatedByUserID]) VALUES (16, 114, 9, 24, CAST(N'2023-10-07T11:09:00' AS SmallDateTime), CAST(N'2024-10-07T11:09:00' AS SmallDateTime), 1, 1)
INSERT [dbo].[InternationalLicenses] ([InternationalLicenseID], [ApplicationID], [DriverID], [IssuedUsingLocalLicenseID], [IssueDate], [ExpirationDate], [IsActive], [CreatedByUserID]) VALUES (17, 126, 11, 25, CAST(N'2023-10-09T22:26:00' AS SmallDateTime), CAST(N'2024-10-09T22:26:00' AS SmallDateTime), 1, 1)
INSERT [dbo].[InternationalLicenses] ([InternationalLicenseID], [ApplicationID], [DriverID], [IssuedUsingLocalLicenseID], [IssueDate], [ExpirationDate], [IsActive], [CreatedByUserID]) VALUES (18, 133, 12, 29, CAST(N'2026-12-05T16:14:00' AS SmallDateTime), CAST(N'2027-12-05T16:14:00' AS SmallDateTime), 1, 19)
SET IDENTITY_INSERT [dbo].[InternationalLicenses] OFF
GO

-- Seed DetainedLicenses
SET IDENTITY_INSERT [dbo].[DetainedLicenses] ON
INSERT [dbo].[DetainedLicenses] ([DetainID], [LicenseID], [DetainDate], [FineFees], [CreatedByUserID], [IsReleased], [ReleaseDate], [ReleasedByUserID], [ReleaseApplicationID]) VALUES (12, 27, CAST(N'2023-10-10T09:17:00' AS SmallDateTime), 150.0000, 1, 1, CAST(N'2023-10-10T09:20:00' AS SmallDateTime), NULL, 130)
INSERT [dbo].[DetainedLicenses] ([DetainID], [LicenseID], [DetainDate], [FineFees], [CreatedByUserID], [IsReleased], [ReleaseDate], [ReleasedByUserID], [ReleaseApplicationID]) VALUES (13, 27, CAST(N'2023-10-10T09:22:00' AS SmallDateTime), 200.0000, 1, 1, CAST(N'2023-10-10T09:23:00' AS SmallDateTime), NULL, 131)
INSERT [dbo].[DetainedLicenses] ([DetainID], [LicenseID], [DetainDate], [FineFees], [CreatedByUserID], [IsReleased], [ReleaseDate], [ReleasedByUserID], [ReleaseApplicationID]) VALUES (14, 27, CAST(N'2023-10-10T09:23:00' AS SmallDateTime), 300.0000, 1, 0, NULL, NULL, NULL)
SET IDENTITY_INSERT [dbo].[DetainedLicenses] OFF
GO
