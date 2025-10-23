# Example 1: Direct Log Push to Loki

This example demonstrates a .NET console application that pushes logs directly to Loki using Serilog.Sinks.Loki.
This example sends logs over HTTP which is simple but may not be suitable for high-volume production scenarios

## Architecture

```
.NET App (Serilog) --> Loki --> Grafana
```

The application uses Serilog with the Loki HTTP sink to send logs directly to a local Loki instance.

## Prerequisites

- .NET SDK 8.0 or later
- Docker and Docker Compose

## Setup Instructions

### Step 1: Start Loki and Grafana

```bash
cd Example1-DirectPush
docker-compose up -d
```

This will start:
- **Loki** on `http://localhost:3100` (log aggregation system)
- **Grafana** on `http://localhost:3000` (visualization dashboard)

### Step 2: Verify Services

Wait about 10 seconds for services to start, then verify:

```bash
# Check Loki is ready
curl http://localhost:3100/ready

# Check Grafana is ready
curl http://localhost:3000/api/health
```

### Step 3: Run the .NET Application

```bash
cd DirectLogPushApp
dotnet run
```

The application will:
- Generate various log levels (Debug, Information, Warning, Error)
- Send logs to both Console and Loki
- Run for about 20 seconds with logs every second

## View Logs in Grafana

1. Open your browser and navigate to `http://localhost:3000`
2. Login with:
   - **Username**: `admin`
   - **Password**: `admin`
3. Go to **Explore** (compass icon in the left sidebar)
4. Select **Loki** as the data source
5. Use LogQL queries to filter logs:

### Sample LogQL Queries

```logql
# All logs from the application
{app="direct-push-app"}

# Only error logs
{app="direct-push-app"} |= "Error"

# Warning and above
{app="direct-push-app"} | json | level =~ "Warning|Error|Fatal"

# Logs with specific counter value
{app="direct-push-app"} |= "#5"
```

### Loki Labels

Labels are used to index and query logs:
- `app`: Application identifier
- `env`: Environment (development, production, etc.)


