# Bonus Engine Microservice

## Project Overview

This is a .NET 8.0 microservice acting as a port/adapter between third-party integrations and our internal Wallet microservice. It follows a clean architecture approach with a focus on:

- Processing bonus-related transactions and calculations
- Handling communication protocols between external systems and our internal services
- Implementing robust error handling and retries with Polly
- Using Kafka for event-driven communication
- Maintaining state in Redis cache

## Technical Stack

- .NET 8.0 with ASP.NET Core
- Kafka for message streaming (using KafkaFlow)
- Redis for distributed caching
- AWS services integration
- Serilog for structured logging
- Swagger for API documentation
- Correlation IDs for request tracking

## Architecture Patterns

- Port/Adapter pattern to isolate external systems
- Clean Architecture with separation of concerns
- Event-driven architecture using Kafka
- Circuit breaker and retry patterns with Polly

## Coding Standards

- Use nullable reference types for better null safety
- Implement proper exception handling with specific exception types
- Follow RESTful API design principles
- Document APIs with XML comments and Swagger annotations
- Ensure all external communications are resilient with retry logic
- Use dependency injection for all services
- Maintain consistent logging patterns with correlation IDs

## Specific Assistance Needs

- Implementation of adapter interfaces for third-party systems
- Designing robust message processing pipelines
- Creating efficient Redis caching strategies
- Implementing proper error handling for external service calls
- Setting up Kafka producers and consumers
- Writing clean, testable code with proper separation of concerns
- Handling distributed transactions across microservices

## When Coding

- Consider transaction boundaries and consistency
- Implement proper validation for incoming requests
- Handle idempotency for message processing
- Add appropriate logging for troubleshooting
- Design for scalability and performance
- Consider security implications in all integrations

## Key Architecture Components

- Controllers: API endpoints for external systems
- Services: Core business logic implementation
- Adapters: Integration with third-party systems
- Models: Data structures and DTOs
- Kafka Handlers: Message processing logic
- Redis Repositories: Caching layer implementations
