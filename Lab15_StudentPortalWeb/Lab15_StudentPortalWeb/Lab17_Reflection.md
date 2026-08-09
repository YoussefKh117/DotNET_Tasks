# Reflection - Lab 17

## 1. Lab ID and Derived Values

My Lab ID is: 35

Calculations:

MIN_GPA_EDIT = 2.0 + (LabID % 5) * 0.3  
= 2.0 + (35 % 5) * 0.3  
= 2.0 + (0) * 0.3  
= 2.0  

MAX_YEAR_EDIT = (LabID % 3) + 2  
= (35 % 3) + 2  
= (2) + 2  
= 4  

---

## 2. Validation Flow (Order of Execution)

Bad input can be rejected in three places, in this order:

1. Client-side validation (in the browser)  
   - Using asp-validation-for and JavaScript  
   - Prevents submission before reaching the server  

2. Server-side model validation (ModelState)  
   - Using Data Annotations like [Required], [Range], [MaxLength]  
   - Checked using ModelState.IsValid  

3. Custom validation in controller (Part D)  
   - Manual checks like:
     - GPA minimum
     - Year maximum  
   - Adds errors using ModelState.AddModelError()  

My Part D change is in the **controller (server-side custom validation)**.

---

## 3. Why F5 Does NOT Duplicate After Save

After submitting the form, the browser does not stay on the POST request.

Instead, it receives a redirect response and automatically performs a GET request to the Index page.

So:

- The last request becomes a GET request  
- When pressing F5, the browser repeats only the GET request  
- It does NOT resend the POST request  

That is why no duplicate row is created.

---

## 4. Required / MaxLength vs Range

Similarity:  
- All are written as Data Annotations on model properties  
- All participate in ModelState validation  

Difference:  
- [Required] and [MaxLength]:  
  - Affect the database schema (e.g., NOT NULL, column length)  

- [Range]&#58;  
  - Does NOT affect the database  
  - Only validates values at runtime  