# Test Cases

## TC-AUTH-01 Authentication health check through the UI

**Priority:** P1
**Type:** Functional, negative, boundary, happy path
**Automation:** Automated: `LoginTests.Login_AuthHealthCheck_RejectsInvalidInputAndAcceptsValidCredentials`

**Preconditions:** A user is registered through the API with a random email and a 6 character password. The login page is open.

| # | Action | Expected result |
|---|--------|-----------------|
| 1 | Sign in with the correct email and the password plus an extra character | Toast "Invalid email or password" is visible; URL stays on /login. |
| 2 | Submit the form with empty email and password | "Enter a valid email" and "Password must be at least 6" are both visible. |
| 3 | Sign in with the correct email and only the first 5 characters of the password (minimum minus one) | "Password must be at least 6" is visible; URL stays on /login. |
| 4 | Sign in with the correct email and the full 6 character password (minimum) | User lands on the home page; the header shows the user's email and a Logout button. |

---

## TC-BOOK-01 Book tickets, verify seats and total, then cancel the booking

**Priority:** P1
**Type:** End-to-end hybrid (API setup, UI verification), boundary, negative
**Automation:** Automated: `BookingsTests.RegisterUser_ThenCreateEvent_EventIsCreatedSuccessfully`

**Preconditions:** EventHub UI and API reachable. No existing data needed.

| # | Action | Expected result |
|---|--------|-----------------|
| 1 | API: register a random user, log in, create an event (price 75, 100 seats) | Registration 201; event created with 201 and success true; id greater than 0; every field equals the request. |
| 2 | UI: log in with the new user, click Browse Events, search the event title | The event card with that exact title is visible. |
| 3 | Click Book Now on the card | URL ends with /events/{id}; the page heading is the event title. |
| 4 | Read the event details | Date, time (browser local time zone), venue and city equal the request; seats show "100 / 100 seats"; price per ticket shows "$75". |
| 5 | Boundary: check the ticket stepper, then click the minus button | Count is 1 and stays 1. |
| 6 | Negative: click Confirm Booking with an empty form | No "Booking Confirmed!" heading. Errors: "Name must be at least 2 chars", "Enter a valid email", "Enter a valid 10-digit phone". Seats still "100 / 100". |
| 7 | Select 3 tickets and fill name, the user's email and a 10 digit phone | Ticket count shows 3; breakdown contains "$75 × 3 ticket"; total shows "$225". |
| 8 | Click Confirm Booking, then reload the event page | Seats show "97 / 100 seats". |
| 9 | Click Bookings in the header | The booking card for the event is visible and contains "$225". |
| 10 | Click Cancel on that card and confirm in the dialog | The booking card for the event is no longer displayed (count 0). |
