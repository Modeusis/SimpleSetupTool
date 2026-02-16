# Simple Setup Tool

A lightweight Editor tool designed to standardize and speed up the setup of new Unity projects. This tool automates the tedious process of importing common dependencies and organizing the project directory.

## Features

### 📦 1. Auto-Import Base Packages
Automatically installs a curated list of essential packages via the Unity Package Manager (UPM) and Git:
* **Addressables** (`com.unity.addressables`) - For efficient asset management.
* **UniTask** - Provides an efficient allocation-free `async/await` integration for Unity.
* **NuGetForUnity** - A NuGet client for Unity to manage DLL dependencies.

### 📂 2. Folder Structure Standardization
Generates a clean directory hierarchy and cleans up the default project root:
* Creates a `_Project` root folder to separate your source files from third-party assets.
* Generates standard subfolders: `Animation`, `Art`, `Materials`, `Prefabs`, `Scripts/Tests`.
* **Auto-Cleanup**: Moves default folders (`Scenes`, `Settings`, `InputSystem_Actions`) into `_Project`.
* **Bloat Removal**: Deletes default `TutorialInfo` folders and `Readme` assets.

## Installation

You can install this package directly via the Unity Package Manager using the Git URL.

1. Open Unity.
2. Go to **Window > Package Manager**.
3. Click the **+** button and select **Add package from git URL...**
4. Enter the URL of this repository: https://github.com/Modeusis/SimpleSetupTool.git

Once installed, two new menu items will appear under **Tools > Setup**:

1. **Tools > Setup > Import Base Packages**
* *Click this first to queue the installation of Addressables, UniTask, and NuGet.*
2. **Tools > Setup > Create Base folders**
* *Click this to generate the folder structure and move existing default assets to their correct locations.*