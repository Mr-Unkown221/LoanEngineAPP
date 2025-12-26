DROP DATABASE LoanEngineDB
GO
CREATE DATABASE LoanEngineDB
GO
USE LoanEngineDB
GO


CREATE TABLE Users (
    UserID INT IDENTITY(1,1)CONSTRAINT pk_Users_UserID PRIMARY KEY,

    Username VARCHAR(50) NOT NULL CONSTRAINT uq_Users_Username UNIQUE,

    [Password] VARCHAR(100) NOT NULL,

    [Role] VARCHAR(20) CONSTRAINT chk_Users_Role CHECK ([Role] IN ('LoanOfficer', 'ComplianceOfficer', 'Admin','Customer')),

    IsActive BIT CONSTRAINT df_Users_IsActive DEFAULT 1,

    CreatedAt DATETIME CONSTRAINT df_Users_CreatedAt DEFAULT GETDATE()
);



CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) CONSTRAINT pk_Customers_CustomerID PRIMARY KEY,

    Name VARCHAR(100) NOT NULL,

    DateOfBirth DATE NOT NULL,

    EmploymentType VARCHAR(20) CONSTRAINT chk_Customers_EmploymentType CHECK (EmploymentType IN ('Salaried', 'SelfEmployed')),

    MonthlyIncome DECIMAL(12,2) NOT NULL,

    CityTier INT CONSTRAINT chk_Customers_CityTier CHECK (CityTier IN (1,2,3)),

    ExistingLoanObligation DECIMAL(12,2) CONSTRAINT df_Customers_ExistingLoanObligation DEFAULT 0
);



CREATE TABLE LoanProducts (
    ProductID INT IDENTITY(1,1) CONSTRAINT pk_LoanProducts_ProductID PRIMARY KEY,

    Name VARCHAR(100) NOT NULL,

    MinAmount DECIMAL(12,2) NOT NULL,
    MaxAmount DECIMAL(12,2) NOT NULL,

    BaseInterestRate DECIMAL(5,2) NOT NULL,

    MaxTenureMonths INT NOT NULL,

    Segment VARCHAR(20) CONSTRAINT chk_LoanProducts_Segment CHECK (Segment IN ('Standard', 'Premium', 'Risky'))
);

CREATE TABLE LoanApplications (
    ApplicationID INT IDENTITY(1,1) CONSTRAINT pk_LoanApplications_ApplicationID PRIMARY KEY,

    CustomerID INT NOT NULL,
    ProductID INT NOT NULL,

    AppliedAmount DECIMAL(12,2) NOT NULL,
    TenureMonths INT NOT NULL,

    RequestedOn DATETIME CONSTRAINT df_LoanApplications_RequestedOn DEFAULT GETDATE(),

    [Status] VARCHAR(20) CONSTRAINT chk_LoanApplications_Status CHECK ([Status] IN ('New', 'Approved', 'Rejected', 'ManualReview')) DEFAULT 'New',

    FinalInterestRate DECIMAL(5,2) NULL,

    RejectionReason VARCHAR(255) NULL, CONSTRAINT fk_LoanApplications_CustomerID FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),

    CONSTRAINT fk_LoanApplications_ProductID FOREIGN KEY (ProductID) REFERENCES LoanProducts(ProductID)
);

CREATE TABLE Documents (
    DocumentID INT IDENTITY(1,1) CONSTRAINT pk_Documents_DocumentID PRIMARY KEY,

    ApplicationID INT NOT NULL,

    DocumentType VARCHAR(30) CONSTRAINT chk_Documents_DocumentType CHECK (DocumentType IN ('IDProof','AddressProof','BankStatement','SalarySlip','BusinessProof')),

    UploadedOn DATETIME CONSTRAINT df_Documents_UploadedOn DEFAULT GETDATE(),

    [Status] VARCHAR(20) CONSTRAINT chk_Documents_Status CHECK ([Status] IN ('Pending', 'Verified', 'Rejected')) DEFAULT 'Pending',

    CoverageMonths INT NULL, CONSTRAINT fk_Documents_ApplicationID FOREIGN KEY (ApplicationID) REFERENCES LoanApplications(ApplicationID)
);

CREATE TABLE RuleAudits (
    RuleAuditID INT IDENTITY(1,1) CONSTRAINT pk_RuleAudits_RuleAuditID PRIMARY KEY,

    ApplicationID INT NOT NULL,

    RuleName VARCHAR(100) NOT NULL,

    Outcome VARCHAR(10) CONSTRAINT chk_RuleAudits_Outcome CHECK (Outcome IN ('Passed', 'Failed')),

    [Message] VARCHAR(255) NOT NULL,

    EvaluatedOn DATETIME CONSTRAINT df_RuleAudits_EvaluatedOn DEFAULT GETDATE(), CONSTRAINT fk_RuleAudits_ApplicationID FOREIGN KEY (ApplicationID) REFERENCES LoanApplications(ApplicationID)
);

SELECT * FROM Users;
SELECT * FROM Customers;
SELECT * FROM LoanProducts;
SELECT * FROM LoanApplications;
SELECT * FROM Documents;
SELECT * FROM RuleAudits;


