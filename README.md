# Reservation Management System

Simple ASP.NET Core MVC application to manage users, spaces, and reservations.

## Features

- Manage users (CRUD)
- Manage spaces (CRUD)
- Create and delete reservations
- View reservation list

## Technologies

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server

## Project Structure

- Controllers → Handle requests
- Models → Database entities
- ViewModels → Data for views
- Services → Business logic
- Data → DbContext
- Views → UI (Razor)

## How to Run

1. Clone the project:
   ```bash
   git clone https://github.com/your-repo.git
   ````

2. Restore dependencies:
   ```bash
   dotnet restore
   ````

3. Run the app:
   ```bash
   dotnet run
   ````