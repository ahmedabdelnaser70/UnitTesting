# 📘 Unit Testing Practice – xUnit & FakeItEasy

This repository contains practical examples of applying unit testing concepts in .NET using **xUnit** and **FakeItEasy**.  
The goal of this project is to apply what I learned about writing clean, structured, and maintainable unit tests.

---

## 🧪 Testing Framework: xUnit

The unit test project is built using **xUnit**, a popular testing framework for .NET.

It allows:
- Writing clean and readable test methods.
- Running automated tests easily.
- Structuring tests in a consistent and professional way.

---

## 🏷 Test Method Naming Convention

Test methods follow a clear and descriptive naming pattern:

```
MethodName_Condition_ExpectedResult
```

This makes the purpose of each test obvious without reading the implementation.

### Example:

```csharp
public void Schedule_WhenPatientIsNotRegistered_ArgumentExceptionThrown()
```

Meaning:
- **Schedule** → Method under test  
- **WhenPatientIsNotRegistered** → Condition  
- **ArgumentExceptionThrown** → Expected result  

This naming convention improves readability, maintainability, and clarity of test intent.

---

## 🔹 Arrange – Act – Assert

Every unit test is divided into three clear sections:

```csharp
// Arrange
// Prepare test data and dependencies

// Act
// Execute the method under test

// Assert
// Verify the expected result
```

- **Arrange** → Setup objects, inputs, and mocks.  
- **Act** → Call the method being tested.  
- **Assert** → Check if the result matches the expected outcome.  

This structure improves readability and makes tests easier to maintain.

---

## 🎭 Mocking with FakeItEasy

To isolate units and avoid real dependencies (like databases or external services), this project uses **FakeItEasy**.

### What is FakeItEasy?

**FakeItEasy** is a mocking library for .NET.  
It creates fake implementations of interfaces or classes so we can:

- Simulate dependencies.
- Control method return values.
- Verify that certain methods were called.
- Test logic in isolation.

Instead of calling real services, we create **fake objects**.

---

## 🔧 Common FakeItEasy Methods Used

### 1️⃣ Create a Fake Object

```csharp
var fakeService = A.Fake<IMyService>();
```

Creates a fake implementation of an interface.

---

### 2️⃣ CallTo()
Used to define behavior for a method call.

### 3️⃣ Returns()
Specifies what value should be returned when a method is called.

```csharp
A.CallTo(() => fakeService.GetData())
    .Returns("Test Data");
```

Meaning:  
When `GetData()` is called, return `"Test Data"`.

---

### 4️⃣ Ignored Parameters (A<T>.Ignored)

Used when the exact parameter value is not important.

```csharp
A.CallTo(() => fakeService.Save(A<int>.Ignored))
    .Returns(true);
```

Meaning:  
Accept any integer value as a parameter.

---

### 5️⃣ Verifying Calls

You can verify that a method was called:

```csharp
A.CallTo(() => fakeService.Save(1))
    .MustHaveHappened();
```

This ensures the method was actually executed.

---

## ✅ What This Project Demonstrates

- Writing simple and clear unit tests.
- Using a consistent and descriptive test naming convention.
- Structuring tests using Arrange–Act–Assert.
- Isolating dependencies using FakeItEasy.
- Controlling and verifying fake behaviors.
- Applying best practices for clean testing.

---

This project reflects practical application of unit testing concepts and clean test structure in real scenarios.
