# Lab 18 Reflection

## Lab Information

- Lab ID: 35
- Project: Lab15_StudentPortalWeb
- CHIP_YEAR: 4
- CHIP_LABEL: Final
- Student: Youssef

---

## Part B — Custom Tag Helpers

Implemented two custom Tag Helpers:

### YearChipTagHelper

The `year-chip` Tag Helper receives the student's year through the `For` property.

For Year 4, it displays:

`Final`

For other years, it displays:

`Year X`

The generated output is a Bootstrap badge.

### GpaBadgeTagHelper

The `gpa-badge` Tag Helper receives the GPA through the `For` property.

The GPA is classified into:

- First: GPA >= 3.5
- Second: GPA >= 3.0 and GPA < 3.5
- Pass: GPA < 3.0

The result is rendered as a Bootstrap badge.

---

## Part C — Partial Views

Created reusable partial views:

- `_StudentRow.cshtml`
- `_StudentCard.cshtml`

`_StudentRow` is used to render a single student inside student lists.

`_StudentCard` is used by the Details page to display a student's information.

---

## Routing

The application supports:

- `/students`
- `/students/{id}`
- `/students/year/{year}`
- `/students/honours/{band}`
- `/students/search?name=...`

The Year route uses an integer range constraint from 1 to 4.

The Honours route uses a custom `honourBand` route constraint.

Allowed honour bands are:

- first
- second
- pass

---

## Edit Feature

The Students Roster contains an Edit button for every student.

The Edit page allows updating:

- Full Name
- Year of Study
- GPA
- Email

After a successful update, the user is redirected back to the Students Roster.

---

## Testing

The following routes were tested successfully:

- `/students`
- `/students/year/2`
- `/students/honours/first`
- `/students/honours/second`
- `/students/honours/pass`
- `/students/search?name=a`

Invalid routes were also tested to verify route constraints.

---

## Conclusion

Lab 18 was completed by extending the existing Student Portal application with custom Tag Helpers, reusable Partial Views, route constraints, routing patterns, search functionality, and the existing Edit feature.

Lab ID: 35

CHIP_YEAR: 4

CHIP_LABEL: Final

Rendered by Youssef.