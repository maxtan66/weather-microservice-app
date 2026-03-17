# BFF System Design – Insurance Platform

**Architecture Design for the Backend-for-Frontend (BFF)** integrating the **Quotation** and **Payment** microservices, supporting both **Customer** and **Agent** portals.

---

## Overview

The BFF acts as:

- **Entry Point / Proxy** – receives requests from frontend portals, authenticates users
- **API Gateway / Router** – routes requests to the appropriate microservices
- **Orchestrator** – aggregates data from multiple microservices and applies portal-specific logic

The goal is to **simplify frontend integration**, **centralize portal-specific business logic**, and **enforce security consistently**.

---

## Assumptions

- **Quotation Microservice Endpoints:**
    - `GET /quotations` – list available quotes
    - `POST /quotations` – create a new quote
- **Payment Microservice Endpoints:**
    - `POST /payments` – process payment transactions
- **Customer Portal:** allows users to purchase policies directly
- **Agent Portal:** allows agents to purchase policies on behalf of customers

---

## Architecture Diagram
![BFF_Architecture_Design.png](assets/BFF_Architecture_Design.png)
> The BFF layer is shown in detail in the diagram, with internal responsibilities including Proxy, API Gateway, Orchestrator, Portal Logic, Caching, and Observability.

---

## BFF Responsibilities

1. **Entry Point / Reverse Proxy**
  - Receives all requests from portals
  - Validates JWT authentication and rejects unauthorized requests
  - Handles SSL/TLS termination (optional)

2. **API Gateway / Router**
  - Routes requests to the correct microservice
  - Enforces rate limiting and throttling
  - Performs input validation

3. **Orchestrator / Aggregation**
  - Calls Quotation and Payment microservices
  - Combines responses into a single aggregated response
  - Handles retries, idempotency, and partial failures

4. **Portal-specific Logic**
  - Applies differences between **Customer vs Agent portal flows**
  - Formats responses specifically for each portal

5. **Caching / Observability**
  - Short-term caching of frequently requested quotes
  - Metrics collection: latency, throughput, error rates
  - Centralized logging and distributed tracing

6. **Security & Compliance**
  - Encrypts PII at rest (AES-256) and in transit (TLS)
  - Tokenizes payment data for PCI compliance
  - Maintains audit logs for sensitive operations
  - Ensures data privacy and regulatory compliance
---

## Data Consistency & Integrity

- **Idempotent payments:** prevents duplicate transactions
- **Failure handling:** orchestrator retries failed requests, manages partial failures
- **PII-compliant:** sensitive user data encrypted at rest (AES-256) and in transit (TLS)
- **Validation:** inputs validated before processing

---

## Security Strategy

- JWT authentication and role-based authorization
- TLS 1.2+ for in-transit data
- Tokenization for payment information (PCI-compliant)
- Audit logging for sensitive operations

---

## Observability Strategy

- Distributed tracing using correlation IDs
- Metrics for latency, error rate, throughput
- Centralized logging with PII redaction
- Proactive alerts for slow responses, errors, or rate-limit breaches

---

## Deployment & Scalability

- **Containerized** with Docker
- Deployable on **Kubernetes**, **AWS ECS**, or **Elastic Beanstalk**
- **Horizontal scaling:** stateless BFF allows multiple instances behind a load balancer
- **Blue/Green or Canary Deployment** for safe production release
- **CI/CD pipelines:** automated testing, security scans, and deployment

---

## Recommendations

- Keep frontend logic minimal; let BFF handle portal orchestration
- Version APIs to support future enhancements
- Monitor BFF performance to detect bottlenecks
- Centralize security logic in BFF for consistency

---
