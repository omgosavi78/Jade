Quick analysis of your uploaded project (so Cursor can skip re-inspecting noisy details)

Repo root: InfoSphere_Knowlegde_base-main/

Backend: backend/InfoSphere.API/

Already present: .NET 9 Web API project with Program.cs, appsettings.json and some EF-related binaries in bin/Debug/net9.0/. (Backend exists but may be incomplete or local-dev: Cursor must read Program.cs, appsettings.*.json and the .http sample file.)

Frontends:

frontend-admin/

Vite-based app (package.json lists preact + react-router-dom + Bootstrap)

src/ contains app.jsx, main.jsx, pages: Dashboard.jsx, Policies.jsx, Users.jsx, FAQs.jsx, Contributions.jsx, Login.jsx etc.

Current login is simulated (calls onLogin()), UI is client-only — no backend calls yet.

frontend-employee/

Vite-based React app (React 19), src/App.jsx and pages Home, Category, Faq, Contribute, Login, Register.

Login is simulated; app works offline with static behavior.

Both frontends are functional UIs but do not currently call real APIs or persist auth tokens.

Database: you repeated the MySQL schema (employees, admins, categories, policies, faqs, contributions, employee_activity) — Cursor should use this schema as canonical DB layout.

Key constraints & safety requirements (these should be enforced by Cursor)

Never remove or overwrite working files without a backup. Any file that Cursor will modify must be copied to .cursor_backups/<timestamp>/relative/path.

Feature-flag the backend integration. Add a single environment flag VITE_USE_BACKEND=true|false (default false) — Cursor must implement API integration behind this flag so the original UI continues working if the flag is false.

Do not change UI layout or CSS unless a backend-driven change is necessary. Keep the look/feel identical by default.

All API changes must be non-destructive. Add new endpoints in the backend if needed, but avoid altering existing endpoints that might already be used.

Add automated sanity tests (small HTTP tests or scripts) that prove the login + fetch-policies flows work end-to-end in dev.

Add clear README steps and a rollback path. Cursor must append a README_CURSOR_INSTRUCTIONS.md that explains what changed and how to revert using the backups.

Cursor prompt — paste this into Cursor (one prompt)

You are an expert full-stack engineer working inside a repo. Follow these instructions exactly. Do not perform destructive edits without first creating backups. The project structure and canonical DB schema are included below. Your responsibilities:

Analyze the repo first (both frontends and existing backend). Build a short report of:

Files that implement login/auth flows currently.

Pages/components that will need API calls to load policies, faqs, categories, contributions, and users.

Any pre-existing API call code (axios, fetch, env variables) and port information in appsettings.Development.json / .env files.

Any mismatches in expected data shapes compared to the DB schema.

Create a safe integration plan with these constraints:

Add VITE_USE_BACKEND env flag (default false) to both frontends to allow toggling server integration without changing UI behavior.

Before any file change, copy the file to .cursor_backups/<ISO8601_timestamp>/<relative_path> and commit the backup as a new file in the repo (so a human can revert).

Use axios as the single HTTP client for both frontends. If axios is not present, install it and list commands run.

Implement a single lightweight api/client.js (or ts) module in each frontend that:

Reads base URL from VITE_API_BASE_URL.

Attaches Authorization: Bearer <token> when token present.

Exposes loginAdmin, loginEmployee, getCategories, getPolicies, getPolicy, searchPolicies, getFaqs, submitContribution, getContributions etc. (minimal set to support current UI pages).

Respects VITE_USE_BACKEND: when false the module should fallback to the current UI behavior (simulate responses using the same shapes the UI expects). When true it calls real endpoints.

Do not change UI markup unless necessary — prefer injecting API data into existing props/state variables.

Backend-first checks

Open backend/InfoSphere.API/Program.cs and appsettings.Development.json.

Ensure there is a ConnectionStrings:Default entry that points to MySQL infosphere (provided schema). If missing, create a sample appsettings.Development.json.sample with the correct connection string (placeholder password).

If the backend is missing auth endpoints, create AuthController endpoints:

POST /api/auth/admin/login { email, password } -> issues JWT for admin with type=admin claim and role claim.

POST /api/auth/employee/login { email, password } -> issues JWT for employee with type=employee claim.

Add minimal DTOs for login responses: { token, user: { id, email, full_name, type } }.

Add a GET /api/categories, GET /api/policies?categoryId=&q=, GET /api/policies/{id}, GET /api/faqs, POST /api/contributions endpoints if not present.

Do not alter database schema; the backend must map to the MySQL schema you were given.

Frontends: Safe integration edits

For each frontend (admin & employee):

Create .env example file: .env.example containing:

VITE_API_BASE_URL=http://localhost:5000
VITE_USE_BACKEND=false


Add src/api/client.js implementing the axios wrapper and the VITE_USE_BACKEND toggle. The module must export json-mock fallbacks when toggle is false.

Replace network-simulating login code in Login.jsx (both apps) to call api.client.loginAdmin or loginEmployee respectively. But only enable actual network when VITE_USE_BACKEND=true. On false, keep the exact redirect & onLogin behavior so UX unchanged.

Update pages that show policies, faqs, contributions to use the new client methods. Use a simple loader state. Keep current markup; only replace the static arrays with API data (or with mocked arrays when feature-flag disabled).

Add axios-interceptor to redirect to /login on 401.

Backups & Rollback

For every modified file: create a backup copy under .cursor_backups/<timestamp>/... and create a backups_manifest.json listing original path → backup path.

Append README_CURSOR_INSTRUCTIONS.md describing:

What files were changed.

How to flip VITE_USE_BACKEND to true to test backend integration.

How to restore from backups if something breaks.

Testing & verification

Add two simple scripts under backend/InfoSphere.API/:

DevSmokeTest.http or a small console app that:

Seeds admin password (if admins table has bcrypt placeholder).

Calls POST /api/auth/admin/login and prints JWT.

Calls GET /api/categories with token and prints response.

Alternatively add a README curl snippet that demonstrates the flow.

In both frontends, add a small tests/sanity.test.js that runs a smoke integration (node script using axios) which asserts login -> list categories -> list policies returns 200 when VITE_USE_BACKEND=true. Keep this optional and documented.

Non-destructive refactors & docs

Do not upgrade any major runtime (e.g., React version) unless necessary.

If you must change any package.json (e.g., add axios), add package.json.changes.md explaining exactly what npm install commands to run.

Add CHANGELOG_CURSOR.md summarizing each edit in plain language.

Acceptance criteria (automatable)

After your edits, when VITE_USE_BACKEND=false, both frontends must behave exactly as before (login simulated, UI navigation unchanged).

When VITE_USE_BACKEND=true and InfoSphere backend is running and connected to the provided MySQL schema, the login flows should call real POST /api/auth/... and protected endpoints should succeed with JWT auth.

Backups exist for every modified file and there is a clear rollback procedure in README_CURSOR_INSTRUCTIONS.md.

Files & DB schema to use (paste into Cursor)

Include the exact MySQL schema (the user-provided schema) — paste it into Cursor so it can reference while creating DTOs and API endpoints.

(Use the schema you were supplied — infosphere DB with employees, admins, categories, policies, faqs, contributions, employee_activity tables. Keep column names exactly as they are.)

Developer note to Cursor (do not change)

If anything is ambiguous about a data shape, prefer to read the frontend component prop shape and match that shape in your backend DTOs. If the frontend expects policy.title and policy.summary, ensure the API returns those exact properties.

If a component uses policy.policy_url open-in-new-tab behavior, keep that exact field name.

When implementing JWT, ensure tokens include:

sub = id

email

type = admin or employee

role claim for admins (values: super_admin, content_admin, reviewer)

also only use database like this 
-- Database
CREATE DATABASE IF NOT EXISTS infosphere CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE infosphere;

-- Employees
CREATE TABLE employees (
  employee_id        BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  email              VARCHAR(255) NOT NULL UNIQUE,
  password_hash      VARCHAR(255) NOT NULL,
  full_name          VARCHAR(200) NOT NULL,
  department         VARCHAR(100) NULL,
  is_active          TINYINT(1) NOT NULL DEFAULT 1,
  last_login_at      DATETIME NULL,
  last_active_at     DATETIME NULL,
  created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (employee_id),
  INDEX ix_employees_department (department),
  INDEX ix_employees_last_active_at (last_active_at)
) ENGINE=InnoDB;

-- Admins
CREATE TABLE admins (
  admin_id           BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  email              VARCHAR(255) NOT NULL UNIQUE,
  password_hash      VARCHAR(255) NOT NULL,
  full_name          VARCHAR(200) NOT NULL,
  role               ENUM('super_admin','content_admin','reviewer') NOT NULL DEFAULT 'reviewer',
  is_active          TINYINT(1) NOT NULL DEFAULT 1,
  last_login_at      DATETIME NULL,
  created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (admin_id)
) ENGINE=InnoDB;

-- Categories for policies
CREATE TABLE categories (
  category_id        BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  name               VARCHAR(150) NOT NULL,
  description        VARCHAR(500) NULL,
  is_active          TINYINT(1) NOT NULL DEFAULT 1,
  display_order      INT NOT NULL DEFAULT 0,
  created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (category_id),
  UNIQUE KEY uq_categories_name (name),
  INDEX ix_categories_active_order (is_active, display_order)
) ENGINE=InnoDB;

-- Policies: store URLs, not files
CREATE TABLE policies (
  policy_id          BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  title              VARCHAR(255) NOT NULL,
  category_id        BIGINT UNSIGNED NOT NULL,
  summary            TEXT NULL,
  policy_url         VARCHAR(1000) NOT NULL,
  version            VARCHAR(50) NULL,
  effective_date     DATE NULL,
  is_published       TINYINT(1) NOT NULL DEFAULT 0,
  created_by_admin   BIGINT UNSIGNED NULL,
  updated_by_admin   BIGINT UNSIGNED NULL,
  created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (policy_id),
  CONSTRAINT fk_policies_category
    FOREIGN KEY (category_id) REFERENCES categories(category_id)
    ON UPDATE CASCADE ON DELETE RESTRICT,
  CONSTRAINT fk_policies_created_by
    FOREIGN KEY (created_by_admin) REFERENCES admins(admin_id)
    ON UPDATE CASCADE ON DELETE SET NULL,
  CONSTRAINT fk_policies_updated_by
    FOREIGN KEY (updated_by_admin) REFERENCES admins(admin_id)
    ON UPDATE CASCADE ON DELETE SET NULL,
  INDEX ix_policies_category_published (category_id, is_published),
  FULLTEXT INDEX ft_policies_title_summary (title, summary)
) ENGINE=InnoDB;

-- FAQs
CREATE TABLE faqs (
  faq_id             BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  question           VARCHAR(500) NOT NULL,
  answer_html        TEXT NOT NULL,
  category_id        BIGINT UNSIGNED NULL,
  is_published       TINYINT(1) NOT NULL DEFAULT 0,
  created_by_admin   BIGINT UNSIGNED NULL,
  updated_by_admin   BIGINT UNSIGNED NULL,
  created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (faq_id),
  CONSTRAINT fk_faqs_category
    FOREIGN KEY (category_id) REFERENCES categories(category_id)
    ON UPDATE CASCADE ON DELETE SET NULL,
  CONSTRAINT fk_faqs_created_by
    FOREIGN KEY (created_by_admin) REFERENCES admins(admin_id)
    ON UPDATE CASCADE ON DELETE SET NULL,
  CONSTRAINT fk_faqs_updated_by
    FOREIGN KEY (updated_by_admin) REFERENCES admins(admin_id)
    ON UPDATE CASCADE ON DELETE SET NULL,
  INDEX ix_faqs_published (is_published, created_at),
  FULLTEXT INDEX ft_faqs_question_answer (question, answer_html)
) ENGINE=InnoDB;

-- Contributions (Suggestions) with admin review workflow
CREATE TABLE contributions (
  contribution_id    BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  employee_id        BIGINT UNSIGNED NOT NULL,
  title              VARCHAR(255) NOT NULL,
  description        TEXT NOT NULL,
  suggested_category_id BIGINT UNSIGNED NULL,
  suggested_policy_url  VARCHAR(1000) NULL,
  status             ENUM('pending','approved','rejected','in_review') NOT NULL DEFAULT 'pending',
  reviewed_by_admin  BIGINT UNSIGNED NULL,
  review_note        VARCHAR(1000) NULL,
  created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  reviewed_at        DATETIME NULL,
  PRIMARY KEY (contribution_id),
  CONSTRAINT fk_contrib_employee
    FOREIGN KEY (employee_id) REFERENCES employees(employee_id)
    ON UPDATE CASCADE ON DELETE CASCADE,
  CONSTRAINT fk_contrib_suggested_cat
    FOREIGN KEY (suggested_category_id) REFERENCES categories(category_id)
    ON UPDATE CASCADE ON DELETE SET NULL,
  CONSTRAINT fk_contrib_reviewed_by
    FOREIGN KEY (reviewed_by_admin) REFERENCES admins(admin_id)
    ON UPDATE CASCADE ON DELETE SET NULL,
  INDEX ix_contrib_status_time (status, updated_at),
  FULLTEXT INDEX ft_contrib_title_desc (title, description)
) ENGINE=InnoDB;

-- Optional: Employee activity to compute active users
CREATE TABLE employee_activity (
  activity_id        BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  employee_id        BIGINT UNSIGNED NOT NULL,
  activity_type      ENUM('login','view_policy','search','submit_contribution') NOT NULL,
  activity_meta      JSON NULL,
  occurred_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (activity_id),
  INDEX ix_emp_activity_employee_time (employee_id, occurred_at),
  CONSTRAINT fk_emp_activity_employee
    FOREIGN KEY (employee_id) REFERENCES employees(employee_id)
    ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB;

-- Seed minimal data (optional)
INSERT INTO categories (name, description, display_order) VALUES
  ('HR','Human Resources',1),
  ('IT','Information Technology',2),
  ('Finance','Financial policies',3),
  ('Operations','Operational procedures',4),
  ('Compliance','Legal & compliance',5);

-- Example admin for local testing (password hash placeholder)
INSERT INTO admins (email, password_hash, full_name, role) VALUES
  ('admin@company.com', '$2b$12$replace_with_bcrypt_hash', 'Admin User', 'super_admin');
  
  

 show tables;
 select *from policies;