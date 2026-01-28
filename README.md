# Distributed Job Queue

A Redis-backed distributed job queue system built with .NET.

This project demonstrates a simple but practical background job processing architecture using a Web API and a Worker Service.

---

## Features

- Job enqueue API
- Background Worker Service
- Redis-based queue
- Retry mechanism
- Dead Letter Queue (DLQ)
- Basic metrics endpoint
- Health check endpoint
- Docker support (optional)

---

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- Worker Service
- Redis
- Docker & Docker Compose (optional)

---

## Architecture Overview

- **Job.Api**
  - Accepts job requests
  - Stores job state in Redis
  - Exposes metrics and health endpoints

- **Worker.Service**
  - Consumes jobs from Redis queue
  - Processes jobs asynchronously
  - Handles retry logic and dead-letter queue

- **Redis**
  - Main job queue
  - Job state storage
  - Metrics counters

---

## Run Locally (Recommended)

# Requirements

- .NET 8 SDK
- Redis running on `localhost:6379`

# Steps

1. Start Redis
2. Run `Job.Api`
3. Run `Worker.Service`
4. Open Swagger UI and enqueue jobs

---

# API Endpoints

- `POST /api/jobs`  
  Enqueue a new job

- `GET /api/jobs/{id}`  
  Get job status

- `GET /api/admin/metrics`  
  View queue metrics

- `GET /health`  
  Health check endpoint

---

# Docker (Optional)

Docker and docker-compose files are included for demonstration purposes.

Due to environment-specific limitations (memory and runtime differences),
the Docker setup may require additional tuning and might not run
out-of-the-box on all machines.

The recommended way to run the project is locally.

---
