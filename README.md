# CarModels - Vehicle Information Explorer

A web application that allows users to select a car make and manufacture year, and view available vehicle types and models for the selected criteria. Built with **.NET 8** (backend) and **Angular 21** (frontend), powered by the [NHTSA Vehicle API](https://vpic.nhtsa.dot.gov/api/).

## Features

- Search and select from all available car makes (with autocomplete)
- View vehicle types for a selected make
- Filter models by make, year, and optionally vehicle type
- Responsive dark-themed UI with glassmorphism design
- In-memory caching for frequently accessed data
- Clean Architecture with CQRS pattern (MediatR)

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Backend | .NET 8, ASP.NET Core Web API |
| Frontend | Angular 21, TypeScript, RxJS |
| Architecture | Clean Architecture, CQRS (MediatR) |
| Containerization | Docker, Docker Compose, Nginx |
| External API | NHTSA Vehicle API |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 20+](https://nodejs.org/) and npm
- [Docker](https://www.docker.com/get-started) and Docker Compose (for containerized setup)

## Getting Started

### Option 1: Run with Docker (Recommended)

1. **Clone the repository**
   ```bash
   git clone https://github.com/<your-username>/CarModels.git
   cd CarModels
   ```

2. **Start the application**
   ```bash
   docker-compose up --build
   ```

3. **Access the application**
   - Frontend: http://localhost
   - Backend API: http://localhost:5140/swagger

### Option 2: Run Locally (Without Docker)

#### Start the Backend

1. Navigate to the project root:
   ```bash
   cd CarModels
   ```

2. Restore dependencies and run:
   ```bash
   dotnet restore
   dotnet run --project CarModels.API
   ```

3. The API will be available at `http://localhost:5140`. Swagger UI is available at `http://localhost:5140/swagger`.

#### Start the Frontend

1. Navigate to the Angular project:
   ```bash
   cd car-models-client
   ```

2. Install dependencies and run:
   ```bash
   npm install
   npm start
   ```

3. The app will be available at `http://localhost:4200`.

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/cars/get-all-makes` | Get all car makes |
| GET | `/api/cars/vehicletypes/{makeId}` | Get vehicle types for a specific make |
| GET | `/api/cars/get-car-models?makeId={id}&year={year}&vehicleType={type}` | Get models (vehicleType is optional) |

## Project Structure

```
CarModels/
├── CarModels.Domain/           # Domain models and interfaces
├── CarModels.Application/      # CQRS queries, handlers, and interfaces
├── CarModels.Infrastructure/   # External API integration and DTOs
├── CarModels.API/              # ASP.NET Core Web API controllers
├── car-models-client/          # Angular 21 frontend
│   ├── src/app/
│   │   ├── models/             # TypeScript interfaces
│   │   ├── services/           # HTTP service layer
│   │   ├── app.ts              # Main component
│   │   ├── app.html            # Component template
│   │   └── app.css             # Component styles
│   ├── Dockerfile              # Frontend Docker config
│   └── nginx.conf              # Nginx reverse proxy config
├── Dockerfile                  # Backend Docker config
├── docker-compose.yml          # Multi-container orchestration
└── CarModels.sln               # .NET solution file
```

## External APIs Used

- [Get All Makes](https://vpic.nhtsa.dot.gov/api/vehicles/getallmakes?format=json)
- [Get Vehicle Types for Make by Id](https://vpic.nhtsa.dot.gov/api/vehicles/GetVehicleTypesForMakeId/448?format=json)
- [Get Models for Make Id and Year](https://vpic.nhtsa.dot.gov/api/vehicles/GetModelsForMakeIdYear/makeId/474/modelyear/2015?format=json)
