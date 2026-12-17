# AI usage log

## 16 December 2026: frontend redesign (Claude Code)

- **Asked for:** a dashboard modelled on a reference screenshot of an HR product, split into components, with the missing screens added.
- **Accepted:** the sidebar and card-grid layout; request lists, team workload, account and not-found screens.
- **Changed from the reference:** kept the existing teal instead of purple, used flat tints instead of gradients, and replaced HR panels (calendar, meetings, notes) with panels backed by service request data.
- **Rejected from the existing code:** the role dropdown on registration, which let anyone ask to be an administrator. The API must still enforce this.
- **Checked by:** `npm run build`, and screenshots of the demo mode in headless Edge at desktop width (dashboard also at 375px). No automated tests yet, and nothing has been run against a real API.

## 16 December 2026: feedback and motion (Claude Code)

- **Added:** sign-out and send-request confirmations, toasts for welcome and send results, a password reset flow (frontend only) and Framer Motion transitions.
- **Dependencies:** `@radix-ui/react-alert-dialog` and `sonner`, chosen over hand-written focus trapping and toast timing.
- **Changed:** motion is limited to responses to an action or data appearing, and respects reduced motion.
- **Checked by:** `npm run build` and scripted clicks in headless Edge. Send success and failure used a mocked API.

## 16 December 2026: backend authentication (Claude Code)

- **Asked for:** auth endpoints following the structure of an earlier project of mine.
- **Accepted:** its folder layout, JWT with refresh tokens, permission policies and response envelope.
- **Changed:** hashed the refresh token, shortened access tokens from days to minutes, stopped returning exception messages, moved secrets to development settings.
- **Rejected:** an earlier AI proposal to use cookie authentication instead.
- **Checked by:** 7 integration tests against PostgreSQL, and requests to the running containers.

## 17 December 2026: service requests, history and dashboard (Claude Code)

- **Asked for:** the request, history and dashboard endpoints, with a repository folder in each feature.
- **Accepted:** status rules and history writing in the `ServiceRequest` entity; ownership filtered in the query; `xmin` concurrency check.
- **Trade-off:** the Auth repository is a thin wrapper over ASP.NET Identity. It keeps features consistent at the cost of an extra layer.
- **Checked by:** 19 integration tests against PostgreSQL.
