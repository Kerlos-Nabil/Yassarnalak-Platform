# Endpoints #36 to #48 — Simple Explanation

This document explains what each endpoint from **#36 to #48** does, what it takes, and how it relates to other entities in the **Yassarnalak Platform** (Exercise Templates, Authoring, Audio, Lifecycle, and Assignments).

---

## Entity Relationships Overview

- **`ExerciseTemplate`** → The blueprint/structure for an exercise (defines the type, fields, and rules).
- **`Exercise`** → Created by a **`Specialist`** from an `ExerciseTemplate`. Has a lifecycle: `draft` → `published` → `archived`.
  - Contains up to 5 **`ExerciseQuestion`** items, each with 2–4 **`ExerciseOption`** items.
  - Can optionally reference an uploaded/generated audio file (`audioFileId`).
- **`Assignment`** → Links a **published `Exercise`** to a **`Child`** (assigned by the `Specialist` who owns the exercise).
  - Has a status (`assigned` or `completed`) and will later link to `Attempt` for child answers (`isCorrect`).

---

## 1. Exercise Templates (T3.1)

### #36 — List Exercise Templates
- **Endpoint:** `GET /api/exercise-templates`
- **Access:** `Specialist`
- **What it takes:** Nothing (just the specialist's JWT token).
- **What it does:** Returns all available exercise templates that a specialist can use as a starting point to build a new exercise.
- **Entity relation:** Reads `ExerciseTemplate` records.

### #37 — Get Exercise Template Details
- **Endpoint:** `GET /api/exercise-templates/{id}`
- **Access:** `Specialist`
- **What it takes:** Template `id` in the URL path.
- **What it does:** Returns the full details and field definitions of a single template (or `404` if not found).
- **Entity relation:** Reads a single `ExerciseTemplate`.

---

## 2. Exercise Authoring & Library (T3.2 / T3.5)

### #38 — Create Exercise Draft
- **Endpoint:** `POST /api/exercises`
- **Access:** `Specialist`
- **What it takes:** `templateId`, `title`, and optional metadata/questions/audioText/privateNote.
- **What it does:** Creates a new `Exercise` in **`draft`** status owned by the logged-in specialist.
- **Entity relation:** Links the new `Exercise` to the **`Specialist`** (owner) and the chosen **`ExerciseTemplate`**.

### #39 — List Specialist's Exercises
- **Endpoint:** `GET /api/exercises`
- **Access:** `Specialist`
- **What it takes:** Optional query filters (such as status, skill area, level, search).
- **What it does:** Returns the specialist's own exercises (excluding `archived` exercises from the library list).
- **Entity relation:** Queries `Exercise` records owned by the logged-in `Specialist`.

### #40 — Get Exercise Details
- **Endpoint:** `GET /api/exercises/{id}`
- **Access:** `Specialist`
- **What it takes:** Exercise `id` in the URL path.
- **What it does:** Returns the full exercise (including its questions, options, `audioFileId`, and `privateNote`) if the logged-in specialist owns it; otherwise `404`.
- **Entity relation:** Reads `Exercise` along with its `ExerciseQuestion` and `ExerciseOption` children.

### #41 — Update Exercise
- **Endpoint:** `PUT /api/exercises/{id}`
- **Access:** `Specialist`
- **What it takes:** Exercise `id` in the URL path + updated fields (`title`, metadata, `questions`, `audioText`, `privateNote`).
- **What it does:** Updates the exercise's content. Rejects updates if the exercise is **`archived`** (`409 Conflict`) or not owned by the specialist (`404`).
- **Entity relation:** Updates `Exercise` and replaces/updates its `ExerciseQuestion` and `ExerciseOption` items.

### #42 — Preview Exercise
- **Endpoint:** `GET /api/exercises/{id}/preview`
- **Access:** `Specialist`
- **What it takes:** Exercise `id` in the URL path.
- **What it does:** Returns a child-facing preview of the exercise (hiding specialist-only fields like `privateNote` and correct-answer flags) so the specialist can see how it will look to a child.
- **Entity relation:** Reads `Exercise`, `ExerciseQuestion`, and `ExerciseOption` without exposing authoring-only data.

---

## 3. Publishing & Audio (T3.3)

### #43 — Publish Exercise
- **Endpoint:** `POST /api/exercises/{id}/publish`
- **Access:** `Specialist`
- **What it takes:** Exercise `id` in the URL path + `{ "audioSource": "none" | "upload" | "generate" }`.
- **What it does:** Validates that the exercise is complete (required fields, 5 questions, 2–4 options per question with exactly 1 correct answer, skill area, and level) and transitions its status from `draft` to **`published`** so it can be assigned to children.
- **Entity relation:** Updates `Exercise.Status` to `Published` (and attaches/validates audio when `upload`/`generate` is enabled).

### #44 — Upload Exercise Audio
- **Endpoint:** `POST /api/exercises/{id}/audio`
- **Access:** `Specialist`
- **What it takes:** Exercise `id` in the URL path + `multipart/form-data` with a `file` field (`.mp3`, `.wav`, or `.m4a`, max 5 MB).
- **What it does:** Validates the file's extension, content type, size, and actual file bytes, stores it via `IFileStorageService`, saves the returned `audioFileId` on the exercise, and deletes any previously attached audio file. Rejects `archived` exercises (`409`).
- **Entity relation:** Updates `Exercise.AudioFileId` and interacts with **File Storage** (`IFileStorageService`).

---

## 4. Exercise Lifecycle (T3.5)

### #45 — Duplicate Exercise
- **Endpoint:** `POST /api/exercises/{id}/duplicate`
- **Access:** `Specialist`
- **What it takes:** Exercise `id` in the URL path (works on `draft`, `published`, or `archived`).
- **What it does:** Creates a brand-new **`draft`** copy of the exercise titled `"<original title> (نسخة)"` with deep-copied questions, options, metadata, `audioText`, and `privateNote` (without copying `audioFileId`). Returns `201 Created`.
- **Entity relation:** Creates a new `Exercise` (with new `ExerciseQuestion` and `ExerciseOption` rows) owned by the same `Specialist` and `ExerciseTemplate`.

### #46 — Archive Exercise
- **Endpoint:** `POST /api/exercises/{id}/archive`
- **Access:** `Specialist`
- **What it takes:** Exercise `id` in the URL path.
- **What it does:** Marks the exercise as **`archived`** (idempotent — calling it again still returns `200 OK`). Archived exercises are hidden from the library (`#39`) and cannot be edited (`#41`), published (`#43`), have audio uploaded (`#44`), or be newly assigned (`#47`), while existing assignments and past results remain intact.
- **Entity relation:** Updates `Exercise.Status` to `Archived` without deleting existing `Assignment` records.

---

## 5. Assignments (T3.4)

### #47 — Assign Exercise to Children
- **Endpoint:** `POST /api/exercises/{id}/assign`
- **Access:** `Specialist`
- **What it takes:** Exercise `id` in the URL path + `{ "childIds": ["..."] }` (1–50 child IDs).
- **What it does:** Verifies the specialist owns the exercise (`404` otherwise), that the exercise is **`published`** (`409` if draft/archived), and that **every** child is linked to the specialist (`403` listing unlinked IDs if any fail). Creates one `Assignment` per child in a single transaction and returns `201 Created`.
- **Entity relation:** Creates **`Assignment`** records linking the **`Exercise`** to each **`Child`** (verified via `IChildAccessChecker`).

### #48 — Get Assignments of a Child
- **Endpoint:** `GET /api/children/{childId}/assignments?status=`
- **Access:** `Parent` (own child) or `Specialist` / `Doctor` (linked child)
- **What it takes:** `childId` in the URL path + optional `status` query filter (`assigned` or `completed`).
- **What it does:** Checks access (`404` if a parent does not own the child; `403` if a professional is not linked to the child) and returns the child's assignments newest-first with `{ assignmentId, exerciseId, title, status, assignedAt, completedAt, isCorrect }`.
- **Entity relation:** Reads **`Assignment`** joined with **`Exercise`** (for `title` only, never `privateNote`) and **`Child`** access rules (`IChildAccessChecker`).
