# IdealChat — Product

## What
REST API for a real-time chat platform. Supports direct messages, group conversations, and AI-assisted chats. Messages support replies, edits, and soft-deletes.

## Who
Backend for any chat client (web, mobile, desktop). Consumed by frontend teams building chat UIs.

## Why
Reference implementation of an ASP.NET Core Web API demonstrating best practices: proper exception handling (IExceptionHandler + ProblemDetails), structured logging (Serilog + correlation IDs), EF Core with PostgreSQL, and clean service-layer architecture.

## Core Features
- User management (CRUD + online status tracking)
- Conversations (Direct/Group/AI-Assisted) with participant management
- Messages with reply chains, editing, and soft-delete
- Unread message counts per conversation per user
- Mark-as-read tracking
