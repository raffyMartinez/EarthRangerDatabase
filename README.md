# EarthRanger Database

A Windows Presentation Foundation (WPF) desktop GIS application built with C# and **MapWinGIS 5.3 (32-bit)**.

---

## Prerequisites

Because MapWinGIS is a native COM/ActiveX control rather than a standalone NuGet package, you must install and register it on your machine before building or running this project.

1. **Operating System:** Windows 10 or Windows 11
2. **IDE:** Visual Studio 2019 or Visual Studio 2022 with the **.NET desktop development** workload installed
3. **MapWinGIS 5.3 (32-bit / Win32):** Download and run the official **32-bit** installer from the [MapWinGIS GitHub Releases](https://github.com) page:
   * Look for **`MapWinGIS-only-v5.3.0-Win32.exe`** (or the matching `Win32` / 32-bit 5.3 build).
   * **Important:** You **must** use the **32-bit (`Win32`)** version for development and debugging—the 64-bit version will not work in the Visual Studio designer/debug environment.
   * *Note: Running the installer automatically registers `MapWinGIS.ocx` in the Windows Registry and installs the required Visual C++ Redistributable.*

---

## Getting Started

### 1. Clone the Repository
```bash
git clone https://github.com[your-username]/[your-repo-name].git
cd [your-repo-name]
```

### 2. Open the Solution in Visual Studio
Open `[YourSolutionName].sln` in Visual Studio.

### 3. Verify Platform Target (`x86`)
In the top Visual Studio toolbar:
* Set the **Solution Configuration** to `Debug` (or `Release`).
* Set the **Solution Platform** explicitly to **`x86`** (do **not** use `x64` or `Any CPU`, as it will trigger a `COMException` at runtime).

### 4. Restore NuGet Packages & Build
1. Go to **Tools → NuGet Package Manager → Manage NuGet Packages for Solution...** (or right-click the Solution and select **Restore NuGet Packages**).
2. Press **Ctrl + Shift + B** (or **Build → Build Solution**) to compile the project.
3. Press **F5** to run and debug the application.

---

## Troubleshooting

### `COMException: Class not registered` (REGDB_E_CLASSNOTREG)
This error occurs when the application's CPU architecture does not match the installed MapWinGIS version.
* **Fix 1:** Confirm that you installed the **32-bit (`Win32`)** version of MapWinGIS 5.3, **not** the `x64` version.
* **Fix 2:** Confirm that Visual Studio's active platform dropdown is set to **`x86`** (not `x64` or `Any CPU`).

### Yellow Warning Icon on `AxInterop.MapWinGIS` or `Interop.MapWinGIS`
If Visual Studio cannot find the COM Interop assemblies:
1. Expand **References** in **Solution Explorer** and delete the broken `Interop.MapWinGIS` / `AxInterop.MapWinGIS` entries.
2. Right-click **References → Add Reference...**
3. Select the **COM** tab on the left, search for **MapWinGIS Control**, check the box, and click **OK**.
4. Rebuild the solution.

### Missing API Keys or Local Data Paths *(Optional)*
*(Remove this section if your app does not use external tile APIs or local sample files.)*
* If using custom map tile providers (such as Google Map Tiles), add your API key in `App.config` / your settings file before running.

## Dcoumentation
Read the full documentation in the [User Guide](docs/index.md).
