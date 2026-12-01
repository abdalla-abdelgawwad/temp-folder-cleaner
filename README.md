# Temp Folder Cleaner

A C# console utility that cleans the Windows temp folder and reports how much space was freed, with a popup notification.

Built as Assignment 05 of the KAITECH BIM Application Development & Programming Diploma.

## Features

- Recursively calculates the size of a folder, including all subfolders
- Reads the free space on drive C:
- Rounds and formats byte sizes into readable units (KB, MB, GB)
- Deletes every file and folder inside the temp folder
- Shows a popup notification with the freed space and remaining free space

## Tech stack

- C#
- .NET Framework 4.8.1
- System.IO (Directory, DriveInfo)

## Getting started

1. Clone the repository:
   ```
   git clone https://github.com/abdalla-abdelgawwad/temp-folder-cleaner.git
   ```
2. Open the solution in Visual Studio.
3. Build and run.

## What I learned

- Recursive file-system traversal
- Working with drives and storage metrics
- Formatting raw byte values for users
