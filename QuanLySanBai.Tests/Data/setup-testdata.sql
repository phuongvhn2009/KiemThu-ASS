-- Tao bang du lieu kiem thu cho QuanLySanBai.Tests (SQL Server)

IF OBJECT_ID('dbo.LoginCases', 'U') IS NULL
CREATE TABLE dbo.LoginCases (
    CaseId NVARCHAR(50) NOT NULL PRIMARY KEY,
    [Group] NVARCHAR(50) NOT NULL,
    Login NVARCHAR(200) NOT NULL,
    Password NVARCHAR(200) NOT NULL,
    ExpectSuccess BIT NOT NULL,
    ExpectedErrorContains NVARCHAR(500) NULL,
    Description NVARCHAR(500) NOT NULL
);

IF OBJECT_ID('dbo.CourtSearchCases', 'U') IS NULL
CREATE TABLE dbo.CourtSearchCases (
    CaseId NVARCHAR(50) NOT NULL PRIMARY KEY,
    [Group] NVARCHAR(50) NOT NULL,
    SportName NVARCHAR(100) NULL,
    Area NVARCHAR(200) NULL,
    DaysOffset INT NULL,
    ExpectResults BIT NOT NULL,
    Description NVARCHAR(500) NOT NULL
);

IF OBJECT_ID('dbo.RegisterValidationCases', 'U') IS NULL
CREATE TABLE dbo.RegisterValidationCases (
    CaseId NVARCHAR(50) NOT NULL PRIMARY KEY,
    [Group] NVARCHAR(50) NOT NULL,
    HoVaTen NVARCHAR(200) NOT NULL,
    SoDienThoai NVARCHAR(50) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    Password NVARCHAR(200) NOT NULL,
    ConfirmPassword NVARCHAR(200) NOT NULL,
    TargetField NVARCHAR(100) NOT NULL,
    ExpectedErrorContains NVARCHAR(500) NOT NULL,
    Description NVARCHAR(500) NOT NULL
);
