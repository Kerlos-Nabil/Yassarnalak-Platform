# Notifications System Overview

## 1. User & Frontend Experience (How It Appears & Works for the User)

From the user's perspective (Parent, Specialist, Doctor, or Admin), the notification system appears as a **notification bell** in the app header:

1. **Unread Badge (`#74`)**:
   - When the user logs in or navigates through the app, the frontend calls `GET /api/notifications/unread-count` and displays the `count` as a badge on the bell icon (e.g., `3`). If `count` is `0`, no badge is shown.
2. **Opening the Notification Inbox (`#73`)**:
   - Clicking the bell icon opens a dropdown or notifications page that calls `GET /api/notifications` (with optional `unreadOnly=true` filter and `page`/`pageSize` pagination).
   - Notifications are shown **newest first**, displaying the `title`, `message`, `createdAt` timestamp, and visual unread styling when `isRead` is `false`.
3. **Clicking a Notification (`#75`)**:
   - When the user clicks an unread notification, the frontend calls `POST /api/notifications/{id}/read`, updates the item's state to read (`isRead: true`), decrements the bell badge, and—if `targetType` and `targetId` are present—navigates the user directly to the related page (e.g., the assigned exercise).
4. **Mark All as Read (`#76`)**:
   - Clicking **"Mark all as read"** calls `POST /api/notifications/read-all`, marks all unread items as read in one action, and resets the bell badge to `0`.

---

## 2. How the Notification System Works (Backend)

The Notifications feature provides an in-app notification inbox for any authenticated user (`Parent`, `Specialist`, `Doctor`, `Admin`, etc.).

### Architecture & Data Flow
- **Domain (`Yassarnalak.Domain`)**:
  - `Notification` entity stores `Id`, `UserId`, `Type` (`NotificationType` enum), `Title`, `Message`, optional `TargetType` / `TargetId` (for deep-linking to the related resource), `IsRead`, `CreatedAt`, and `ReadAt`.
  - `Notification.MarkAsRead()` sets `IsRead = true` and records `ReadAt`.
- **Infrastructure (`Yassarnalak.Infrastructure`)**:
  - `ApplicationDbContext.Notifications` maps to the `notification` table with `NotificationConfiguration`.
- **Application (`Yassarnalak.Application`)**:
  - `INotificationService` / `NotificationService` handles all read/mark-read operations.
  - Every query and update is scoped by `OwnedBy(userId)` (`WHERE user_id = @userId`), ensuring users can only access their own notifications.
- **API (`Yassarnalak.API`)**:
  - `NotificationsController` (`[Route("api/notifications")]`, `[Authorize]`) extracts the caller's ID from `ClaimTypes.NameIdentifier` in the JWT and delegates to `INotificationService`.
  - All responses are wrapped in `ApiResponse<T>`.

---

## 2. How Other Features Use It

Other features (such as **Assignments**, **Sessions**, **Progress/Reports**, etc.) trigger notifications when an event occurs for a user:
1. Create a `Notification` entity with:
   - `UserId`: the recipient's user ID
   - `Type`: a `NotificationType` value (e.g., `ExerciseAssigned`)
   - `Title` & `Message`: localized/user-facing text
   - `TargetType` & `TargetId`: optional reference (e.g., `"assignment"`, `<assignmentId>`) so the frontend can navigate directly to the item when clicked
2. Persist it via `ApplicationDbContext.Notifications` (`SaveChangesAsync`).
3. Once saved, the notification automatically appears in the recipient's list (`#73`) and increments their unread badge (`#74`).

---

## 3. Notification Endpoints Reference

All endpoints require a valid **Bearer JWT** (`401 Unauthorized` if missing/invalid).

### Endpoint #73 — List Notifications
- **Method & Route**: `GET /api/notifications`
- **Purpose**: Retrieve a paginated list of the logged-in user's notifications, ordered newest first (`CreatedAt DESC, Id DESC`).
- **Inputs (Query String)**:
  - `unreadOnly` (`bool`, default `false`): When `true`, returns only unread notifications.
  - `page` (`int`, default `1`): Page number (values `< 1` are clamped to `1`).
  - `pageSize` (`int`, default `12`): Items per page (`<= 0` defaults to `12`; `> 50` is clamped to `50`).
- **Output (`200 OK`)**: `ApiResponse<PagedResult<NotificationDto>>` containing `items` (`id`, `type`, `title`, `message`, `targetType`, `targetId`, `isRead`, `createdAt`), `page`, `pageSize`, `totalCount`, `totalPages`.

### Endpoint #74 — Unread Count
- **Method & Route**: `GET /api/notifications/unread-count`
- **Purpose**: Get the count of unread notifications for the logged-in user (used for the notification bell badge).
- **Inputs**: None (uses JWT `NameIdentifier`).
- **Output (`200 OK`)**: `ApiResponse<UnreadCountDto>` containing `{ "count": <int> }`.

### Endpoint #75 — Mark One Notification as Read
- **Method & Route**: `POST /api/notifications/{id}/read`
- **Purpose**: Mark a single notification owned by the logged-in user as read (idempotent if already read).
- **Inputs (Route)**:
  - `id` (`Guid`): The notification ID (`{id:guid}` constraint).
- **Output (`200 OK`)**: `ApiResponse<NotificationDto>` with `isRead: true`.
- **Errors**: `404 Not Found` if the notification does not exist or belongs to another user.

### Endpoint #76 — Mark All Notifications as Read
- **Method & Route**: `POST /api/notifications/read-all`
- **Purpose**: Mark all unread notifications for the logged-in user as read in one call (idempotent; returns `0` if none are unread).
- **Inputs**: None (uses JWT `NameIdentifier`).
- **Output (`200 OK`)**: `ApiResponse<MarkAllReadResultDto>` containing `{ "updated": <int> }` (number of notifications marked as read).
