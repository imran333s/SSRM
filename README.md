# SSRM Microservices Solution

Enterprise-level healthcare/RCM backend solution built using ASP.NET Core Microservices, Onion Architecture, Ocelot API Gateway, CQRS, and SQL Server.

---

# Tech Stack

- ASP.NET Core / .NET 8
- C#
- SQL Server
- Entity Framework Core
- Ocelot API Gateway
- Onion Architecture
- CQRS + MediatR
- JWT Authentication
- REST APIs
- Microservices Architecture

---

# Project Structure

SSRM/
│
├── SSRM.APIGateway
│
├── SSRM.IdentityServer.API
├── SSRM.IdentityServer.Application
├── SSRM.IdentityServer.Domain
├── SSRM.IdentityServer.Infrastructure
│
├── SSRM.MedicalCoding.API
├── SSRM.MedicalCoding.Application
├── SSRM.MedicalCoding.Domain
├── SSRM.MedicalCoding.Infrastructure
│
├── SSRM.AR.API
├── SSRM.AR.Application
├── SSRM.AR.Domain
├── SSRM.AR.Infrastructure
│
├── SSRM.EVBV.API
├── SSRM.EVBV.Application
├── SSRM.EVBV.Domain
├── SSRM.EVBV.Infrastructure

---

# Architecture

This solution follows:

- Clean / Onion Architecture
- CQRS Pattern
- Repository Pattern
- Dependency Injection
- Separation of Concerns

Each microservice contains:

- API Layer
- Application Layer
- Domain Layer
- Infrastructure Layer

---

# API Gateway

Ocelot API Gateway is used for:

- Routing
- Centralized API access
- Aggregation
- Authentication flow

Gateway Project:

SSRM.APIGateway

---

# Features

- Authentication & Authorization
- Medical Coding Module
- AR Module
- EVBV Module
- Identity Service
- CQRS-based request handling
- Modular microservices structure

---

# Setup Instructions

## 1. Clone Repository

git clone https://github.com/imran333s/SSRM.git

## 2. Open Solution

Open solution in Visual Studio 2022/2026

## 3. Configure Database

Update connection strings in:

appsettings.json

## 4. Restore Packages

dotnet restore

## 5. Run Migration

Update database if required.

## 6. Run Projects

Run:

- API Gateway
- Required Microservices

---

# Branching Strategy

Main Branch:

main

Feature Branches:

feature/*

Examples:

feature/medical-coding-cqrs
feature/identity-auth

---

# Development Workflow

1. Create feature branch
2. Implement feature
3. Commit changes
4. Push branch
5. Create Pull Request
6. Review & Merge into main

---

# Author

Md Imran
Full Stack .NET Developer
