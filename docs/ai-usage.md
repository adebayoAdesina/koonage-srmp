# AI usage

## Summary

**Tools used:** Claude Code.

**How I used it:** to plan the architecture, generate and revise the frontend and backend, write tests and documentation, and check screens in a browser. I set the requirements and direction, including the stack, the folder structure (taken from an earlier project of mine) and which features to build.

**Suggestions accepted, modified and rejected:**

- **Accepted:** keeping the status rules and history writing inside the `ServiceRequest` entity, and filtering by ownership in the database query.
- **Modified:** I asked for a password reset without an email step. The AI pointed out that anyone who knew an email address could then take over the account, so the direct path is enabled in development only.
- **Rejected:** a proposal to use cookie authentication. I kept JWT access tokens with rotating refresh tokens. The cost is that the browser holds them in `sessionStorage`, which scripts on the page can read.

**How the code was validated:** 23 integration tests against PostgreSQL, a type-checked production build, and browser runs of the main flows as a customer and an administrator. I also reviewed the running app and sent back what was wrong, such as missing dashboard figures, a welcome message that reappeared on reload and test accounts left in the database. The frontend has no automated tests.

The rest of this file is the log by date.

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

## 17 December 2026: sign-in and registration connected (Claude Code)

- **Added:** login, account creation and sign-out against the API, with tokens in `sessionStorage` and one automatic refresh after a 401.
- **Trade-off:** `sessionStorage` survives a reload, but scripts on the page can read it. An httpOnly cookie would avoid that and needs CSRF protection.
- **Changed:** request screens report that they are not connected, instead of failing on the new response shape.
- **Checked by:** `npm run build` and a headless browser against the running API. The frontend has no automated tests.

## 17 December 2026: request screens and dashboard connected (Claude Code)

- **Asked for:** separate list endpoints per role, the frontend connected to them, and the dashboard figures the screens need.
- **Added:** `/requests/mine`, a fuller dashboard summary, and `open` and `unassigned` filters.
- **Trade-off:** the screens load every page of requests and filter in the browser. This is simple, but will not scale to thousands of requests.
- **Checked by:** 21 integration tests, `npm run build`, and a headless browser as a customer and an administrator.

## 17 December 2026: team page and request changes (Claude Code)

- **Added:** `GET /users/team`, and create, assign and status changes from the UI.
- **Changed:** the free-text assignee became a list of administrators, and the status list only offers moves the API allows.
- **Checked by:** 22 integration tests, `npm run build`, and a headless browser running a request from submitted to resolved.

## 17 December 2026: password reset on one page (Claude Code)

- **Asked for:** enter an email, then choose a new password straight away, with a live list of password rules.
- **Risk raised:** resetting without proving ownership lets anyone who knows an email take over the account.
- **Decision:** the direct path is behind `ClientSettings:AllowPasswordResetWithoutEmail`, on only in `appsettings.Development.json`. Elsewhere the emailed link is used.
- **Checked by:** 23 integration tests, `npm run build`, and a headless browser against a throwaway database.

## 17 December 2026: demo mode removed (Claude Code)

- **Asked for:** remove the demo sign-in shortcuts now that sign-in and account creation work.
- **Changed:** the two buttons, the demo branches behind them and the sample data file are gone, so the app always uses the API.
- **Checked by:** a type check with unused-code checks, `npm run build`, and a headless browser running a request from creation to assignment on a throwaway database.
