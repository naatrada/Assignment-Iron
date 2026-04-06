# 📱 OldPhonePad - C# Implementation

## 📌 Overview

This project implements a solution for converting input sequences from an old mobile phone keypad into text.

Each numeric key maps to a set of characters, and repeated presses cycle through those characters. The system processes input step-by-step and produces the final output when the send key (`#`) is encountered.

---

## 🔧 Supported Behavior

* Multi-press input:

  * `2 → A`
  * `22 → B`
  * `222 → C`
* Different keys automatically form new characters:

  * `23 → AD`
* Space (`" "`) is used as a pause to separate characters from the same key:

  * `2 2 → AA`
* Backspace (`*`) removes the last character
* `#` indicates the end of input

---

## 🧠 Key Mapping

| Key | Letters |
| --- | ------- |
| 2   | ABC     |
| 3   | DEF     |
| 4   | GHI     |
| 5   | JKL     |
| 6   | MNO     |
| 7   | PQRS    |
| 8   | TUV     |
| 9   | WXYZ    |

---

## ▶️ Example Usage

```csharp
PhonePadProcessor.OldPhonePad("33#");                 // E
PhonePadProcessor.OldPhonePad("227*#");               // B
PhonePadProcessor.OldPhonePad("4433555 555666#");     // HELLO
PhonePadProcessor.OldPhonePad("8 88777444666*664#");  // TURING
```

---

## ⚙️ How to Run

```bash
cd OldPhonePad
dotnet run
```

---

## 🧩 Implementation Details

The solution uses:

* A dictionary to map numeric keys to character sets
* A sequence buffer to track repeated key presses
* A commit mechanism to convert key sequences into characters
* Clear handling of special characters (`*`, `" "`, `#`)

Key logic includes:

* Detecting when a sequence should be committed
* Cycling characters using modulo logic
* Applying backspace safely
* Validating input to prevent unsupported characters

---

## ⚠️ Assumptions

* Input will always end with `#`
* Only digits `2–9`, space (`" "`), `*`, and `#` are valid inputs
* The behavior of key `0` is not explicitly defined in the assignment
* In traditional keypads, `0` represents a space, but in this implementation:

  * Space is already used to indicate a pause
  * To avoid ambiguity, key `0` is treated as unsupported input
  * An `ArgumentException` is thrown if `0` is used

---

## 💡 Design Considerations

* Focused on readability and maintainability
* Clear separation between sequence handling and output logic
* Defensive programming with input validation
* Designed to be easily testable (used with xUnit test suite)

---

## 🚀 Future Improvements

* Support configurable keypad layouts
* Improve performance for very long inputs
* Add logging or debugging utilities
* Extend support for additional input behaviors

---

## 👩‍💻 Author

Natrada Sittikorn
