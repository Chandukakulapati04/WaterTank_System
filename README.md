# WATER TANK CONTROL SYSTEM

This project simulates a **Water Tank Control System** using **RSLogix 500 PLC Logic** and an **AdvancedHMI interface** built in **VB.NET**, communicating via **OPC**.

---

## 🔧 System Overview

The system manages the filling and discharge of a water tank using:
- A **pump** to fill the tank
- A **discharge valve** to supply water to users
- Level detection switches and alarms for safe operation

The logic is implemented in the **PLC program (`.RSS` file)**. The **HMI is built using AdvancedHMI** to visualize and interact with the system.

---

## ⚙️ Control Logic Description

### Sensors Used:
- **Low Level Switch**
- **High Level Switch**
- **Low-Low Level Switch** (Alarm)
- **High-High Level Switch** (Alarm)

---

### Operation Flow:

- **Startup State**:
  - **Discharge valve** is **open** to allow water supply.

- **When Low Level is Detected**:
  - A **10-second timer** starts to debounce turbulence.
  - After 10 seconds:
    - **Discharge valve closes**
    - **Pump turns ON** to fill the tank

- **When High Level is Detected**:
  - A **10-second timer** starts.
  - After 10 seconds:
    - **Pump turns OFF**
    - **Discharge valve opens** to resume water supply

---

### Safety & Alarm Logic:

- **Low-Low Level Detected**:
  - Indicates **Low Level switch failure**
  - After **5 seconds**:
    - **Alarm is triggered**
    - **Discharge valve is closed** to prevent emptying

- **High-High Level Detected**:
  - Indicates **High Level switch failure**
  - After **5 seconds**:
    - **Alarm is triggered**
    - **Pump is stopped** to prevent overflow

---

## 🗂️ Project Contents

- `DIG_TANK_ALARMS.rss` — 💡 **Main PLC Program file** (written in RSLogix 500)
- `WATER TANK.vb` — HMI main form (created using AdvancedHMI)
- `WATER TANK.Designer.vb`, `.resx` — HMI layout & resources
- `AdvancedHMIControls/`, `AdvancedHMIDrivers/`, etc. — AdvancedHMI libraries
- `AdvancedHMI.vbproj` — Visual Studio project file

---

## ▶️ How to Run

1. **Open `DIG_TANK_ALARMS.rss`** in **RSLogix 500**, load to emulator or PLC.
2. Ensure **RSLinx Classic OPC** is properly configured and running.
3. Open the solution (.sln) and `WATER TANK.vb` in **Visual Studio**.
4. Run the HMI — it communicates with the PLC via **OPC**.
5. Interact and monitor the water tank system in real time.

---

> 🔎 For full control logic, open the `DIG_TANK_ALARMS.rss` file in **RSLogix 500**.

Cheers :)
