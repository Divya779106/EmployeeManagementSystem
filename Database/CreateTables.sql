CREATE DATABASE IF NOT EXISTS EmployeeDB;

USE EmployeeDB;

CREATE TABLE IF NOT EXISTS Employees
(
    Id INT AUTO_INCREMENT PRIMARY KEY,

    Name VARCHAR(100) NOT NULL,

    Age INT NOT NULL,

    Gender VARCHAR(20) NOT NULL,

    MorningFood VARCHAR(100) NULL,

    AfternoonFood VARCHAR(100) NULL,

    EveningFood VARCHAR(100) NULL
);

INSERT INTO Employees
(
    Name,
    Age,
    Gender,
    MorningFood,
    AfternoonFood,
    EveningFood
)
VALUES
(
    'Ramya',
    24,
    'Female',
    'Idli',
    'Biryani',
    'Dosa'
);