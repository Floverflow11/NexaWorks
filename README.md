# NexaWorks

This project demonstrates a fluent query builder pattern `TicketQueryBuilder` to filter and manage support tickets efficiently in C#.

## Architecture
The following **Entity-Relationship Diagram** illustrates the database structure:

![ERD](./assets/entity_relationship_diagram.png)

## Database Setup

This project uses a Microsoft SQL Server database. A SQL script is provided to initialize the schema and data.

1.  **Locate the Script:** 
    *   `./database/nexaworks_dump.sql`.
2.  **Execute the Script:**
    *   Open **SQL Server Management Studio (SSMS)**.
    *   Connect to your local server instance.
    *   **File** &rarr; **Open** &rarr; **File...** and select `nexaworks_dump.sql`.
    *   Click the **Execute** button (or press `F5`) to run the script.
3.  **Configure:** Update the connection string in `AppDbContext.cs` to match your local server instance.

## Features
- **TicketQueryBuilder:** Fluent API for filtering tickets by Status, Product, Version, Date Ranges, and Keywords.
- **Demo Service:** Includes 20 pre-built query scenarios demonstrating various filtering combinations.