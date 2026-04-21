CREATE DATABASE WeiqiDB;
GO

USE WeiqiDB;
GO

CREATE TABLE GameRecords (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    BlackPlayer NVARCHAR(100) NULL,
    WhitePlayer NVARCHAR(100) NULL,
    BoardSize INT NOT NULL DEFAULT 19,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    Notes NVARCHAR(MAX) NULL
);

CREATE TABLE MoveRecords (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    GameRecordId INT NOT NULL,
    MoveNumber INT NOT NULL,
    Color INT NOT NULL,
    X INT NULL,
    Y INT NULL,
    IsPass BIT NOT NULL DEFAULT 0,
    CapturedStones NVARCHAR(500) NULL,
    FOREIGN KEY (GameRecordId) REFERENCES GameRecords(Id) ON DELETE CASCADE
);

CREATE TABLE Patterns (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Category NVARCHAR(100) NOT NULL,
    BoardSize INT NOT NULL DEFAULT 19,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE PatternMoves (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PatternId INT NOT NULL,
    MoveNumber INT NOT NULL,
    Color INT NOT NULL,
    X INT NOT NULL,
    Y INT NOT NULL,
    Comment NVARCHAR(MAX) NULL,
    FOREIGN KEY (PatternId) REFERENCES Patterns(Id) ON DELETE CASCADE
);

CREATE INDEX IX_MoveRecords_GameRecordId ON MoveRecords(GameRecordId, MoveNumber);
CREATE INDEX IX_PatternMoves_PatternId ON PatternMoves(PatternId, MoveNumber);
CREATE INDEX IX_Patterns_Category ON Patterns(Category);

INSERT INTO Patterns (Name, Description, Category, BoardSize) VALUES 
('星位小飞挂', '常见的星位挂角方式', '星定式', 19),
('星位一间低夹', '对星位小飞挂的夹击定式', '星定式', 19),
('小目小飞挂', '小目最常见的挂角方式', '小目定式', 19),
('小目一间高挂', '小目现代定式', '小目定式', 19),
('三三定式', '三三定式基础型', '三三定式', 19);

GO
