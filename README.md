# Weather Microservice

A RESTful Weather microservice built with .NET Core that provides current, historical, and forecast weather data, with CSV export and weather alerts.

---

## Overview

This repository contains two main projects:

1. **WeatherMicroservice** – Provides REST APIs for current, forecast, and historical weather data, CSV export, and alerts.
2. **BffSystemDesign** – Documentation and design for a Backend-for-Frontend (BFF) system in a multi-service platform.

> **Note:** The BFF project is maintained separately in `/BffSystemDesign/README.md` 
> 
> **README.md** – Describes the BFF system, design principles, and usage notes.
> 
> **BFF_Architecture_Design** – Diagram and detailed architecture overview showing how the BFF interacts with multiple backend services.

---

## Weather Microservice Features

* REST API endpoints for weather data retrieval
* Export weather data to CSV
* Subscribe to weather alerts
* Caching to reduce API calls and improve performance
* OpenAPI / Swagger documentation
* Unit tests covering main functionality
* CI/CD pipeline with GitHub Actions (builds and tests automatically)
* Deployed to Azure App Service via CI/CD

---

## Getting Started

### Prerequisites

* .NET 8 SDK
* SQLite
* OpenWeatherMap API key

### Clone the Repository

```
git clone https://github.com/maxtan66/weather-microservice-app.git
cd WeatherMicroservice
```

### Run Locally

```
dotnet run --project WeatherMicroservice.API 
```

* The API will run on `https://localhost:5001` (or configured port)
* Swagger UI is available at `https://localhost:5001/swagger` (or configured port)

---

## Configuration

### Environment Variables

- `OPENWEATHER_API_KEY` : Your OpenWeatherMap API key (used to fetch weather data)
- `ConnectionStrings:WeatherDb` : Database connection string
- `SECURE_API_KEY` : API key used for authorizing requests to the Weather microservice

### AppSettings Example

```json
{
  "ConnectionStrings": {
    "WeatherDb": "Data Source=App_Data/weather.db"
  },
  "ApiKey": "<YOUR_SECURE_API_KEY>",
  "OpenWeather": {
    "ApiKey": "<YOUR_API_KEY>"
  }
}
```
## Running Swagger on Azure

1. Open the deployed Swagger UI:  
   [https://weathermicroservice2026-fmacd5a8b3axg4aa.malaysiawest-01.azurewebsites.net/swagger](https://weathermicroservice2026-fmacd5a8b3axg4aa.malaysiawest-01.azurewebsites.net/swagger)
2. Click **Authorize** in the top right.
3. Enter your API key to test endpoints
4. Swagger UI will allow testing all endpoints directly in the browser

---

## API Endpoints

### Current Weather

* **GET** `/api/weather/current?city=Singapore`

Example Response:

```json
{
  "city": "Singapore",
  "temperature": 30,
  "humidity": 70,
  "recordedAt": "2026-03-17T10:00:00Z"
}
```

### Forecast Weather

* **GET** `/api/Weather/forecast/short-term?city=Singapore`

### Historical Weather

* **GET** `/api/weather/history?city=Singapore`

### Export CSV

* **GET** `/api/weather/export?city=Singapore`

### Subscribe to Alerts

* **POST** `/api/weatheralerts/subscribe`
* Body:

```json
{
  "subscriberEmail": "user@example.com",
  "city": "Singapore",
  "minTemperature": 5,
  "maxTemperature": 25,
  "createdAt": "2026-03-17T04:52:43.272Z"
}
```
### List of subscribers

* **GET** `/api/WeatherAlerts/Singapore`
---

## Authentication & Security

* API key verification
* HTTPS enforced for all endpoints

---

## Database

* **DbContext Entities:**

  * `WeatherData` (City, Temperature, Humidity, RecordedAt)
  * `WeatherAlertSubscriptions` (Email, City, AlertType)

* Migrations can be run with:

```
dotnet ef database update
```

---

## Caching

* Frequently requested data is cached to reduce external API calls
* Improves performance and reduces latency for clients

---

## Testing

* Unit and integration tests are located in `WeatherMicroservice.Tests`
* Run tests with:

```
dotnet test WeatherMicroservice.Tests
```

---

## CI/CD

* Automated build, test, and deployment pipeline via GitHub Actions
* Runs on every push to `main` branch
* Deploys automatically to Azure App Service if all tests pass
* Use environment variables for API keys & connection strings

---

## Future Improvements

* Advanced analytics such as average temperature trends, extreme weather patterns, and forecasts aggregation
* Background worker process for production environments that polls weather APIs every X minutes and triggers alerts to subscribers via email
* JWT-based authentication for secure access to the API
* Retry & Circuit Breaker implemented with Polly to prevent cascading failures if external APIs (OpenWeatherMap) are temporarily unavailable
* Improved logging and monitoring for production readiness
* Ability to configure alert thresholds dynamically for subscribers

---

