// Sends 100,000 requests as signed-in customers. It creates accounts and requests, so run it only
// against the throwaway stack described under "Load testing" in README.md.
import http from 'k6/http'
import { check, fail } from 'k6'

const BASE_URL = __ENV.BASE_URL || 'http://localhost:8180'
const API = `${BASE_URL}/api/v1`
const TOTAL = Number(__ENV.TOTAL || 100000)
const VUS = Number(__ENV.VUS || 100)
const CUSTOMERS = 50
const PASSWORD = 'Load#Test123'

export const options = {
  scenarios: {
    customers: {
      executor: 'shared-iterations',
      vus: VUS,
      iterations: TOTAL,
      // access tokens last 15 minutes and this script does not refresh them
      maxDuration: '14m',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<500'],
  },
}

const json = { 'Content-Type': 'application/json' }

export function setup() {
  const run = Date.now()
  const tokens = []

  for (let i = 0; i < CUSTOMERS; i++) {
    const email = `load-${run}-${i}@example.com`
    const account = { fullName: 'Load Test', email, password: PASSWORD, confirmPassword: PASSWORD }
    http.post(`${API}/auth/register`, JSON.stringify(account), { headers: json })

    const login = http.post(`${API}/auth/login`, JSON.stringify({ email, password: PASSWORD }), { headers: json })
    if (login.status !== 200) fail(`Sign in failed with ${login.status}: ${login.body}`)
    tokens.push(login.json('data.accessToken'))
  }

  return { tokens }
}

export default function ({ tokens }) {
  const headers = { ...json, Authorization: `Bearer ${tokens[__VU % tokens.length]}` }
  const roll = Math.random()

  // mostly reading, as real customers would
  let response
  if (roll < 0.6) {
    response = http.get(`${API}/requests/mine?page=1&per_page=20`, { headers, tags: { name: 'list' } })
  } else if (roll < 0.9) {
    response = http.get(`${API}/dashboard/summary`, { headers, tags: { name: 'dashboard' } })
  } else {
    const request = { title: 'Load test request', description: 'Created by k6.', category: 'ItSupport', priority: 'Medium' }
    response = http.post(`${API}/requests`, JSON.stringify(request), { headers, tags: { name: 'create' } })
  }

  check(response, { 'status is 2xx': (r) => r.status >= 200 && r.status < 300 })
}
