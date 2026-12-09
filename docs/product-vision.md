# Product Vision: Resurskollen

## 1. Target Audience & Problem Statement
**Target Audience:** People wanting to rent equipment.

**Problem:** The target audience does'nt own their own equipment.

## 2. Core Functionality (MVP)
By the end of the course, the application will support the following end-to-end flow:

1. **Catalog:** A list view displaying available equipment with basic details (name, category, status).
2. **Detail View:** A dedicated page for a specific item showing its description, specifications, and current status.
3. **Loan Request Form:** A form on the detail page where a visitor can enter their contact information, desired loan dates, and purpose.
4. **Server Validation:** Backend validation ensuring required fields are filled out correctly (e.g., valid email format, end date is after start date).
5. **Database:** Persisting the equipment catalog and saving submitted loan requests in a database.
6. **Confirmation:** A clear confirmation message/view shown to the user once their request has been successfully saved.

*Note: A submitted loan request is strictly a request, not an automatic booking.*

## 3. Out of Scope (What we will NOT build now)
To keep the project focused and deliverable within the course timeframe, we are excluding the following:

- **Automatic Booking & Conflict Checking:** The system will not automatically reserve items, block dates on a calendar, or prevent overlapping loan requests.
- **User Authentication & Login:** Visitors will not create accounts or log in; they will simply submit their details via the request form.
- **Admin Dashboard & Approval Workflow:** There will be no UI for administrators to approve, reject, or manage incoming requests (requests are only stored in the database).
- **Email Notifications:** No automated confirmation emails will be sent upon form submission.

## 4. Open Questions & Uncertainties
**User Expectations (UX):** How do we clearly communicate in the UI that submitting the form is strictly a request—not a guaranteed booking—so visitors don't mistakenly assume the equipment is automatically reserved?
**Handling Unavailable Items:** Should items currently marked as "Checked out" still allow visitors to submit a loan request for future dates, or should the request form be hidden/disabled until the item is back in stock?
