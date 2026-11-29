# Shchenok 🐶

A harmless, self-contained **VB.NET Windows Forms** desktop prank built in Visual Studio 2022 (targeting **.NET Framework 4.7.2**) and inspired by classic retro mock-malware theater—starring my own dog!

> **⚠️ 100% Harmless:** `Shchenok.exe` does **not** delete, modify, or encrypt any files, touch the Windows Registry, require administrator elevation (`asInvoker`), or make network connections. Everything is purely graphical WinForms theater, and you can exit immediately at any time by pressing **`F7`**.

---

## 📥 Download

Grab the standalone executable directly from the Releases page (no installer or extra dependencies required on Windows 10/11):

**[Download Shchenok v1.0](https://github.com/cuh-b/Shchenok/releases/download/software/Shchenok.exe)**

---

## 🛠️ What VB.NET Learners Can Study Here

This project is open source under the **MIT License** so anyone learning **VB.NET** and **Windows Forms** can explore practical desktop concepts with zero third-party libraries:

* **Multi-Form Chaining & Modal Dialogs:** Locking parent forms cleanly across multiple Windows Forms using `.ShowDialog(Me)`.
* **Win32 API Interop (`DllImport`):** Registering a system-wide **`F7`** emergency exit hotkey via `user32.dll` (`RegisterHotKey` / `UnregisterHotKey`) and handling `WM_HOTKEY` in `WndProc`.
* **Dynamic Auto-Height Word Wrapping:** Measuring wrapped text height with `TextRenderer.MeasureText(..., TextFormatFlags.WordBreak)` and resizing `ClientSize` dynamically.
* **Async Timers & Process Automation:** Using `Async`/`Await` with `Task.Delay`, `ProcessStartInfo`, and `SendKeys.SendWait` without freezing the UI thread.
* **Native Win32 Styling:** Using `FlatStyle = System` and embedded `My.Resources` assets in **.NET Framework 4.7.2**.

---

## 🧰 Built With

* **Language & Framework:** Visual Basic .NET (`.NET Framework 4.7.2`) in Visual Studio 2022
* **Artwork & Mascot:** Paint.NET + BoltBait’s Plugin Pack
* **Icon Packing:** Custom multi-resolution `.ico` (`16x16` to `256x256`)

---

## 📄 License

Released under the [MIT License](LICENSE) — © 2026 Den Ribikauskas.
