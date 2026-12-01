WARDOS AUTOMOT - Motorcycle Sales and Inventory Management System
C# Windows Forms (.NET 8) + Microsoft SQL Server
Author: Jon Rohnbert Biong (BSIT 3D)
=====================================================================

WHAT YOU NEED
  1. Visual Studio 2022 (17.8 or newer) with the ".NET desktop development" workload.
  2. SQL Server running on your PC: SQL Server Express, LocalDB, or Developer
     (the same one you use in SSMS).
  3. Internet on the first build only (Visual Studio downloads the
     Microsoft.Data.SqlClient package automatically).

HOW TO RUN
  1. Double-click MotorcycleSystem.sln  (opens in Visual Studio).
  2. Press F5 (or the green Start button).
  3. The first time, the program connects to SQL Server and CREATES the
     MotorcycleDB database for you (tables from your SQLQuery1.sql + sample data).
  4. Log in:
         Admin :  admin    / admin123
         Staff :  cashier  / cashier123

IF THE PROGRAM CANNOT CONNECT
  A "Database connection" window appears. Click the button that matches your
  SQL Server (SQL Express, LocalDB, or Default), then "Connect and Save".
  Your choice is saved in appsettings.json (next to the .exe).
  To find your server name: open SSMS, and read the "Server name" you log in with.
  Examples:   .\SQLEXPRESS     (localdb)\MSSQLLOCALDB     localhost

USING SSMS INSTEAD (OPTIONAL)
  Database\MotorcycleDB_Setup.sql  - open in SSMS and click Execute. It is safe
                                     to run more than once (keeps existing data).
  Database\Verify_Schema.sql       - the two INFORMATION_SCHEMA queries from
                                     your original file.

FEATURES
  - Login with roles (Admin / Staff); passwords are stored as SHA-256 hashes
  - Dashboard: product count, units in stock, today's orders and sales, low stock
  - New Sale: search products, build an order, checkout
      (saves ORDERS + ORDER_DETAILS and deducts PRODUCTS.Stock in one transaction)
  - Order History: filter by date, see the items of each order
  - Products: add / edit / delete / search (Admin edits, Staff views)
  - Categories and Users: Admin only

DATABASE (unchanged from your SQLQuery1.sql)
  USERS, CATEGORIES, PRODUCTS, ORDERS, ORDER_DETAILS  (same columns, keys and checks)
