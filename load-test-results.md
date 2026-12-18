# Load test results

Run on 17 December 2026 with k6 v2.4.0.

**All 100,000 requests succeeded, but the response time target was not met:** 95% finished within 766 ms against a target of 500 ms.

## Setup

| | |
|---|---|
| Script | [load-test.js](load-test.js) |
| Environment | One API and one PostgreSQL 17 database in Docker, on a development laptop that also ran k6 |
| API mode | Development |
| Virtual users | 100, sending requests without pauses |
| Accounts | 50 customers, with a new empty database |
| Traffic mix | 60% list own requests, 30% dashboard summary, 10% create a request |
| Rate limits | Raised for this run by [docker-compose.load.yml](docker-compose.load.yml), because all traffic came from one machine |

## Thresholds

| Threshold | Target | Result | Outcome |
|---|---|---|---|
| Failed requests (`http_req_failed`) | under 1% | 0.00% | Passed |
| 95th percentile response time (`http_req_duration`) | under 500 ms | 766 ms | **Failed** |

## Results

| Measure | Value |
|---|---|
| Iterations completed | 100,000 of 100,000 |
| HTTP requests, including 100 to create and sign in the accounts | 100,100 |
| Duration of the request phase | 6 min 6 s |
| Throughput | about 260 requests per second |
| Successful status checks | 100,000 of 100,000 |
| Data received / sent | 475 MB / 91 MB |

| Response time | Value |
|---|---|
| Fastest | 58 ms |
| Median | 311 ms |
| Average | 366 ms |
| 90th percentile | 614 ms |
| 95th percentile | 766 ms |
| Slowest | 3.89 s |

## What this does and does not show

It shows that one API instance handled 100,000 requests from 100 concurrent users without errors. It does not show how the system would cope with 100,000 users: the run used one machine, 50 accounts and a database that started empty.

## Not yet investigated

The cause of the slow responses has not been measured. Next steps would be:

1. Break response times down by request type, to find the slowest one.
2. Run again with the API in Production mode, which logs less.
3. Run k6 on a separate machine from the API and database.

See [Scalability](README.md#scalability) for the changes planned for larger loads.

## Run it again

Follow [Load testing](README.md#load-testing) in the README.
