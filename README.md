# HookHarbor

**Every event, safely delivered.**

HookHarbor is a web platform that delivers webhooks from one application to another. A developer registers an endpoint and sends events to HookHarbor through a REST API. HookHarbor delivers each event in the background, signs every request, retries failed deliveries, records every attempt, and lets the developer replay failed events.

## Why

If an app sends a message to a server that is down or slow, the message is lost. HookHarbor adds retries, duplicate protection and delivery logs so important events are not lost.

## Features

- Register, login and role-based access (Admin, Developer)
- Projects, API keys (stored hashed) and webhook endpoints
- `POST /api/events` with API-key authentication and idempotency key
- Background delivery with signed requests (HMAC-SHA256) and automatic retries
- Delivery logs, Failed List and manual replay
- Dashboard with delivery statistics
- Admin panel

## Tech stack

ASP.NET Core MVC (.NET 8), Razor Views, C#, Dapper, SQL Server, ASP.NET Core Identity, Bootstrap 5, jQuery

## Run locally

1. Clone the repo and open `HookHarbor.sln` in Visual Studio 2022.
2. Set `DefaultConnection` in `appsettings.json` to your SQL Server.
3. Run `Update-Database` in the Package Manager Console.
4. Run the project.

## Author

Abdul Manan , PUCIT, University of the Punjab. Web Technologies course project.

Database scripts are in HookHarbor/HookHarbor.Database
