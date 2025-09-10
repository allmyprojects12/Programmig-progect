CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Employee'))
);

CREATE TABLE Agents (
    AgentID INT IDENTITY(1,1) PRIMARY KEY,
    AgentName NVARCHAR(200) NOT NULL,
    AgentPhone NVARCHAR(50) NOT NULL
);

CREATE TABLE Owners (
    OwnerID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Personal_IDNumber NVARCHAR(30) NOT NULL,
    PhoneNumber NVARCHAR(50) NOT NULL
);

CREATE TABLE Tenants (
    TenantID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Personal_IDNumber NVARCHAR(30) NOT NULL,
    Phone NVARCHAR(50) NOT NULL
);

CREATE TABLE Properties (
    PropertyID INT IDENTITY(1,1) PRIMARY KEY,
    OwnerID INT NOT NULL,
    Type NVARCHAR(50) NOT NULL,
    Address NVARCHAR(150) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    TotalRent DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(50) NOT NULL CHECK (Status IN ('Available', 'Rented')),
    CONSTRAINT FK_Properties_Owners FOREIGN KEY (OwnerID) REFERENCES Owners(OwnerID)
        ON DELETE CASCADE ON UPDATE CASCADE
);


CREATE TABLE Properties (
    PropertyID INT IDENTITY(1,1) PRIMARY KEY,
    OwnerID INT NOT NULL,
    [Type] NVARCHAR(50) NOT NULL,
    [Address] NVARCHAR(150) NOT NULL,
    [Description] NVARCHAR(MAX) NULL,
    TotalRent DECIMAL(18,2) NOT NULL,
    [Status] NVARCHAR(50) NOT NULL CHECK ([Status] IN ('Available', 'Rented')),


    CONSTRAINT FK_Properties_Owners FOREIGN KEY (OwnerID)
        REFERENCES Owners(OwnerID)
        ON DELETE CASCADE ON UPDATE NO ACTION
);
