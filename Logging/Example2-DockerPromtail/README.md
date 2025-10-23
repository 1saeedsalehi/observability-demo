# Example 2: Docker-based Log Collection with Promtail

This example demonstrates a .NET console application running in Docker, with Promtail collecting logs from the container's stdout and sending them to Loki.

## Architecture

```
.NET App (stdout) --> Promtail --> Loki --> Grafana
```

The application logs to standard output (console), Promtail collects these logs from Docker, and sends them to Loki for aggregation and querying through Grafana.

## Prerequisites

- Docker and Docker Compose
- .NET SDK 8.0 or later (only if you want to run locally without Docker)

## Setup Instructions

### Step 1: Build and Start All Services

```bash
cd Example2-DockerPromtail
docker-compose up --build
```

This will:
1. Build the .NET application Docker image
2. Start all services:
   - **Loki** on `http://localhost:3100` (log aggregation)
   - **Grafana** on `http://localhost:3000` (visualization)
   - **Promtail** (log collector, no exposed ports)
   - **.NET App** (your application, logging to stdout)

### Step 2: Verify Services

Wait about 10-15 seconds for all services to start, then verify:

```bash
# Check all containers are running
docker-compose ps

# Check Loki is ready
curl http://localhost:3100/ready

# Check Grafana is ready
curl http://localhost:3000/api/health

# View .NET application logs
docker-compose logs -f dotnet-app
```

## View Logs in Grafana

1. Open your browser and navigate to `http://localhost:3000`
2. Login with:
   - **Username**: `admin`
   - **Password**: `admin`
3. Go to **Explore** (compass icon in the left sidebar)
4. Select **Loki** as the data source
5. Use LogQL queries to filter logs

### Sample LogQL Queries

```logql
# All logs from the Docker application
{app="docker-log-app"}

# All logs from a specific container
{container="example2-dockerpromtail-dotnet-app-1"}

# Filter by log level (using JSON parsing)
{app="docker-log-app"} | json | Level="Error"

# Multiple log levels
{app="docker-log-app"} | json | Level=~"Warning|Error"

# Search for specific text
{app="docker-log-app"} |= "Health check"

# Rate of logs per minute
rate({app="docker-log-app"}[1m])
```

### Promtail Configuration

Promtail is configured to:
- Monitor Docker containers using Docker socket
- Only collect logs from containers with `logging=promtail` label
- Extract container metadata (name, ID, custom labels)
- Forward logs to Loki

### Docker Labels

The .NET application container uses labels for identification:
- `logging=promtail`: Enables log collection by Promtail
- `app=docker-log-app`: Application identifier
- `env=docker`: Environment identifier

## Running in Different Modes

### Run All Services

```bash
docker-compose up --build
```

## Advantages of This Approach

1. **Decoupled**: Application doesn't need to know about Loki
2. **Scalable**: Easy to add more applications
3. **Centralized**: Single Promtail instance can collect from multiple containers
4. **Standard**: Uses Docker's standard logging mechanism (stdout)
5. **Production-ready**: This pattern is commonly used in production environments


## Extending This Example

### Add More Applications

Add another service to `docker-compose.yml` with the `logging=promtail` label:

```yaml
another-app:
  image: your-app:latest
  labels:
    logging: "promtail"
    app: "another-app"
    env: "docker"
  networks:
    - loki
```

### Custom Log Parsing

Modify `promtail-config.yml` to add pipeline stages for custom parsing:

```yaml
scrape_configs:
  - job_name: docker
    pipeline_stages:
      - json:
          expressions:
            level: Level
            message: MessageTemplate
      - labels:
          level:
```

## Notes

- The .NET application runs continuously (infinite loop) for demonstration
- Promtail requires access to Docker socket to discover containers
- JSON-formatted logs are easier to parse and query in Loki
- This setup uses local filesystem storage for simplicity

