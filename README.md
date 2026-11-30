
# IT Asset Management System

A Windows Forms desktop application developed using C# and Microsoft SQL Server to manage organizational IT assets through CRUD operations and DataGridView.

**Course:** Object Oriented Programming 2 (OOP2)  
**Project Type:** Individual Assignment  
**Project Title:** IT Asset Management System  
**Database:** ITAssetManagementDB

---

## Table of Contents

1. [Project Introduction and Overview](#1-project-introduction-and-overview)
2. [Project Objectives](#2-project-objectives)
3. [Technologies Used](#3-technologies-used)
4. [System Features and Functionalities](#4-system-features-and-functionalities)
5. [Application Interface and Screenshots](#5-application-interface-and-screenshots)
6. [Database Setup and Structure](#6-database-setup-and-structure)
7. [Application Workflow](#7-application-workflow)
8. [Installation and Configuration](#8-installation-and-configuration)
9. [Testing and Validation](#9-testing-and-validation)
10. [YouTube Tutorial References](#10-youtube-tutorial-references)
11. [GitHub References](#11-github-references)
12. [Conclusion and Acknowledgement](#12-conclusion-and-acknowledgement)

---

# 1. Project Introduction and Overview

### 1.1 Project Background

The IT Asset Management System is a desktop-based application designed to manage and organize IT equipment and resources. It provides a centralized way to maintain asset information, including asset names, categories, brands, models, purchase dates, prices, and current statuses.

### 1.2 Project Description

The application is developed using C# Windows Forms with Microsoft SQL Server as the backend database. A DataGridView control is used to display asset records, while Windows Forms controls allow users to insert, retrieve, update, delete, and search asset information.

### 1.3 Purpose of the Project

The primary purpose of this project is to demonstrate the implementation of CRUD operations using C# Windows Forms and SQL Server. It also demonstrates database connectivity, data validation, event handling, and displaying database records through DataGridView.

---

# 2. Project Objectives

The main objectives of this project are:

### 2.1 Asset Information Management

To provide a simple interface for entering and maintaining IT asset information, including asset identification, product details, purchase information, and availability status.

### 2.2 Database Integration

To establish a connection between the Windows Forms application and Microsoft SQL Server using ADO.NET for storing and retrieving asset information.

### 2.3 CRUD Operation Implementation

To implement the four fundamental database operations: Create, Read, Update, and Delete, allowing users to manage asset records efficiently.

### 2.4 DataGridView Implementation

To display database records in a structured tabular format and allow users to select existing assets for further operations.

### 2.5 Input Validation

To validate user inputs, prevent duplicate Asset IDs, and ensure that asset information is entered in the appropriate format.

### 2.6 User-Friendly Interface

To provide a single-form graphical interface containing input fields, ComboBoxes, action buttons, search functionality, and a DataGridView.

---

# 3. Technologies Used

The following technologies and development tools are used:

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| Windows Forms | Graphical user interface |
| .NET Framework 4.7.2 | Application framework |
| Microsoft Visual Studio | Development environment |
| Microsoft SQL Server | Relational database management |
| SQL Server Management Studio (SSMS) | Database creation and management |
| ADO.NET | Database connectivity |
| DataGridView | Displaying asset records |
| Git and GitHub | Source code management and project hosting |

---

# 4. System Features and Functionalities

The application provides the following features:

### 4.1 Add New Asset (Create)

Users can enter asset information through the input fields and save new records to the SQL Server database using the Add button.

Each asset is identified by a unique Asset ID, which helps prevent duplicate records.

### 4.2 View Asset Records (Read)

The application retrieves existing asset information from the database and displays it in the DataGridView.

The records are displayed with their corresponding Asset ID, Asset Name, Category, Brand, Model, Purchase Date, Price, and Status.

### 4.3 Update Asset Information (Update)

Users can double-click an existing row in the DataGridView to load the selected asset information into the corresponding input fields.

After modifying the required information, users can click the Update button to save the changes to the database.

### 4.4 Delete Asset Records (Delete)

Users can select an asset record from the DataGridView and remove it from the database using the Delete button.

A confirmation message is displayed before the deletion operation to prevent accidental removal of records.

### 4.5 Search Asset Information

The application provides a search option that allows users to find asset records using Asset ID or Asset Name.

Matching records are displayed in the DataGridView.

### 4.6 Clear Input Fields

The Clear button resets the input fields and ComboBox selections, allowing users to enter new asset information.

### 4.7 Input Validation

The application performs input validation before saving or updating records.

- Validates the Asset ID.
- Checks required input fields.
- Ensures a category and status are selected.
- Validates the Purchase Date using DD/MM/YYYY format.
- Checks numeric Price values.
- Prevents duplicate Asset IDs.

### 4.8 Asset Category Management

The Category ComboBox provides predefined categories:

- Laptop
- Desktop PC
- Monitor
- Printer
- Networking Device
- Storage Device
- Accessories
- Other

### 4.9 Asset Status Management

The Status ComboBox provides predefined asset statuses:

- Available
- Assigned
- Under Maintenance
- Retired
- Lost

---

# 5. Application Interface and Screenshots

This section presents screenshots of the developed application and its database operations.

### 5.1 Main Application Interface

The main interface contains asset information input fields, category and status selection controls, CRUD buttons, a search field, and a DataGridView for displaying asset records.

![IT Asset Management System - Main Interface](screenshots/main-form.png)

### 5.2 Add Asset Interface

This screenshot demonstrates the process of entering new asset information and inserting the record into the database.

### 5.3 Update Asset Interface

This screenshot demonstrates the process of selecting an existing asset, modifying its information, and updating the database record.

### 5.4 Delete Asset Confirmation

This screenshot demonstrates the confirmation message displayed before deleting a selected asset record.

### 5.5 Search Results

This screenshot demonstrates the search functionality and the matching records displayed in the DataGridView.

### 5.6 Database Records

This screenshot demonstrates the Assets table and its stored records in SQL Server Management Studio.

---

# 6. Database Setup and Structure

### 6.1 Database Information

The application uses Microsoft SQL Server to store and manage IT asset information.

| Database Component | Name |
|---|---|
| Database Name | ITAssetManagementDB |
| Table Name | Assets |
| Primary Key | AssetID |
| Database Tool | SQL Server Management Studio |

### 6.2 Assets Table Structure

The Assets table contains the following fields:

| Column Name | Data Type | Description |
|---|---|---|
| AssetID | INT | Unique asset identification number |
| AssetName | NVARCHAR(100) | Name of the IT asset |
| Category | NVARCHAR(50) | Asset category |
| Brand | NVARCHAR(50) | Manufacturer or brand |
| Model | NVARCHAR(50) | Asset model |
| PurchaseDate | DATE | Asset purchase date |
| Price | DECIMAL(12,2) | Purchase price |
| Status | NVARCHAR(30) | Current asset status |

### 6.3 Database Relationship

The application currently uses a single Assets table.

The AssetID column is defined as the Primary Key to ensure that each asset record has a unique identifier.

### 6.4 Sample Database Records

| AssetID | AssetName | Category | Brand | Status |
|---|---|---|---|---|
| 1001 | Dell Latitude 5420 - 01 | Laptop | Dell | Available |
| 1002 | HP V24i Monitor - 01 | Monitor | HP | Assigned |
| 1003 | Canon PIXMA G3020 - 01 | Printer | Canon | Under Maintenance |

---

# 7. Application Workflow

The application follows a simple database-driven workflow:

### 7.1 Application Initialization

When the application starts, the system establishes a connection with the SQL Server database and retrieves the existing asset records.

### 7.2 Data Entry

Users enter asset information through TextBox, ComboBox, and MaskedTextBox controls.

### 7.3 Database Operations

When an action button is clicked, the corresponding SQL query is executed through ADO.NET to perform the requested database operation.

### 7.4 DataGridView Refresh

After successful database operations, the DataGridView is refreshed to display the latest asset records.

### 7.5 Record Selection

Users can double-click a DataGridView row to retrieve the selected asset information into the input controls for editing or deletion.

---

# 8. Installation and Configuration

Follow the instructions below to configure and run the project on a local computer.

### 8.1 Prerequisites

Before running the application, ensure that the following software is installed:

- Microsoft Visual Studio
- .NET Framework 4.7.2
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### 8.2 Clone the GitHub Repository

Open Command Prompt or Git Bash and execute:

```bash
git clone https://github.com/nowrinjahancse-tech/IT-Asset-Management-System.git
```

### 8.3 Open the Visual Studio Project

Navigate to the cloned repository and open the solution file:

`IT Asset Management System.slnx`

### 8.4 Create the Database

Open SQL Server Management Studio and connect to your local SQL Server instance.

Locate the `ITAssetManagementDB.sql` script included in the repository, open it in a new query window, and execute the script to create the database, table, and initial sample records.

### 8.5 Configure the Connection String

Open the main C# source file and verify the SQL Server connection string.

Example:

```csharp
private readonly string connectionString =
    @"Data Source=.\SQLEXPRESS;Initial Catalog=ITAssetManagementDB;Integrated Security=True;TrustServerCertificate=True;";
```

Replace `.\SQLEXPRESS` with the SQL Server instance name configured on your computer, if necessary.

### 8.6 Build and Run

Open the solution in Visual Studio, build the project, and run the Windows Forms application.

After successful configuration, the application loads the existing asset records into the DataGridView.

---

# 9. Testing and Validation

The application includes several functional tests to verify the CRUD operations and input handling.

### 9.1 Insert Operation Testing

A new asset record is entered and submitted through the Add button. The expected result is that the record is stored in the SQL Server database and displayed in the DataGridView.

### 9.2 Read Operation Testing

The application retrieves all existing asset records from the Assets table and displays them in the DataGridView.

### 9.3 Update Operation Testing

An existing record is selected and modified. The updated information should be reflected in the database and DataGridView.

### 9.4 Delete Operation Testing

A selected asset is deleted after confirmation. The deleted record should no longer appear in the database or DataGridView.

### 9.5 Search Operation Testing

The search function is tested using Asset IDs and Asset Names to verify that matching records are retrieved correctly.

### 9.6 Input Validation Testing

The application is tested with empty fields, invalid dates, invalid numeric values, and duplicate Asset IDs to verify that invalid inputs are rejected.

---

# 10. YouTube Tutorial References

The following YouTube tutorials and playlist were used as learning references for understanding C# Windows Forms, SQL Server connectivity, CRUD operations, DataGridView events, and related implementation techniques.

### 10.1 CRUD and Windows Forms Tutorials

1. [Complete CRUD with SQL Server](https://youtu.be/4bQfxbSj4tg) — Reference for database CRUD implementation.

2. [Retrieve SQL Data into TextBox](https://youtu.be/KvXEqj8bbSg) — Reference for retrieving database records into input controls.

3. [Delete Selected DataGridView Row](https://youtu.be/PMOuMCWFctk) — Reference for selected-row deletion.

4. [DataGridView CellClick Event](https://youtu.be/myylvIDnbD8) — Reference for retrieving selected row values.

5. [Export DataGridView to Excel](https://youtu.be/7-6j_IzIY-s) — Additional reference for Excel export.

6. [CRUD Using SQL Stored Procedures](https://youtu.be/k7IkIeww_U0) — Reference for stored procedure-based database operations.

7. [SQL Server String or Binary Data Truncation](https://youtu.be/LHJYGnGbxJM) — Reference for SQL Server data-length errors.

8. [ASP.NET CRUD Using Stored Procedures](https://youtu.be/PGzH-gV_6po) — Additional reference for CRUD concepts.

9. [Check Existing Records Before Insert](https://youtu.be/svPQ1Ze6uTs) — Reference for duplicate record validation.

10. [ASP.NET GridView Delete Confirmation](https://youtu.be/X-o44lSFAPw) — Additional reference for deletion confirmation.

11. [Load SQL Data into DataGridView](https://youtu.be/2gG71MBGJ4k) — Reference for loading database records into DataGridView.

12. [Retrieve SQL Data into TextBox - Shorts](https://youtu.be/9YIp-rslQ2k) — Additional reference for database retrieval.

13. [Import Excel Data into DataGridView](https://youtu.be/eBgBIU3NMHI) — Additional reference for Excel import.

### 10.2 Complete YouTube Playlist

[View the Complete C# and SQL Server Tutorial Playlist](https://youtube.com/playlist?list=PL4Qls_AA7vWKaDjq6L9z7JQS3Y4brOKmK)

---

# 11. GitHub References

### 11.1 README Documentation Reference

[Docker Samples - Example Voting App](https://github.com/dockersamples/example-voting-app)

This repository was reviewed as a reference for organizing GitHub project documentation, including project descriptions, getting-started instructions, architecture information, and notes.

The repository is used only as a documentation reference and is not the source code of this IT Asset Management System.

### 11.2 README Writing Tutorial

[YouTube - How to Write a README.md File](https://youtu.be/QcZKsbgsLa4)

This tutorial was used as a learning reference for preparing the project's GitHub README documentation, including features, screenshots, project descriptions, and usage instructions.

### 11.3 Project Repository

[IT Asset Management System - GitHub Repository](https://github.com/nowrinjahancse-tech/IT-Asset-Management-System)

---

# 12. Conclusion and Acknowledgement

### 12.1 Conclusion

The IT Asset Management System demonstrates the practical implementation of object-oriented programming concepts, Windows Forms application development, SQL Server database connectivity, and CRUD operations using DataGridView.

The application provides a centralized interface for managing IT asset information and demonstrates the integration of C# with a relational database.

### 12.2 Acknowledgement

The development of this project was supported by the learning resources, tutorials, and documentation references listed above.

These materials helped in understanding Windows Forms development, SQL Server integration, CRUD operations, DataGridView functionality, and GitHub documentation practices.
