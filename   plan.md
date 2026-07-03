# Hotel Finance Dashboard - Implementation Plan

## Goal

Build a small full-stack prototype for a hotel finance dashboard using:

* React
* TypeScript
* ASP.NET Core Web API
* PostgreSQL
* Docker Compose
* OpenAI API for AI-generated financial insights

The purpose is to demonstrate the ability to quickly adapt to the .NET ecosystem while building a practical SaaS-style application in the hotel finance domain.

---

## Core Features

### 1. Hotel List

Display a list of mock hotels.

Each hotel has:

* id
* name
* city
* country

### 2. Monthly Financial Dashboard

For the selected hotel, display monthly financial metrics:

* month
* budgetRevenue
* actualRevenue
* occupancyRate
* adr
* revPar
* variance
* variancePercentage

### 3. Create / Edit Monthly Data

Allow users to add and update monthly financial data.

### 4. AI Financial Insights

Add a button:

Generate AI Insights

The backend sends selected hotel financial data to the OpenAI API and returns a short business-oriented analysis.

Example output:

"Actual revenue is 8% below budget. Occupancy remains healthy, but ADR is lower than expected. Consider reviewing pricing strategy for the next month."

---

## Tech Stack

### Frontend

* React
* TypeScript
* Vite
* Tailwind CSS
* TanStack Query

### Backend

* ASP.NET Core Web API
* Entity Framework Core
* PostgreSQL
* OpenAI API integration

### Infrastructure

* Docker Compose
* PostgreSQL container
* Backend container
* Frontend container

---

## API Endpoints

### Hotels

GET /api/hotels

POST /api/hotels

### Financial Records

GET /api/hotels/{hotelId}/financial-records

POST /api/hotels/{hotelId}/financial-records

PUT /api/financial-records/{id}

DELETE /api/financial-records/{id}

### AI Insights

POST /api/ai/financial-insights

---

## Database Models

### Hotel

* Id
* Name
* City
* Country
* CreatedAt

### FinancialRecord

* Id
* HotelId
* Month
* BudgetRevenue
* ActualRevenue
* OccupancyRate
* Adr
* RevPar
* CreatedAt
* UpdatedAt

---

## Implementation Steps

1. Create ASP.NET Core Web API project
2. Add PostgreSQL and Entity Framework Core
3. Create Hotel and FinancialRecord models
4. Add seed data
5. Implement REST API endpoints
6. Create React frontend with hotel selector
7. Display financial dashboard table
8. Add create/edit form
9. Add AI insights endpoint
10. Connect OpenAI API
11. Add Docker Compose setup
12. Write README

---

## Non-goals

Do not implement:

* Authentication
* User roles
* Real hotel API integrations
* Web scraping
* Payments
* Production deployment
* Complex permissions
