# PeopleCRUD
Simple .NET Windows Form App using C#.

Uses SQL Server 2022 to Store Personal info of a person in the `people` table in `People` database
(Can be changed by modifying the `DatabaseConnection` class)

Specification of `people` table
```
People(
  FullName varchar(255) NOT NULL,
  Address varchar(255) NOT NULL,
  Email varchar(255) PRIMARY KEY,
  PHONE varchar(10)
)
```
## Running
Open the `PeopleCRUD.sln` using Visual Studio Community and run the program
