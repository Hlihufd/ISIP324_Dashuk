PC Builder

A desktop application for building custom PC configurations, selecting hardware components, checking compatibility, and calculating the total cost of a computer.

Features

* Component Selection — choose PC components, including processors, motherboards, graphics cards, RAM, CPU coolers, cases, and power supplies.
* Component Search — search for hardware by name.
* Manufacturer Filtering — filter components by manufacturer.
* PC Configuration — view all selected components, their specifications, and individual prices.
* Total Price Calculation — automatically calculate the total cost of the selected configuration.
* Compatibility Validation — check whether selected hardware components are compatible.
* Build Management — save configurations with a custom name and author.
* Saved Builds — browse previously saved PC configurations.

Hardware Compatibility Checks

The application validates the following compatibility requirements:

* CPU, motherboard, and CPU cooler socket compatibility.
* Motherboard form factor and PC case compatibility.
* Motherboard memory type and RAM compatibility.
* Power supply capacity and graphics card power requirements.

Technologies

* C#
* WPF
* .NET
* Entity Framework
* Microsoft SQL Server
* SQL Server Management Studio

Architecture and Implementation

* Partial classes for extending Entity Framework-generated models.
* Database-driven hardware catalog.
* Entity Framework for database access.
* Dynamic PC configuration and price calculation.
* Hardware compatibility validation.

Screenshots

Screenshots of the application will be added here.

Getting Started

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Configure the Microsoft SQL Server connection string.
4. Create or restore the required database.
5. Apply the database configuration required by the project.
6. Build and run the application.

Project Structure

The project contains the desktop application, database-related components, and the logic responsible for PC configuration and hardware compatibility validation.

⸻

Project: PC Builder
Platform: Windows Desktop
Framework: .NET
Database: Microsoft SQL Server
