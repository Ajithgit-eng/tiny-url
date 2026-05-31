# Tiny URL

A full stack URL shortener web application built with Angular and ASP.NET Core.

## Tech Stack
- Frontend: Angular
- Backend: ASP.NET Core Minimal API
- Database: SQLite
- Logging: Serilog

## Prerequisites
- .NET 8 SDK
- Node.js 20+
- Angular CLI

## How to Run

### Backend
```bash
cd Backend/TinyUrl.Api
dotnet run
```
Backend runs on: http://localhost:5046

### Frontend
```bash
cd Frontend
npm install
ng serve
```
Frontend runs on: http://localhost:4200

## Features
- Shorten any URL
- Mark URLs as Private
- View click counts
- Copy short URL to clipboard
- Search and delete URLs
- Redirects to original URL

## API Routes
- POST /api/add - Create short URL
- GET /api/public - List public URLs
- GET /{code} - Redirect to original URL
- DELETE /api/delete/{code} - Delete URL
- PUT /api/update/{code} - Update URL
- DELETE /api/delete-all - Delete all URLs