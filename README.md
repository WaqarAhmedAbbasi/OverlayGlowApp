# Floating Glow Overlay – WPF (.NET 8)

## Overview
A small WPF application that displays an **always-on-top floating overlay icon** with a smooth **glow/pulse animation**.  
Inspired by mic indicators in AI desktop apps, it uses **Lottie JSON** for animation and runs efficiently with minimal CPU/GPU usage.  

---

## Features
- **Overlay Window**
  - Frameless, transparent background
  - Always-on-top
  - Draggable by mouse
  - Optional edge-snap behavior  

- **Glow Animation**
  - Loads Lottie JSON animation over base icon
  - Smooth looping without flicker
  - Toggle animation start/stop
  - Lightweight CPU/GPU usage  

- **Assets**
  - `overlay-glow.json` – glow animation
  - `mic-icon.png` – base overlay icon
  - All assets embedded in project (no external dependencies)

---

## Tech Stack
- **Framework:** .NET 8 LTS, WPF/XAML  
- **Language:** C# 12  
- **Animation:** Lottie Web via WebView2 control  
- **IDE:** Visual Studio 2022  

---

## Usage
1. Run the application; the floating overlay icon appears.    
2. Start/stop the glow animation via the toggle control.  

---

## Implementation Notes
- **WebView2** renders the Lottie animation smoothly in WPF.  
- Transparent background achieved via `AllowsTransparency="True"` and `WindowStyle="None"`.  
- Animation loaded from embedded resources for standalone operation but somethig wrong with json.  
- Minimal system resource usage ensures smooth animation.

---
