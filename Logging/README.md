# .NET Observability Examples with Loki and Grafana

This repository contains two comprehensive examples demonstrating how to integrate Loki and Grafana with .NET applications for centralized logging and observability.

## Overview

**Loki** is a horizontally-scalable, highly-available log aggregation system inspired by Prometheus. **Grafana** provides visualization and querying capabilities for your logs.

## Examples

### [Example 1: Direct Log Push](./Example1-DirectPush)

A .NET console application that pushes logs directly to Loki using Serilog.Sinks.Loki.

**Architecture:**
```
.NET App (Serilog) --> Loki --> Grafana
```

**Best for:**
- Simple applications
- Development and testing
- Low to medium volume logging
- Quick prototyping

**Pros:**
- Simple setup
- No additional components
- Direct integration

**Cons:**
- Couples application to Loki
- Application responsible for retries
- May impact performance under high load

[View Example 1 →](./Example1-DirectPush)

---

### [Example 2: Docker-based Log Collection with Promtail](./Example2-DockerPromtail)

A .NET application running in Docker with Promtail collecting logs from stdout and sending them to Loki.

**Architecture:**
```
.NET App (stdout) --> Promtail --> Loki --> Grafana
```

**Best for:**
- Production environments
- Microservices architectures
- Multiple applications
- Docker/Kubernetes deployments

**Pros:**
- Decoupled from logging infrastructure
- Centralized log collection
- Production-ready pattern
- Easy to scale

**Cons:**
- More complex setup
- Additional component (Promtail)

[View Example 2 →](./Example2-DockerPromtail)

