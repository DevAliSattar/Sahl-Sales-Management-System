# Sahl Sales Management

**Project Type:** C# / 3-Tier Architecture

## Overview
**Sahl Sales Management System** is a desktop application built using **C#** and **MySQL**, following the **3-Tier Architecture** pattern.  
It demonstrates a clean separation of concerns between the **Data Access Layer (DAL)**, **Business Logic Layer (BLL)**, and **Presentation Layer (PL/UI)**, making the application **scalable, maintainable, and easy to extend**.

---

## Architecture

1. **Data Access Layer (DAL)**  
   - Responsible for all interactions with the MySQL database.  
   - Performs CRUD operations (Create, Read, Update, Delete).  
   - Encapsulates database queries and ensures secure data handling.

2. **Business Logic Layer (BLL)**  
   - Contains the core logic of the system.  
   - Processes and validates data before passing it to the presentation layer.  
   - Enforces business rules for sales management.

3. **Presentation Layer (PL/UI)**  
   - Provides the graphical user interface (GUI) for end-users.  
   - Interacts with the user to display data and collect input.  
   - Calls BLL methods to perform operations and show results.

---

## Technologies Used
- **Programming Language:** C#  
- **Database:** MySQL  
- **Architecture:** 3-Tier (DAL, BLL, PL/UI)  
- **Development Environment:** Visual Studio

---

## Features
- Add, update, delete, and search sales records.  
- Clear separation of concerns for maintainability.  
- Demonstrates **object-oriented programming (OOP)** concepts.  
- MySQL integration for robust database handling.  
- Modular design for future scalability and feature additions.

---

## Project Structure
