2026
Course: Organization of Databases and Knowledge, coursework
Group: ITINF-25-1
Student: Perova Dariia Maksymivna
Supervisor: Yakovleva Olena Volodymyrivna


TOPIC: "Interpol Card Index" information system

The information system automates recording, storing, searching and processing information about registered criminals, the criminal cases they are involved in, their statuses in those cases, and criminal groups. It supports searching the card index by various features and building statistical diagrams on cases and articles.

The development uses the theory of relational database design based on the ER model, normalization principles, SQL, the ERwin design tool, MS Visual Studio and the C# programming language.


TECHNOLOGIES AND SOFTWARE

- C#, Windows Forms
- .NET Framework 4
- ADO.NET (System.Data.SqlClient)
- Microsoft Visual Studio 22
- Microsoft SQL Server Express 
- SQL Server Management Studio 22
- ERwin Data Modeler 
- draw.io (web version)


USERS
The system has no logins. Users sign in with a unique password.

1. Admin: can view, search, add, change and delete information about users, criminals, criminal groups and criminal cases.
   Password: Perova21122026

2. Detective: can view and search all information about criminals, groups and cases; can edit only the cases they lead.
   Passwords: Maxwell08032023, Vyshnevska20102020

3. Patrol: can only view and search information about criminals, groups and cases.
   Password: Smitt13042025

4. Analytic: can view and search information and build diagrams.
   Password: Braun24072020


HOW TO RUN

Requirements: Windows, .NET Framework, MS SQL Server Express (server localhost\SQLEXPRESS), SQL Server Management Studio.

1. Unpack the archive.
2. Open SQL Server Management Studio and connect to localhost\SQLEXPRESS.
3. Right-click Databases -> Attach -> Add and choose DB\Interpol.mdf.
4. Start program\Interpol.exe.
5. Enter the password.


FILES IN THE ARCHIVE

program\Interpol.exe - the application
program\Interpol.exe.config - application settings
program\Photos - criminal photos and the no_photo.png placeholder
program\Comments.txt - deployment instructions and user descriptions
DB\Interpol.mdf - database file
DB\Interpol_log.ldf - database transaction log
2026_ОБД_ІТІНФ_25_1_ПероваДарія.docx - explanatory note 
2026_ОБД_ІТІНФ_25_1_ПероваДарія.pdf - explanatory note in PDF
README.txt - general information about the project
