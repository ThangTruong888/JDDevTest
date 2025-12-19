USE TravellerDatabase

 

DROP TABLE Traveller

DROP TABLE Company

CREATE TABLE Company (
    ID INT IDENTITY(1,1) NOT NULL ,
    Name varchar(255) NOT NULL,
    Address VARCHAR(255),
    AccountNo INT,
    PRIMARY KEY (ID)
);


CREATE TABLE Traveller (
    ID INT  IDENTITY(1,1) NOT NULL,
    CompanyId INT NOT NULL,
    Name VARCHAR(255) NOT NULL,
    DateOfBirth VARCHAR(10),
    Gender CHAR(1),
    PRIMARY KEY (ID),
    FOREIGN KEY (ID) REFERENCES Company(ID)
);
 
INSERT INTO Company(Name,Address,AccountNo)
VALUES('Widgets Inc','1 The High Street',123)

INSERT INTO Company(Name,Address,AccountNo)
VALUES('Legal Services PLC','22 Rathbone Place',987)


INSERT INTO Traveller(CompanyId,Name,DateOfBirth,Gender)
VALUES(1,'Fred Smith','1/1/1970','M')

INSERT INTO Traveller(CompanyId,Name,DateOfBirth,Gender)
VALUES(1,'Jim Jones','12/12/1985','M')

INSERT INTO Traveller(CompanyId,Name,DateOfBirth,Gender)
VALUES(1,'Mary Mumford','30/11/1994','F')

INSERT INTO Traveller(CompanyId,Name,DateOfBirth,Gender)
VALUES(2,'Carla Chester','18/6/1989','F')


SELECT * FROM Company

SELECT * FROM Traveller
 