# Shchenok 🐶

A harmless, self-contained **VB.NET Windows Forms** desktop prank built in Visual Studio 2022 (targeting **.NET Framework 4.7.2**) and inspired by classic retro mock-malware theater—starring my own dog!

> **⚠️ 100% Harmless:** `Shchenok.exe` does **not** delete, modify, or encrypt any files, touch the Windows Registry, require administrator elevation (`asInvoker`), or make network connections. Everything is purely graphical WinForms theater, and you can exit immediately at any time by pressing **`F7`**.

---

## 📥 Download

Grab the standalone executable directly from the Releases page (no installer or extra dependencies required on Windows 10/11):

* **[Download Shchenok.exe (v1)]([https://github.com](https://github.com/cuh-b/Shchenok/releases/download/software/Shchenok.exe))**

---

## 🎬 How It Works

1. **The Starter Window (`Form1`):** Greets you with a custom banner of my dog and a *"Continyoo"* button.
2. **Fake Archive Lockout (`Form2`):** Opens a modal password prompt (`0/2 attempts`). Any password counts as incorrect; after 2 attempts, the main show begins.
3. **Borderless Fullscreen Takeover (`Form3`):** Switches to a pitch-black borderless fullscreen window (`Alt + F4` disabled, global **`F7`** kill-switch active) with a 10-second countdown.
4. **Dynamic Message Sequence & Self-Destruct (`Form4`):** Cycles through 9 messages every 5 seconds while dynamically resizing the dialog height to fit each line, then launches `cmd.exe` in `C:\Windows\System32` and types out a self-destruct command (`taskill` → 4-second pause → `taskkill /f /im shchenok.exe`) to close itself cleanly.

---

## 🛠️ What VB.NET Learners Can Study Here

This project is open source under the **MIT License** so anyone learning **VB.NET** and **Windows Forms** can explore practical desktop concepts with zero third-party libraries:

* **Multi-Form Chaining & Modal Dialogs:** Using `.ShowDialog(Me)` to lock parent forms cleanly across `Form1` → `Form2` → `Form3` → `Form4`.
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
