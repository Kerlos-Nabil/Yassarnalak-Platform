# يسرنا لك · Yassarnalak Platform
## REST API Specification
**Complete endpoint catalog and backend integration contract**

Compatible with the .NET 10 Clean Architecture backend and the React + Vite frontend.

| ENDPOINTS | DOMAINS | BASE URL | AUTH | VERSION |
|---|---|---|---|---|
| **88** | **16** | `http://localhost:5176/api` | JWT Bearer | 1.1 · November 2026 |

> **Status of this document.** Endpoint names are the contract the team agrees on. Anything marked **(proposed)** is not yet in the team README, or differs from it, and needs a team decision (see section 6). Every endpoint carries a **Task** reference to the team task plan (T1.1, T2.3, ...).

---

## Contents

1. [Architecture & Protocol Standards](#1-architecture--protocol-standards)
2. [Summary Endpoint Matrix](#2-summary-endpoint-matrix)
3. [Detailed Endpoint Specifications](#3-detailed-endpoint-specifications)
4. [Database Entities & Schemas](#4-database-entities--schemas)
5. [Backend Project Structure](#5-backend-project-structure)
6. [Open Decisions & Assumptions](#6-open-decisions--assumptions)

---

## 1. Architecture & Protocol Standards

This document specifies the REST API contract that connects the Yassarnalak frontend (currently a localStorage prototype in `AuthContext.tsx` and `store/platform.ts`) with the ASP.NET Core backend.

### 1.1 Base URL Configuration

| Setting | Value |
|---|---|
| Default base URL (HTTP) | `http://localhost:5176/api` |
| Default base URL (HTTPS) | `https://localhost:7216/api` |
| Swagger UI | `http://localhost:5176/swagger` |
| Frontend config (proposed) | `frontend/src/config/api.ts`, reading `import.meta.env.VITE_API_URL` |

Every route in this document is relative to the base URL. Route prefix: `[Route("api/[controller]")]`.

### 1.2 Request Headers

The frontend API client (proposed: `frontend/src/services/apiClient.ts`) sends on every request:

```http
Content-Type: application/json
Accept: application/json
Accept-Language: ar
Authorization: Bearer <jwt_access_token>
```

File upload endpoints use `multipart/form-data` instead of JSON.

### 1.3 Response Format

All responses use the **enveloped format**. Controllers return `ApiResponse<T>` (`Application/Common/Models/ApiResponse.cs`).

```json
{
  "success": true,
  "data": { },
  "message": null
}
```

List endpoints that support paging return `PagedResult<T>` inside `data`:

```json
{
  "success": true,
  "data": {
    "items": [ ],
    "page": 1,
    "pageSize": 12,
    "totalCount": 48,
    "totalPages": 4
  }
}
```

### 1.4 Standard Error Response

```json
{
  "success": false,
  "message": "Human-readable explanation of what went wrong (Arabic or English by Accept-Language).",
  "errors": {
    "email": ["Email is already registered."],
    "password": ["Password must contain at least 8 characters."]
  }
}
```

`errors` is only present for validation failures (400). All exceptions are mapped by `GlobalExceptionMiddleware`; handlers must never return a raw 500 for a business-rule failure.

| Status | Meaning | Typical domain exception |
|---|---|---|
| 400 | Validation failed or invalid business input | `ValidationException` |
| 401 | Missing, expired or invalid token | none (authentication layer) |
| 403 | Authenticated but not allowed (wrong role, not linked, not verified) | `ForbiddenException` |
| 404 | Resource does not exist **or** the caller must not know it exists (other family's child) | `NotFoundException` |
| 409 | Conflict (duplicate email, duplicate link, slot already booked, duplicate review) | `ConflictException` |
| 429 | Too many requests (login lockout, community spam) | rate limiter |
| 500 | Unhandled error | any other exception |

### 1.5 CORS Requirements

```text
Access-Control-Allow-Origin:  http://localhost:5173, http://127.0.0.1:5173   (Vite dev server; configurable)
Access-Control-Allow-Headers: Content-Type, Authorization, Accept, Accept-Language
Access-Control-Allow-Methods: GET, POST, PUT, PATCH, DELETE, OPTIONS
```

Never use `*` together with credentials. Allowed origins come from configuration (`Cors:AllowedOrigins`), not code.

### 1.6 Authentication, Roles and Policies

Login returns a short-lived JWT access token (15 minutes) and a refresh token. The token carries `sub` (user id), `role`, and for children `childId`. **Verification status and `IsActive` are read from the database on each request**, never trusted from the token alone. Refresh tokens are rotated on use, stored hashed, and revocable. Apply login rate limiting and return 429 with the standard error envelope when limited.

| Role | Description | Registration |
|---|---|---|
| `parent` | Parent or guardian, active immediately | self-register |
| `doctor` | Medical professional, starts as `pending` | self-register + documents |
| `specialist` | Follow-up specialist, starts as `pending` | self-register + documents |
| `child` | Child account created by the parent, username + PIN | created by parent |
| `admin` | Platform administrator | seeded from configuration only (T1.4) |

| Policy | Rule |
|---|---|
| `ParentOnly` | role = parent |
| `ChildOnly` | role = child |
| `SpecialistOnly` | role = specialist **and** verification = approved |
| `DoctorOnly` | role = doctor **and** verification = approved |
| `VerifiedProfessional` | doctor or specialist with verification = approved |
| `AdminOnly` | role = admin |

### 1.7 Conventions

| Topic | Convention |
|---|---|
| JSON naming | `camelCase` |
| IDs | opaque strings (GUID). Never rely on their format in the frontend |
| Dates and times | ISO 8601 in **UTC** (`2026-11-30T19:14:00Z`). Booking dates are `YYYY-MM-DD` in Egypt local time |
| Enums | lowercase strings, e.g. `out_for_delivery` style → `needs_attention`, `pending`, `approved` |
| Text | UTF-8, Arabic first. Never strip tashkeel from exercise text |
| Pagination | `?page=1&pageSize=12`, default 12, max 50 |
| Soft delete | children, exercises, reviews, content are soft-deleted (`IsActive` / `Archived` / `Hidden`) |
| Idempotency | submit answer, publish exercise and create booking are safe to retry (second call returns 409 or the existing result) |

### 1.8 Business Rules Enforced by the API

| # | Rule | Enforced by |
|---|---|---|
| 1 | The platform never diagnoses. Only a doctor records a diagnosis; all educational content carries a disclaimer | content + `Diagnosis` ownership |
| 2 | Only verified **specialists** create exercises (doctors cannot) | `SpecialistOnly` policy |
| 3 | Unverified professionals are hidden from the directory and cannot see any child | directory query filter + `VerifiedProfessional` |
| 4 | A professional sees a child only through an **active link** | `IChildAccessChecker.IsLinked` |
| 5 | A parent sees only their own children | `IChildAccessChecker.IsParentOf`, return 404 otherwise |
| 6 | Children cannot contact professionals, use the community, or call parent endpoints | `ChildOnly` / `ParentOnly` policies, 403 |
| 7 | Only a parent who is or was linked to a professional may review them (one review each) | `ReviewService` |
| 8 | Reported content goes to the admin moderation queue; every admin action is audited | `Report` + `IAuditLogger` |

---

## 2. Summary Endpoint Matrix

88 endpoints across 16 domains. **Access** values: `Public`, `Auth` (any logged-in user), `Parent`, `Child`, `Doctor`, `Specialist`, `Professional` (verified doctor or specialist), `Admin`.

| # | Domain | Method | Endpoint | Access | Task |
|---|---|---|---|---|---|
| 1 | Auth | POST | `/api/auth/register/parent` | Public | T1.1 |
| 2 | Auth | POST | `/api/auth/register/professional` | Public | T1.1 |
| 3 | Auth | POST | `/api/auth/login` | Public | T1.1 |
| 4 | Auth | POST | `/api/auth/child-login` | Public | T1.2 |
| 5 | Auth | POST | `/api/auth/refresh` | Public | T1.1 (proposed) |
| 6 | Auth | GET | `/api/auth/me` | Auth | T1.1 |
| 7 | Auth | POST | `/api/auth/logout` | Auth | T1.1 |
| 8 | Children | POST | `/api/children` | Parent | T2.1 |
| 9 | Children | GET | `/api/children` | Parent | T2.1 |
| 10 | Children | GET | `/api/children/{id}` | Parent / Professional (linked) | T2.1 |
| 11 | Children | PUT | `/api/children/{id}` | Parent | T2.1 |
| 12 | Children | DELETE | `/api/children/{id}` | Parent | T2.1 |
| 13 | Children | POST | `/api/children/{id}/reset-pin` | Parent | T1.2 / T2.1 |
| 14 | Professionals | GET | `/api/professionals` | Public | T2.2 |
| 15 | Professionals | GET | `/api/professionals/{id}` | Public | T2.2 |
| 16 | Professionals | PUT | `/api/professionals/me` | Professional | T2.2 |
| 17 | Professionals | GET | `/api/professionals/{id}/availability` | Public | T2.2 (proposed) |
| 18 | Links | POST | `/api/children/{childId}/links` | Parent | T2.3 |
| 19 | Links | GET | `/api/children/{childId}/links` | Parent | T2.3 |
| 20 | Links | DELETE | `/api/children/{childId}/links/{linkId}` | Parent | T2.3 |
| 21 | Links | GET | `/api/professionals/me/children` | Professional | T2.3 |
| 22 | Bookings | POST | `/api/bookings` | Parent | T2.7 (proposed) |
| 23 | Bookings | GET | `/api/bookings` | Parent / Doctor | T2.7 (proposed) |
| 24 | Bookings | PATCH | `/api/bookings/{id}/cancel` | Parent | T2.7 (proposed) |
| 25 | Bookings | POST | `/api/bookings/{id}/diagnosis` | Doctor | T2.7 (proposed) |
| 26 | Bookings | GET | `/api/children/{childId}/diagnoses` | Parent / Professional (linked) | T2.7 (proposed) |
| 27 | Admin | GET | `/api/admin/professionals` | Admin | T1.3 |
| 28 | Admin | POST | `/api/admin/professionals/{id}/approve` | Admin | T1.3 |
| 29 | Admin | POST | `/api/admin/professionals/{id}/reject` | Admin | T1.3 |
| 30 | Admin | GET | `/api/admin/users` | Admin | T1.5 |
| 31 | Admin | POST | `/api/admin/users/{id}/disable` | Admin | T1.5 |
| 32 | Admin | POST | `/api/admin/users/{id}/enable` | Admin | T1.5 |
| 33 | Admin | GET | `/api/admin/audit-logs` | Admin | T1.4 |
| 34 | Admin | GET | `/api/admin/analytics/overview` | Admin | T1.7 |
| 35 | Admin | GET | `/api/admin/analytics/timeseries` | Admin | T1.7 |
| 36 | Exercises | GET | `/api/exercise-templates` | Specialist | T3.1 |
| 37 | Exercises | GET | `/api/exercise-templates/{id}` | Specialist | T3.1 |
| 38 | Exercises | POST | `/api/exercises` | Specialist | T3.2 |
| 39 | Exercises | GET | `/api/exercises` | Specialist | T3.2 / T3.5 |
| 40 | Exercises | GET | `/api/exercises/{id}` | Specialist | T3.2 |
| 41 | Exercises | PUT | `/api/exercises/{id}` | Specialist | T3.2 / T3.5 |
| 42 | Exercises | GET | `/api/exercises/{id}/preview` | Specialist | T3.2 |
| 43 | Exercises | POST | `/api/exercises/{id}/publish` | Specialist | T3.3 |
| 44 | Exercises | POST | `/api/exercises/{id}/audio` | Specialist | T3.3 |
| 45 | Exercises | POST | `/api/exercises/{id}/duplicate` | Specialist | T3.5 |
| 46 | Exercises | POST | `/api/exercises/{id}/archive` | Specialist | T3.5 |
| 47 | Exercises | POST | `/api/exercises/{id}/assign` | Specialist | T3.4 |
| 48 | Exercises | GET | `/api/children/{childId}/assignments` | Parent / Professional (linked) | T3.4 |
| 49 | Child practice | GET | `/api/me/assignments` | Child | T4.2 |
| 50 | Child practice | GET | `/api/me/assignments/{id}` | Child | T4.2 |
| 51 | Child practice | POST | `/api/me/assignments/{id}/submit` | Child | T4.2 |
| 52 | Child practice | GET | `/api/me/points` | Child | T4.5 |
| 53 | Child practice | GET | `/api/me/badges` | Child | T4.5 |
| 54 | Child practice | GET | `/api/me/streak` | Child | T4.6 |
| 55 | Progress | GET | `/api/children/{childId}/progress` | Parent / Professional (linked) | T4.3 |
| 56 | Progress | GET | `/api/children/{childId}/attempts` | Parent / Professional (linked) | T4.3 |
| 57 | Progress | POST | `/api/children/{childId}/assessments` | Specialist (linked) | T4.4 |
| 58 | Progress | GET | `/api/children/{childId}/assessments` | Parent / Professional (linked) | T2.6 / T4.4 |
| 59 | Progress | GET | `/api/children/{childId}/assessments/latest` | Parent / Professional (linked) | T4.4 |
| 60 | Progress | POST | `/api/children/{childId}/medical-notes` | Doctor (linked) | T2.5 |
| 61 | Progress | GET | `/api/children/{childId}/medical-notes` | Doctor (linked) | T2.5 |
| 62 | Knowledge | GET | `/api/articles` | Public | T5.1 |
| 63 | Knowledge | GET | `/api/articles/{slug}` | Public | T5.1 |
| 64 | Knowledge | POST | `/api/admin/articles` | Admin | T5.1 |
| 65 | Knowledge | PUT | `/api/admin/articles/{id}` | Admin | T5.1 |
| 66 | Knowledge | DELETE | `/api/admin/articles/{id}` | Admin | T5.1 |
| 67 | Knowledge | POST | `/api/admin/articles/{id}/publish` | Admin | T5.1 |
| 68 | Reviews | POST | `/api/professionals/{id}/reviews` | Parent | T2.4 |
| 69 | Reviews | GET | `/api/professionals/{id}/reviews` | Public | T2.4 |
| 70 | Reports | POST | `/api/reports` | Parent / Professional | T2.4 / T5.6 |
| 71 | Reports | GET | `/api/admin/reports` | Admin | T2.4 / T5.6 |
| 72 | Reports | POST | `/api/admin/reports/{id}/resolve` | Admin | T2.4 / T5.6 |
| 73 | Notifications | GET | `/api/notifications` | Auth | T1.6 |
| 74 | Notifications | GET | `/api/notifications/unread-count` | Auth | T1.6 |
| 75 | Notifications | POST | `/api/notifications/{id}/read` | Auth | T1.6 |
| 76 | Notifications | POST | `/api/notifications/read-all` | Auth | T1.6 |
| 77 | Questions | POST | `/api/questions` | Parent | T5.4 |
| 78 | Questions | GET | `/api/questions/mine` | Parent | T5.4 |
| 79 | Questions | GET | `/api/questions/open` | Specialist | T5.4 |
| 80 | Questions | POST | `/api/questions/{id}/answers` | Specialist | T5.4 |
| 81 | Community | GET | `/api/community/communities` | Parent / Professional | T5.6 |
| 82 | Community | GET | `/api/community/posts` | Parent / Professional | T5.6 |
| 83 | Community | POST | `/api/community/posts` | Parent | T5.6 |
| 84 | Community | POST | `/api/community/posts/{id}/comments` | Parent / Professional | T5.6 |
| 85 | Community | POST | `/api/community/posts/{id}/like` | Parent / Professional | T5.6 |
| 86 | Files | GET | `/api/files/{id}` | Auth (owner or authorized) | T5.2 |
| 87 | Quiz | GET | `/api/children/{childId}/quiz` | Parent | T2.6 (proposed) |
| 88 | Quiz | POST | `/api/children/{childId}/quiz/submit` | Parent | T2.6 (proposed) |

---

## 3. Detailed Endpoint Specifications

For brevity, every success body below shows only the content of `data`. Errors always follow section 1.4.

### 3.1 Authentication & Sessions
Route prefix: `/api/auth`

#### #1 Register Parent
`POST /api/auth/register/parent` · Access: **Public**

```json
{
  "fullName": "منى أحمد",
  "email": "mona@example.com",
  "phone": "01012345678",
  "password": "Secure@123",
  "governorate": "القاهرة",
  "area": "مدينة نصر"
}
```

**201 Created**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "c2f1...",
  "expiresInSeconds": 1800,
  "user": {
    "id": "b1f0...",
    "fullName": "منى أحمد",
    "email": "mona@example.com",
    "phone": "01012345678",
    "role": "parent",
    "status": "active",
    "governorate": "القاهرة",
    "area": "مدينة نصر"
  }
}
```

Validation: name ≥ 3 letters, Egyptian mobile `^01[0125]\d{8}$`, password ≥ 8 with upper, lower, digit and special character (must match `frontend/src/auth/validators.ts`), email unique. **409** if the email exists.

#### #2 Register Professional
`POST /api/auth/register/professional` · Access: **Public** · `multipart/form-data`

| Field | Type | Notes |
|---|---|---|
| `role` | string | `doctor` or `specialist` |
| `fullName`, `email`, `phone`, `password` | string | same rules as #1 |
| `governorate`, `area` | string | |
| `specialty` | string | from the specialties list |
| `licenseNo` | string | syndicate / license number, min 4 chars |
| `workplace` | string | clinic or center, min 3 chars |
| `licenseFile` | file | PDF, JPG, PNG, max 5 MB |
| `degreeFile` | file | same limits |
| `idFile` | file | same limits |

**201 Created**: same shape as #1, with `user.status = "pending"`. Documents are stored privately and visible only to admins (never public URLs).

#### #3 Sign In
`POST /api/auth/login` · Access: **Public**

```json
{ "email": "mona@example.com", "password": "Secure@123" }
```

**200 OK**: same shape as #1. **401** `"Invalid email or password."` (same message for unknown email and wrong password). Disabled accounts get **403** `"Account disabled."`. Lockout after 5 failed attempts for 5 minutes.

#### #4 Child Sign In
`POST /api/auth/child-login` · Access: **Public**

```json
{ "username": "nagma2018", "pin": "4821" }
```

**200 OK**
```json
{
  "accessToken": "eyJ...",
  "refreshToken": "9ad...",
  "expiresInSeconds": 1800,
  "user": { "id": "c9e1...", "role": "child", "nickname": "نجمة", "childId": "c9e1..." }
}
```

Child tokens receive **403** on every parent and professional endpoint (rule 6).

#### #5 Refresh Token (proposed)
`POST /api/auth/refresh` · Access: **Public**

```json
{ "refreshToken": "c2f1..." }
```
**200 OK**: new `accessToken` + rotated `refreshToken`. **401** if revoked or expired.

#### #6 Current Session
`GET /api/auth/me` · Access: **Auth** → **200 OK**: the user object (as in `user` above, plus `pro` block for professionals: `specialty`, `verificationStatus`, `rejectionReason`).

#### #7 Sign Out
`POST /api/auth/logout` · Access: **Auth** · body `{ "refreshToken": "..." }` → **200 OK** `{ "success": true }`. Revokes the refresh token.

---

### 3.2 Children
Route prefix: `/api/children`. Every query filters by the current parent id; a foreign child returns **404** (rule 5).

#### #8 Add Child
`POST /api/children` · Access: **Parent**

```json
{
  "name": "نجمة",
  "birthDate": "2018-05-14",
  "gender": "female",
  "learningDifficulty": "dyslexia",
  "username": "nagma2018",
  "pin": "4821",
  "birthCertificateFileId": "f-77a1..."
}
```

`learningDifficulty`: `dyslexia | dysgraphia | dyscalculia | attention | unknown`. This is the difficulty **reported by the parent or doctor**, never a platform diagnosis (rule 1). `username` must be unique. The birth certificate is uploaded first via the file endpoint and referenced here.

**201 Created**
```json
{
  "id": "c9e1...",
  "name": "نجمة",
  "birthDate": "2018-05-14",
  "ageText": "٨ سنوات و ٦ شهور",
  "gender": "female",
  "learningDifficulty": "dyslexia",
  "isActive": true,
  "username": "nagma2018",
  "confirmedDiagnosis": null
}
```

#### #9 List My Children
`GET /api/children` · Access: **Parent** → **200 OK**: array of the object above.

#### #10 Child Details
`GET /api/children/{id}` · Access: **Parent** (own) or **Professional** (active link) → **200 OK**: child object. Professionals receive a reduced view (no username, no birth certificate).

#### #11 Update Child
`PUT /api/children/{id}` · Access: **Parent** → body: `name`, `birthDate`, `learningDifficulty`, `avatar` → **200 OK**: updated child.

#### #12 Deactivate Child
`DELETE /api/children/{id}` · Access: **Parent** → **200 OK** `{ "success": true }`. Soft delete (`isActive = false`); history is preserved.

#### #13 Reset Child PIN
`POST /api/children/{id}/reset-pin` · Access: **Parent** · body `{ "pin": "1234" }` → **200 OK**. Clears any lockout.

---

### 3.3 Professional Directory
Route prefix: `/api/professionals`. Only `approved` professionals are ever returned (rule 3), filtered in the **query**, not the UI.

#### #14 List Professionals
`GET /api/professionals` · Access: **Public**

| Parameter | Type | Description |
|---|---|---|
| `kind` | string, optional | `doctor` or `specialist` |
| `governorate` | string, optional | exact match |
| `area` | string, optional | exact match |
| `specialty` | string, optional | exact match |
| `difficulty` | string, optional | learning difficulty focus |
| `search` | string, optional | name or clinic keyword |
| `sortBy` | string, optional | `near` (needs caller's area), `rating`, `price` |
| `page`, `pageSize` | int, optional | see 1.7 |

**200 OK**
```json
{
  "items": [
    {
      "id": "p-1a2...",
      "kind": "doctor",
      "name": "د. هالة منصور",
      "specialty": "طب أطفال / مخ وأعصاب",
      "governorate": "القاهرة",
      "area": "مدينة نصر",
      "clinicName": "مركز النور لصعوبات التعلم",
      "avatar": null,
      "experienceYears": 15,
      "avgRating": 4.9,
      "reviewCount": 128,
      "price": 500,
      "nextFreeSlot": "2026-12-02T16:00:00+02:00"
    }
  ],
  "page": 1, "pageSize": 12, "totalCount": 1, "totalPages": 1
}
```

Never include child data in this response.

#### #15 Professional Profile
`GET /api/professionals/{id}` · Access: **Public** → **200 OK**: the card above plus `bio`, `qualifications[]`, `clinicAddress`, `workDays[]` (0 = Sunday), `slots[]`. **404** if not approved.

#### #16 Update My Profile
`PUT /api/professionals/me` · Access: **Professional**

```json
{
  "bio": "استشارية مخ وأعصاب أطفال...",
  "experienceYears": 15,
  "specialty": "طب أطفال / مخ وأعصاب",
  "clinicName": "مركز النور",
  "clinicAddress": "شارع عباس العقاد، مدينة نصر",
  "price": 500,
  "workDays": [0, 1, 2, 3],
  "slots": ["4:00 م", "5:00 م", "6:00 م"],
  "qualifications": ["دكتوراه المخ والأعصاب للأطفال"]
}
```
**200 OK**: updated profile.

#### #17 Availability (proposed)
`GET /api/professionals/{id}/availability?days=6` · Access: **Public** → **200 OK**

```json
[
  {
    "date": "2026-12-02",
    "slots": [
      { "time": "4:00 م", "taken": false },
      { "time": "5:00 م", "taken": true }
    ]
  }
]
```
Replaces the client-side `availableDays()` helper in `utils/dates.ts`.

---

### 3.4 Parent-to-Professional Links
A professional can see a child **only** through an active link (rule 4). `IChildAccessChecker` (`IsParentOf`, `IsLinked`) is the single enforcement point.

#### #18 Link a Professional
`POST /api/children/{childId}/links` · Access: **Parent**

```json
{ "professionalId": "p-1a2..." }
```
**201 Created**
```json
{
  "id": "l-55d...",
  "childId": "c9e1...",
  "professionalId": "p-1a2...",
  "professionalName": "أ. هبة سامي",
  "kind": "specialist",
  "status": "active",
  "createdAt": "2026-11-30T10:00:00Z",
  "endedAt": null
}
```
**400** if the professional is not approved. **409** if an active link already exists for this child and professional.

#### #19 List Links of a Child
`GET /api/children/{childId}/links` · Access: **Parent** → **200 OK**: array of link objects (active and ended).

#### #20 End a Link
`DELETE /api/children/{childId}/links/{linkId}` · Access: **Parent** → **200 OK**. The professional loses access immediately; history is kept.

#### #21 My Linked Children
`GET /api/professionals/me/children` · Access: **Professional**

```json
[
  {
    "childId": "c9e1...",
    "name": "نجمة",
    "ageText": "٨ سنوات",
    "learningDifficulty": "dyslexia",
    "linkedSince": "2026-11-20T10:00:00Z",
    "lastActivityAt": "2026-11-30T08:00:00Z"
  }
]
```

---

### 3.5 Bookings and Diagnosis (proposed)
These screens already exist in the frontend (`DoctorProfile`, `DoctorHome`, `DiagnosisForm`, `ParentProfile`). They are owned by Member 2 in README task T2.7. The diagnosis flow and parent-selected link flow both create the same `ChildProfessionalLink`.

#### #22 Create Booking
`POST /api/bookings` · Access: **Parent**

```json
{
  "childId": "c9e1...",
  "doctorId": "p-1a2...",
  "date": "2026-12-02",
  "slot": "4:00 م"
}
```
**201 Created**
```json
{
  "id": "b-90c...",
  "childId": "c9e1...",
  "childName": "نجمة",
  "doctorId": "p-1a2...",
  "doctorName": "د. هالة منصور",
  "date": "2026-12-02",
  "slot": "4:00 م",
  "status": "confirmed",
  "createdAt": "2026-11-30T10:00:00Z"
}
```
**409** if the slot is taken (enforced by a unique index on doctor + date + slot where status is not cancelled), or if the parent already has a confirmed booking with this doctor for the same child. Payment is at the clinic.

#### #23 List Bookings
`GET /api/bookings?status=` · Access: **Parent** (own) or **Doctor** (own) → **200 OK**: array of booking objects. `status`: `confirmed | examined | cancelled`.

#### #24 Cancel Booking
`PATCH /api/bookings/{id}/cancel` · Access: **Parent** → **200 OK**: updated booking. Only `confirmed` bookings can be cancelled.

#### #25 Submit Diagnosis
`POST /api/bookings/{id}/diagnosis` · Access: **Doctor** (the booking's doctor) · `multipart/form-data`

| Field | Type | Notes |
|---|---|---|
| `confirmed` | boolean | was a difficulty confirmed |
| `condition` | string | required when `confirmed`: `dyslexia | dysgraphia | dyscalculia | attention` |
| `severity` | string | required when `confirmed`: `mild | moderate | severe` |
| `notes` | string | ≥ 10 chars |
| `recommendations` | string | ≥ 10 chars |
| `prescriptionFile` | file | required when `confirmed` |
| `specialistId` | string | required when `confirmed`: verified specialist chosen for follow-up |

**201 Created**
```json
{
  "id": "d-12e...",
  "bookingId": "b-90c...",
  "childId": "c9e1...",
  "doctorName": "د. هالة منصور",
  "confirmed": true,
  "condition": "dyslexia",
  "severity": "moderate",
  "notes": "...",
  "recommendations": "...",
  "prescriptionFileId": "f-8d1...",
  "specialistId": "p-77b...",
  "createdAt": "2026-12-02T16:40:00Z"
}
```
Side effects, all in one transaction: booking status → `examined`; if `confirmed`, the child's `learningDifficulty` is set, an active link to the chosen specialist is created, the parent is auto-joined to the matching community, and notifications are sent to the parent and the specialist.

#### #26 Diagnoses of a Child
`GET /api/children/{childId}/diagnoses` · Access: **Parent** (own) or **Professional** (linked) → **200 OK**: array of diagnosis objects.

---

### 3.6 Admin Console
Route prefix: `/api/admin`. Every action is written to the audit log (rule 8).

#### #27 Pending Professionals
`GET /api/admin/professionals?status=pending&page=1` · Access: **Admin**

```json
{
  "items": [
    {
      "id": "p-77b...",
      "role": "specialist",
      "fullName": "ليلى عادل",
      "email": "laila@example.com",
      "specialty": "أخصائي صعوبات تعلم",
      "licenseNo": "SP-20931",
      "workplace": "فريق المتابعة",
      "documents": [
        { "label": "license", "fileId": "f-1", "name": "license.pdf" },
        { "label": "degree", "fileId": "f-2", "name": "degree.pdf" },
        { "label": "id", "fileId": "f-3", "name": "id.jpg" }
      ],
      "status": "pending",
      "submittedAt": "2026-11-29T09:00:00Z"
    }
  ],
  "page": 1, "pageSize": 12, "totalCount": 1, "totalPages": 1
}
```

#### #28 Approve Professional
`POST /api/admin/professionals/{id}/approve` · Access: **Admin** → **200 OK**. Sets `approved`, writes an audit entry, sends the verification notification.

#### #29 Reject Professional
`POST /api/admin/professionals/{id}/reject` · Access: **Admin** · body `{ "reason": "الترخيص غير واضح" }` (required) → **200 OK**.

#### #30 List Users
`GET /api/admin/users?role=&status=&search=&page=` · Access: **Admin** → paged list of `{ id, fullName, email, role, status, isActive, createdAt }`.

#### #31 Disable User
`POST /api/admin/users/{id}/disable` · Access: **Admin** · body `{ "reason": "..." }` (required) → **200 OK**. An admin cannot disable themselves. Existing tokens stop working because `IsActive` is checked on each request.

#### #32 Enable User
`POST /api/admin/users/{id}/enable` · Access: **Admin** → **200 OK**.

#### #33 Audit Log
`GET /api/admin/audit-logs?adminId=&action=&from=&to=&page=` · Access: **Admin**

```json
{
  "items": [
    {
      "id": "a-1",
      "adminId": "u-admin",
      "adminName": "Admin",
      "action": "professional.approve",
      "targetType": "professional",
      "targetId": "p-77b...",
      "details": "License verified",
      "createdAt": "2026-11-29T11:00:00Z"
    }
  ],
  "page": 1, "pageSize": 12, "totalCount": 1, "totalPages": 1
}
```

#### #34 Analytics Overview
`GET /api/admin/analytics/overview` · Access: **Admin**

```json
{
  "usersByRole": { "parent": 410, "doctor": 24, "specialist": 38, "child": 520 },
  "verifiedProfessionals": 51,
  "pendingProfessionals": 11,
  "totalChildren": 520,
  "exercisesByStatus": { "draft": 40, "published": 210, "archived": 12 },
  "assignmentsTotal": 3100,
  "assignmentsCompleted": 2480,
  "completionRate": 0.8
}
```
Read-only aggregate queries, optionally cached for one minute.

#### #35 Analytics Time Series
`GET /api/admin/analytics/timeseries?metric=attempts&from=2026-11-01&to=2026-11-30` · Access: **Admin**. `metric`: `attempts | accuracy | registrations`.

```json
{
  "metric": "attempts",
  "points": [ { "date": "2026-11-01", "value": 84 }, { "date": "2026-11-02", "value": 91 } ]
}
```

---

### 3.7 Exercise Authoring
Only verified **specialists** reach these endpoints (rule 2). Specialists see only their own drafts and library.

#### #36-37 Templates
`GET /api/exercise-templates` and `GET /api/exercise-templates/{id}` · Access: **Specialist**

```json
{
  "id": "listen-choose",
  "name": "استمع واختر",
  "skillArea": "reading",
  "description": "يسمع الطفل كلمة ثم يختارها",
  "layoutKey": "listen-choose",
  "fields": [
    { "key": "question", "label": "نص السؤال", "required": true, "helpText": null },
    { "key": "audioText", "label": "الكلمة المسموعة", "required": true, "helpText": "اكتب الكلمة بالتشكيل" },
    { "key": "options", "label": "الخيارات", "required": true, "min": 2, "max": 4 }
  ]
}
```
Seeded templates: `spelling`, `listen-choose`, `letter-sound`, `complete-word`. The form is generated from `fields`, so one backend serves all templates.

#### #38 Create Draft
`POST /api/exercises` · Access: **Specialist**

```json
{
  "templateId": "listen-choose",
  "title": "Nature words",
  "learningDifficulty": "dyslexia",
  "skillArea": "reading",
  "level": "easy",
  "questions": [
    {
      "question": "Choose the correct word",
      "options": [ { "id": "o1", "text": "word A" }, { "id": "o2", "text": "word B" } ],
      "correctOptionId": "o1"
    }
  ],
  "audioText": "word A",
  "privateNote": "Focus on initial sound"
}
```
Draft validation is **lenient**: only `templateId` and `title` are required. **201 Created**: the exercise with `status = "draft"`.

#### #39 List My Exercises
`GET /api/exercises?status=&skillArea=&level=&search=&page=` · Access: **Specialist** → paged list of `{ id, title, templateId, skillArea, level, status, updatedAt }`.

#### #40 Get Exercise
`GET /api/exercises/{id}` · Access: **Specialist** (owner) → **200 OK**: full exercise including `correctOptionId`.

#### #41 Update Exercise
`PUT /api/exercises/{id}` · Access: **Specialist** (owner) → same body as #38. For a **published** exercise, a change to `question` or `audioText` regenerates the audio. Completed attempts keep their snapshot.

#### #42 Preview
`GET /api/exercises/{id}/preview` · Access: **Specialist** → the child's view (options, audio URL) plus `correctOptionId` for the specialist.

#### #43 Publish
`POST /api/exercises/{id}/publish` · Access: **Specialist**

```json
{ "audioSource": "generate" }
```
`audioSource`: `generate | upload | none`. Runs the **strict** checks: required fields, question not empty, ≥ 2 options, no empty option, exactly one correct option, skill area, level and learning difficulty set. If audio generation fails the exercise **stays a draft** and the response is **502** `{ "success": false, "message": "Audio generation failed. Retry or publish without audio." }`. Publishing twice does not create a second audio file.

**200 OK**: exercise with `status = "published"`, `audioFileId`.

#### #44 Upload Audio
`POST /api/exercises/{id}/audio` · Access: **Specialist** · `multipart/form-data`, field `file` (mp3, wav, m4a, max 5 MB) → **200 OK** `{ "audioFileId": "f-9a..." }`.

#### #45 Duplicate
`POST /api/exercises/{id}/duplicate` · Access: **Specialist** → **201 Created**: new draft titled "... (نسخة)".

#### #46 Archive
`POST /api/exercises/{id}/archive` · Access: **Specialist** → **200 OK**. Removes from the library and from new assignments; past results stay.

#### #47 Assign
`POST /api/exercises/{id}/assign` · Access: **Specialist**

```json
{ "childIds": ["c9e1...", "c4a7..."] }
```
Calls `IsLinked(specialistId, childId)` for every child. If **any** child is not linked, the whole request fails with **403** and lists the invalid ids.

**201 Created**
```json
[
  { "assignmentId": "as-1", "childId": "c9e1...", "status": "assigned", "assignedAt": "2026-11-30T10:00:00Z" }
]
```

#### #48 Assignments of a Child
`GET /api/children/{childId}/assignments?status=` · Access: **Parent** (own) or **Professional** (linked)

```json
[
  {
    "assignmentId": "as-1",
    "exerciseId": "e-1",
    "title": "كلمات الطبيعة",
    "status": "completed",
    "assignedAt": "2026-11-30T10:00:00Z",
    "completedAt": "2026-11-30T12:10:00Z",
    "isCorrect": true
  }
]
```

---

### 3.8 Child Practice
Route prefix: `/api/me`. Access: **Child** only. The correct answer is **never** sent before submit.

#### #49 My Assignments
`GET /api/me/assignments` → **200 OK**: array of `{ assignmentId, title, skillArea, status, assignedAt }` (open ones first).

#### #50 Open an Assignment
`GET /api/me/assignments/{id}` → **200 OK**

```json
{
  "assignmentId": "as-1",
  "questions": [
    { "index": 0, "question": "Choose the correct word", "layoutKey": "listen-choose", "audioUrl": "/api/files/f-9a...", "options": [ { "id": "o1", "text": "word A" }, { "id": "o2", "text": "word B" } ] }
  ]
}
```
The response contains five ordered questions and options but no `correctOptionId`. Audio is served through the authorized files endpoint (#86).

#### #51 Submit Answer
`POST /api/me/assignments/{id}/submit` · body `{ "questionIndex": 0, "selectedOptionId": "o1", "timeTakenSeconds": 7 }`. An assignment presents five ordered questions. The child may retry a question; store each response as an `Attempt` with `attemptNumber` and `isFirstTry`. Award the first-try bonus only when correct on the first response. Keep the assignment open until all five questions are answered correctly or the session is explicitly completed; the server owns the completion and score rules.

**200 OK**
```json
{
  "isCorrect": true,
  "correctOptionId": "o1",
  "score": 10,
  "pointsEarned": 10,
  "newBadges": [ { "code": "first-exercise", "name": "أول تمرين" } ],
  "questionIndex": 0,
  "attemptNumber": 1,
  "assignmentStatus": "in_progress"
}
```
The server decides correctness and returns feedback for that question. Repeated request with the same idempotency key returns its original result. When the five-question session is complete, mark the assignment completed, call the reward service, and publish the "child finished" notification. Persist the question snapshot so later edits cannot alter past results.

#### #52 My Points
`GET /api/me/points` → `{ "total": 120, "recent": [ { "amount": 10, "reason": "correct_answer", "createdAt": "..." } ] }`. Points are never removed for wrong answers.

#### #53 My Badges
`GET /api/me/badges` → `{ "earned": [ { "code": "...", "name": "...", "awardedAt": "..." } ], "locked": [ { "code": "...", "name": "...", "hint": "..." } ] }`

#### #54 My Streak
`GET /api/me/streak` → `{ "current": 4, "longest": 9, "lastActivityDate": "2026-11-30", "nextMilestone": 7 }`. Day boundaries use the Egypt time zone.

---

### 3.9 Progress, Assessments and Medical Notes
Readable by the child's parent (`IsParentOf`) and linked professionals (`IsLinked`). Everyone else gets 403 (404 for foreign children).

#### #55 Progress Summary
`GET /api/children/{childId}/progress?from=&to=` · Access: **Parent** / **Professional (linked)**

```json
{
  "assigned": 24,
  "completed": 18,
  "completionRate": 0.75,
  "overallAccuracy": 0.72,
  "skills": [
    { "skillArea": "spelling", "accuracy": 0.54, "attempts": 12, "label": "weak" },
    { "skillArea": "reading", "accuracy": 0.86, "attempts": 20, "label": "strong" }
  ],
  "strongAreas": ["reading"],
  "weakAreas": ["spelling"],
  "trend": {
    "direction": "improving",
    "points": [ { "label": "أسبوع ١", "score": 38 }, { "label": "أسبوع ٢", "score": 44 } ]
  }
}
```
A skill is **weak** below 60% with at least 5 attempts, **strong** at 80% or above (configuration object, to be confirmed with a specialist). With no data, return zeros and empty arrays, never an error.

#### #56 Attempts
`GET /api/children/{childId}/attempts?page=` → paged list of `{ attemptId, exerciseTitle, question, skillArea, level, selectedText, isCorrect, score, timeTakenSeconds, submittedAt }`.

#### #57 Create Assessment
`POST /api/children/{childId}/assessments` · Access: **Specialist** (linked)

```json
{
  "findings": "صعوبة في التمييز بين ب / ت / ث",
  "weakAreas": ["التمييز بين ب / ت / ث"],
  "strongAreas": ["سرعة القراءة"],
  "recommendations": "10 دقائق قراءة يوميًا"
}
```
**201 Created**. Assessments are append-only. Reminder shown in UI: a skills assessment, not a medical diagnosis (rule 1).

#### #58-59 Assessment History / Latest
`GET /api/children/{childId}/assessments` and `.../assessments/latest` → assessment objects (`id`, `specialistName`, the fields above, `createdAt`), newest first.

#### #60-61 Medical Notes
`POST /api/children/{childId}/medical-notes` body `{ "text": "..." }` and `GET /api/children/{childId}/medical-notes` · Access: **Doctor** (linked). Append-only. Suggested default: only linked doctors can read them.

---

### 3.10 Knowledge Center

#### #62 List Articles
`GET /api/articles?difficulty=&type=&search=&page=` · Access: **Public**. `type`: `article | faq | parent_guide | specialist_guide | case_study | tip`.

```json
{
  "items": [
    {
      "id": "ar-1",
      "slug": "what-is-dyslexia",
      "title": "ما هو عُسر القراءة؟",
      "summary": "شرح مبسّط...",
      "type": "parent_guide",
      "difficulty": "dyslexia",
      "category": "awareness",
      "publishedAt": "2026-11-10T09:00:00Z"
    }
  ],
  "page": 1, "pageSize": 12, "totalCount": 1, "totalPages": 1
}
```
Only published content is returned.

#### #63 Article Details
`GET /api/articles/{slug}` · Access: **Public** → the item above plus `body` (sanitized HTML or Markdown) and `disclaimer` (rule 1).

#### #64-67 Admin Content
| Method | Endpoint | Body |
|---|---|---|
| POST | `/api/admin/articles` | `{ title, slug, summary, body, type, difficulty, category }` (created as draft) |
| PUT | `/api/admin/articles/{id}` | same fields |
| DELETE | `/api/admin/articles/{id}` | none |
| POST | `/api/admin/articles/{id}/publish` | `{ "published": true }` (false to unpublish) |

Rich text is **sanitized** before saving. Admin responses include `status` and a per-difficulty coverage count on the list endpoint.

---

### 3.11 Reviews and Reports

#### #68 Write Review
`POST /api/professionals/{id}/reviews` · Access: **Parent** (has or had a link, rule 7)

```json
{ "rating": 5, "comment": "ساعدنا كثيرًا" }
```
**201 Created**: `{ id, rating, comment, authorName, createdAt }`. **403** without a link, **409** if the parent already reviewed (use the same call to edit, which returns **200**). Updates the professional's `avgRating`.

#### #69 List Reviews
`GET /api/professionals/{id}/reviews?page=` · Access: **Public** → paged list of visible reviews with `authorName` as first name only.

#### #70 Report Content
`POST /api/reports` · Access: **Parent** / **Professional**

```json
{ "targetType": "review", "targetId": "rv-1", "reason": "محتوى مسيء" }
```
`targetType`: `review | post | comment`. **201 Created**. One open report per reporter and target.

#### #71 Moderation Queue
`GET /api/admin/reports?status=open&page=` · Access: **Admin**

```json
{
  "items": [
    {
      "id": "rp-1",
      "targetType": "review",
      "targetId": "rv-1",
      "contentPreview": "نص التعليق...",
      "reason": "محتوى مسيء",
      "reporterName": "منى",
      "status": "open",
      "createdAt": "2026-11-29T09:00:00Z"
    }
  ],
  "page": 1, "pageSize": 12, "totalCount": 1, "totalPages": 1
}
```

#### #72 Resolve Report
`POST /api/admin/reports/{id}/resolve` · Access: **Admin**

```json
{ "action": "hide_content", "note": "مخالف للسياسة" }
```
`action`: `hide_content | dismiss | disable_user`. Audited.

---

### 3.12 Notifications
Users read only their own notifications. A failed notification **must never** fail the main action.

#### #73 List
`GET /api/notifications?unreadOnly=false&page=` · Access: **Auth**

```json
{
  "items": [
    {
      "id": "n-1",
      "type": "exercise_assigned",
      "title": "تمرين جديد",
      "message": "كلّفتك الأخصائية بتمرين جديد",
      "targetType": "assignment",
      "targetId": "as-1",
      "isRead": false,
      "createdAt": "2026-11-30T10:00:00Z"
    }
  ],
  "page": 1, "pageSize": 12, "totalCount": 1, "totalPages": 1
}
```

`type` values: `exercise_assigned`, `child_finished`, `verification_result`, `new_assessment`, `question_answered`, `diagnosis_ready`, `system`.

#### #74-76
`GET /api/notifications/unread-count` → `{ "count": 3 }` · `POST /api/notifications/{id}/read` → **200 OK** · `POST /api/notifications/read-all` → **200 OK**.

| Event | Recipient |
|---|---|
| Exercise assigned | the child |
| Child finished an exercise | linked specialist |
| Verification approved or rejected | the professional |
| New assessment | the parent |
| Question answered | the parent |
| Diagnosis submitted | the parent and the chosen specialist |

---

### 3.13 Ask a Specialist

#### #77 Ask
`POST /api/questions` · Access: **Parent**

```json
{ "category": "reading", "title": "ابني بيخلط بين الحروف", "body": "...", "specialistId": null }
```
`category`: `reading | spelling | writing | math | attention | general`. `specialistId` is optional (direct a question to a linked specialist). **201 Created**. The child's identity is never exposed to unlinked specialists.

#### #78 My Questions
`GET /api/questions/mine` · Access: **Parent** → array of `{ id, category, title, body, status, createdAt, answers: [ { specialistName, body, createdAt } ] }`. `status`: `open | answered`.

#### #79 Open Questions
`GET /api/questions/open?category=&page=` · Access: **Specialist** → paged list without any child identity.

#### #80 Answer
`POST /api/questions/{id}/answers` · Access: **Specialist** · body `{ "body": "..." }` → **201 Created**. Triggers a notification. UI shows: answers are guidance, not a diagnosis.

---

### 3.14 Community
Parents and verified professionals only; children get 403 (rule 6). Parents may **post** only after a confirmed diagnosis for that community's difficulty; verified professionals may read and comment.

#### #81 Communities
`GET /api/community/communities` → 
```json
[
  { "key": "dyslexia", "label": "عُسر القراءة", "postCount": 14, "memberCount": 32, "isMember": true }
]
```

#### #82 Feed
`GET /api/community/posts?community=dyslexia&page=` → paged posts:
```json
{
  "id": "po-1",
  "community": "dyslexia",
  "authorName": "ولي أمر مجهول",
  "authorRole": "parent",
  "anonymous": true,
  "text": "...",
  "likeCount": 3,
  "likedByMe": false,
  "commentCount": 2,
  "createdAt": "2026-11-29T09:00:00Z"
}
```
`authorName` is a first name or alias, never a full name.

#### #83 Create Post
`POST /api/community/posts` · Access: **Parent (member)** · body `{ "community": "dyslexia", "text": "...", "anonymous": false }`. Text 10-1000 chars. Rate limited.

#### #84 Comment
`POST /api/community/posts/{id}/comments` · body `{ "text": "..." }` (2-500 chars) · Access: member parents and verified professionals.

#### #85 Like / Unlike
`POST /api/community/posts/{id}/like` → `{ "liked": true, "likeCount": 4 }`. Toggles; unique per user and post.

---

### 3.15 Files
#### #86 Download File
`GET /api/files/{id}` · Access: **Auth** (authorized). Used for exercise audio, prescriptions, birth certificates and verification documents. Returns the file stream with the right `Content-Type`. Authorization by file owner type:

| File kind | Who can read |
|---|---|
| Exercise audio | the exercise's specialist; a child with an open assignment for it |
| Prescription | the child's parent; the diagnosing doctor; the linked specialist |
| Birth certificate | the parent; admins |
| Verification documents | the owner; admins |

Upload endpoint for standalone files (proposed): `POST /api/files` (multipart, field `file`, `kind`) → `{ "fileId": "f-77a1..." }`.

### 3.16 Parent Quiz (proposed)
The educational quiz is parent-completed and is not a diagnosis. It creates a screening result, separate from the specialist's assessment endpoint (#57).

#### #87 Get Quiz
`GET /api/children/{childId}/quiz` · Access: **Parent** (own child) → a versioned list of quiz questions and answer choices. The server selects the version and never exposes scoring rules.

#### #88 Submit Quiz
`POST /api/children/{childId}/quiz/submit` · Access: **Parent** (own child)

```json
{ "quizVersion": "screening-v1", "answers": [{ "questionId": "q1", "choiceId": "c2" }] }
```
**201 Created**: an append-only assessment result with `source: "parent_quiz"`, score band, completed time, and non-diagnostic disclaimer. The endpoint cannot set `Diagnosis.confirmed`, `learningDifficulty`, or create professional links. Results are readable by the parent and active linked professionals.

---

## 4. Database Entities & Schemas

### 4.1 Entity Relationships

| Entity | Relationship | Entity | Notes |
|---|---|---|---|
| PARENT | 1 : N | CHILD | a parent has many children |
| CHILD | N : M (via LINK) | PROFESSIONAL | many professionals per child, history kept |
| PROFESSIONAL | 1 : N | EXERCISE | specialist authors many exercises |
| EXERCISE | 1 : N | ASSIGNMENT | one exercise assigned to many children |
| CHILD | 1 : N | ASSIGNMENT | |
| ASSIGNMENT | 1 : N | ATTEMPT | one row per question response/retry; assignment completes after the five-question session |
| CHILD | 1 : N | ASSESSMENT | append-only |
| CHILD | 1 : N | MEDICAL_NOTE | append-only |
| CHILD | 1 : N | BOOKING | |
| BOOKING | 1 : 0..1 | DIAGNOSIS | |
| PROFESSIONAL | 1 : N | REVIEW | |
| USER | 1 : N | NOTIFICATION | |
| QUESTION | 1 : N | ANSWER | |
| POST | 1 : N | COMMENT, LIKE | |
| REPORT | N : 1 | any reportable target | generic target type + id |

### 4.2 Entity Schemas

Target model. Items in **bold** differ from the current code (see 4.3).

```text
APPLICATION_USER (AspNetUsers, TPT root)
  id (PK), userName, email (unique, nullable for child), passwordHash, phoneNumber,
  fullName, governorate, area, **isActive**, **status** (enum), createdAt

PARENT : APPLICATION_USER
  address, relationType

**PROFESSIONAL (abstract) : APPLICATION_USER**
  specialty, experienceYears, bio, verificationStatus (pending|approved|rejected),
  rejectionReason, reviewedBy, reviewedAt, avgRating, reviewCount, licenseNo, workplace

DOCTOR : PROFESSIONAL
  clinicName, clinicAddress, price, workDays (JSON), slots (JSON)

SPECIALIST : PROFESSIONAL
  (no extra columns; Specialization is renamed to Specialty on the base)

CHILD : APPLICATION_USER
  parentId (FK Parent), nickname, birthDate, gender, avatar, birthCertificateFileId,
  **learningDifficulty** (enum), **confirmedDiagnosisId** (nullable)
  (doctorId and specialistId are REMOVED, replaced by CHILD_PROFESSIONAL_LINK)

CHILD_PROFESSIONAL_LINK
  id (PK), childId (FK), professionalId (FK), createdByParentId (FK),
  status (active|ended), createdAt, endedAt
  unique (childId, professionalId) where status = active

BOOKING
  id (PK), childId (FK), parentId (FK), doctorId (FK), date, slot,
  status (confirmed|examined|cancelled), createdAt
  unique (doctorId, date, slot) where status <> cancelled

DIAGNOSIS
  id (PK), bookingId (FK, unique), childId (FK), doctorId (FK), confirmed, condition, severity,
  notes, recommendations, prescriptionFileId, specialistId (FK), createdAt

EXERCISE_TEMPLATE
  id (PK), name, skillArea, description, layoutKey, fields (JSON array)

EXERCISE
  id (PK), specialistId (FK), templateId (FK), title, learningDifficulty, skillArea, level,
  questions (ordered JSON array of exactly 5: question, options, correctOptionId),
  audioText, audioFileId, privateNote,
  status (draft|published|archived), createdAt, updatedAt

ASSIGNMENT
  id (PK), exerciseId (FK), childId (FK), assignedBy (FK), assignedAt,
  status (assigned|in_progress|completed), completedAt

ATTEMPT
  id (PK), assignmentId (FK), childId (FK), exerciseId, questionIndex, attemptNumber,
  snapshot (JSON: question, skillArea, level, learningDifficulty, options),
  selectedOptionId, isCorrect, score, isFirstTry, timeTakenSeconds, submittedAt
  unique (assignmentId, questionIndex, attemptNumber)

ASSESSMENT
  id (PK), childId (FK), source (parent_quiz|specialist), specialistId (nullable FK),
  quizVersion (nullable), scoreBand (nullable), findings, weakAreas (JSON), strongAreas (JSON),
  recommendations, createdAt

MEDICAL_NOTE
  id (PK), childId (FK), doctorId (FK), text, createdAt

BADGE_DEFINITION
  id (PK), code (unique), name, conditionType, threshold
POINTS_TRANSACTION
  id (PK), childId (FK), amount, reason, attemptId, createdAt
CHILD_BADGE
  id (PK), childId (FK), badgeId (FK), awardedAt   unique (childId, badgeId)
CHILD_STREAK
  childId (PK, FK), current, longest, lastActivityDate

ARTICLE
  id (PK), slug (unique), title, summary, body, type, difficulty, category,
  isPublished, createdBy, createdAt, updatedAt

REVIEW
  id (PK), professionalId (FK), parentId (FK), rating (1-5), comment,
  status (visible|hidden), createdAt   unique (professionalId, parentId)

REPORT
  id (PK), targetType, targetId, reason, reporterId (FK), status (open|resolved|dismissed),
  resolvedBy, resolution, createdAt

NOTIFICATION
  id (PK), userId (FK), type, title, message, targetType, targetId, isRead, createdAt

QUESTION
  id (PK), parentId (FK), category, title, body, directedToSpecialistId (nullable),
  status (open|answered), createdAt
ANSWER
  id (PK), questionId (FK), specialistId (FK), body, createdAt

POST
  id (PK), community, authorId (FK), anonymous, text, isHidden, createdAt
COMMENT
  id (PK), postId (FK), authorId (FK), text, isHidden, createdAt
POST_LIKE
  postId, userId   PK (postId, userId)

FILE_RECORD
  id (PK), ownerId (FK), kind, originalName, contentType, size, storagePath, createdAt

AUDIT_LOG_ENTRY
  id (PK), adminId (FK), action, targetType, targetId, details, createdAt (UTC)

REFRESH_TOKEN
  id (PK), userId (FK), tokenHash, expiresAt, revokedAt
```

### 4.3 Changes Required in the Current Code

| Current code | Required change | Why |
|---|---|---|
| `Child.DoctorId`, `Child.SpecialistId` (single FK each) | Remove; use `ChildProfessionalLink` | A child has several professionals over time; links can end |
| `Doctor` and `Specialist` duplicate Bio, ExperienceYears, VerificationStatus, AvgRating | Extract abstract `Professional` base | One FK target for links, reviews, directory; less duplication |
| `Status`, `VerificationStatus`, `Gender`, `RelationType` are free strings | Move to enums in `Domain/Enums` | Prevents invalid values; README names `Enums/` for this |
| `Child` has no `LearningDifficulty` or `IsActive` | Add both | T2.1 requires them |
| `Doctor.ClinicName` etc. only on Doctor | Keep on `Doctor`; add `Price`, `WorkDays`, `Slots` | Directory and booking need them |
| No `Professional.LicenseNo`, `Workplace`, rejection fields | Add | T1.3 and the sign-up form |

---

## 5. Backend Project Structure

Reference layout for the existing solution `backend/Yassarnalak.sln`. Dependency rule: `Domain ← Application ← Infrastructure ← API`. **Feature folders** (one per domain below) follow the pattern in the FoodRun reference.

```text
backend/
├── Yassarnalak.sln
├── Directory.Build.props
├── src/
│   ├── Yassarnalak.Domain/                    (no project or EF/Identity references)
│   │   ├── Common/            BaseEntity.cs, BaseAuditableEntity.cs
│   │   ├── Entities/          ApplicationUser, Parent, Professional, Doctor, Specialist, Child,
│   │   │                      ChildProfessionalLink, Booking, Diagnosis, ExerciseTemplate, Exercise,
│   │   │                      Assignment, Attempt, Assessment, MedicalNote, Badge*, Article, Review,
│   │   │                      Report, Notification, Question, Answer, Post, Comment, FileRecord,
│   │   │                      AuditLogEntry
│   │   ├── Enums/             UserRole, VerificationStatus, LearningDifficulty, ExerciseStatus,
│   │   │                      SkillLevel, AssignmentStatus, BookingStatus, NotificationType,
│   │   │                      ReportTargetType
│   │   ├── ValueObjects/      DateRange, AudioClipMetadata
│   │   ├── Exceptions/        NotFoundException, ForbiddenException, ConflictException,
│   │   │                      DomainValidationException
│   │   └── Interfaces/        repository interfaces (I*Repository)
│   │
│   ├── Yassarnalak.Application/
│   │   ├── Common/
│   │   │   ├── DependencyInjection.cs
│   │   │   ├── Interfaces/    IApplicationDbContext, ICurrentUserService, IJwtService,
│   │   │   │                  IChildAccessChecker, INotificationPublisher, IAuditLogger,
│   │   │   │                  IFileStorageService, ITextToSpeechService, IDateTimeProvider
│   │   │   └── Models/        ApiResponse<T>, PagedResult<T>
│   │   ├── Features/
│   │   │   ├── Authentication/   DTOs, Interfaces, Services, Validators
│   │   │   ├── Children/
│   │   │   ├── Professionals/
│   │   │   ├── Links/
│   │   │   ├── Bookings/         (bookings + diagnosis, proposed)
│   │   │   ├── Admin/            verification, users, audit, analytics
│   │   │   ├── Exercises/        templates, authoring, publish, assign
│   │   │   ├── Practice/         child assignments, submit, points, badges, streak
│   │   │   ├── Progress/         progress, attempts, assessments, medical notes
│   │   │   ├── Knowledge/
│   │   │   ├── Reviews/          reviews + reports
│   │   │   ├── Notifications/
│   │   │   ├── Questions/
│   │   │   ├── Community/
│   │   │   └── Files/
│   │   ├── Mappings/
│   │   └── Validators/        shared validators
│   │
│   ├── Yassarnalak.Infrastructure/
│   │   ├── DependencyInjection/DependencyInjection.cs
│   │   ├── Persistence/
│   │   │   ├── Context/        ApplicationDbContext, ApplicationDbContextFactory
│   │   │   ├── Configurations/ one IEntityTypeConfiguration per entity
│   │   │   ├── Migrations/
│   │   │   └── Seed/           AdminSeeder, TemplateSeeder, DemoDataSeeder (dev only)
│   │   ├── Repositories/       one per repository interface
│   │   ├── Identity/           IdentityConfiguration, role seeding
│   │   ├── Authentication/     JwtService, JwtSettings, RefreshTokenService
│   │   └── Services/           CurrentUserService, LocalFileStorageService,
│   │                           TextToSpeechService, NotificationPublisher, AuditLogger,
│   │                           ChildAccessChecker
│   │
│   └── Yassarnalak.API/
│       ├── Controllers/        AuthController, ChildrenController, ProfessionalsController,
│       │                       LinksController, BookingsController, AdminController,
│       │                       ExercisesController, PracticeController, ProgressController,
│       │                       ArticlesController, ReviewsController, ReportsController,
│       │                       NotificationsController, QuestionsController,
│       │                       CommunityController, FilesController
│       ├── Middleware/         GlobalExceptionMiddleware
│       ├── Extensions/         AuthenticationExtensions, SwaggerExtensions, CorsExtensions,
│       │                       RateLimitExtensions
│       ├── Filters/
│       ├── Configurations/     options classes (JwtOptions, CorsOptions, FileStorageOptions)
│       ├── Properties/launchSettings.json
│       ├── appsettings.example.json
│       └── Program.cs
└── tests/
    ├── Yassarnalak.UnitTests/         domain rules, calculators, handlers (fakes for interfaces)
    └── Yassarnalak.IntegrationTests/  WebApplicationFactory<Program>, permission matrix, E2E loop
```

---

## 6. Open Decisions & Assumptions

Decide these as a team before the related wave starts. Each has a suggested default.

| # | Decision | Suggested default |
|---|---|---|
| 1 | **Child-professional links** | Both parent selection (T2.3) and confirmed diagnosis (#25) create the same `ChildProfessionalLink`; the parent's choice remains supported. |
| 2 | **Booking and diagnosis ownership** | Member 2 owns both in T2.7, 9 effort points. |
| 3 | **Practice session shape** | Follow the existing frontend: five questions per session, retries per question, and points that distinguish correct first tries. Record each response/retry as an `Attempt`; finalize the assignment when the five questions are complete. |
| 4 | **Assessment and note access** | Assessments: parent and linked professionals. Medical notes: linked doctors only. |
| 5 | **Token strategy** | Short-lived access tokens plus rotating, revocable refresh tokens; login is rate-limited and returns 429 on throttling. |
| 6 | **Repository interfaces** | Repository interfaces live in `Domain/Interfaces`; `IApplicationDbContext` stays in Application. |
| 7 | **Password policy** | Require at least 8 characters with upper, lower, digit, and special character; email is unique. |
| 8 | **Community posting rights** | Parent posts require a confirmed diagnosis for that difficulty. Verified professionals can read and comment. Children cannot access the community. |
| 9 | **Child-data retention and legal review** | Store documents privately with authorized downloads only. Before launch, approve consent, retention/deletion, processor and hosting, and cross-border transfer practices against Egypt's Personal Data Protection Law 151/2020 and Executive Regulations (Decree 816/2025); obtain local legal review. |

**Assumptions used in this document:** base URL port 5176 from `launchSettings.json`; frontend dev origin `http://localhost:5173` (Vite default); booking, diagnosis, refresh, file upload, streak, community and parent quiz endpoints are proposed contracts attached to README tasks; sample data uses the same Arabic labels as the frontend. Child data is sensitive under Egypt's Personal Data Protection Law 151/2020; before launch, finalize consent, purpose, retention/deletion, hosting and transfer decisions against the law and Executive Regulations (Decree 816/2025) with local legal review.
