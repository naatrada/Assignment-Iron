# 🧪 OldPhonePad Test Suite (xUnit)

## 📌 Overview

This project contains an automated test suite for the `OldPhonePad` implementation.

The tests are written using **xUnit** and are designed to validate correctness, robustness, and edge case handling of the input processing logic.

---

## 🧪 Test Coverage

A total of **42 test cases** are included, covering:

* ✅ Basic character selection
* ✅ Character cycling when key presses exceed available letters
* ✅ Multiple character sequences across different keys
* ✅ Pause handling using space (`" "`)
* ✅ Backspace behavior (`*`)
* ✅ Empty or effectively empty input
* ✅ Realistic user scenarios (e.g. full words like *HELLO*, *TURING*)
* ❌ Invalid inputs (unsupported characters)

---

## 🧪 Test Results

All automated tests passed successfully.

- Total tests: 42  
- Passed: 42  
- Failed: 0  

The test suite includes coverage for valid inputs, invalid inputs, edge cases, and realistic scenarios.

---

## 📂 Test Structure

The test suite is organized into two main classes:

### 1. `OldPhonePadValidInputTests`

Covers all valid and expected behaviors:

* Normal key input
* Character cycling
* Pause handling
* Backspace logic
* Multi-character scenarios

### 2. `OldPhonePadInvalidInputTests`

Covers invalid scenarios:

* Unsupported digits (e.g. `0`, `1`)
* Special characters (e.g. `@`, `!`)
* Non-numeric inputs

These tests ensure the system correctly throws exceptions for invalid input.

---

## ▶️ How to Run Tests

```bash
cd OldPhonePad.Tests
dotnet test
```

---

## 🧠 Testing Approach

The test design focuses on:

* **Behavior validation** — ensuring correct output for valid inputs
* **Boundary testing** — handling edge cases such as empty input or repeated backspaces
* **Negative testing** — verifying that invalid inputs are properly rejected
* **Real-world simulation** — using realistic input sequences to mimic user behavior

Each test uses a clear **Arrange–Act–Assert** structure to improve readability and maintainability.

---

## ⚠️ Assumptions

* Input always ends with `#`
* Space (`" "`) represents a pause between key presses
* Key `0` is treated as unsupported input
* Invalid inputs should throw an `ArgumentException`

---

## 💡 Design Notes

* Tests are written using `[Theory]` and `[InlineData]` for parameterized coverage
* Clear and descriptive test method names improve readability
* Separation of valid and invalid tests improves maintainability

---

## 🚀 Future Improvements

* Add integration tests
* Measure test coverage metrics
* Add performance tests for large inputs
* Integrate with CI/CD pipeline for automated validation

---

## 👩‍💻 Author

Natrada Sittikorn