# Assignment 5 – High Volume File Writing (Single Thread vs Async)

## Problem Statement
Write a program that performs the following:
- Write 10MB of binary data to a file using 50KB blocks
- Create 100 such files after execution
- Display "<Filename> Writing Completed" after each file is written
- Execute the program using:
  1. Single-threaded execution
  2. Multi-threaded execution using async/await
- Measure and display the time taken for both executions
- Ensure the UI/main thread is not blocked

---

## Description
This console application demonstrates high-volume file I/O operations in C# and compares performance between single-threaded execution and asynchronous, multi-task execution.

Binary data is written in fixed-size chunks (50KB) to simulate real-world streaming or large file generation scenarios.  
The application uses `Stopwatch` to measure execution time for both approaches.

---

## Key Features
- Writes 10MB binary data per file
- Generates 100 files automatically
- Uses 50KB buffered writes
- Displays completion status per file
- Compares single-thread vs async multi-task execution
- Measures execution time using `Stopwatch`
- Uses non-blocking async file I/O

---

## Technologies Used
- C#
- .NET Framework
- Asynchronous Programming (`async` / `await`)
- File I/O (`FileStream`)
- Task Parallel Library (TPL)
- `Stopwatch` for performance measurement

---

## How It Works
### Single Thread Execution
- Files are written one after another
- Each file must complete before the next begins

### Multi Thread Execution
- File write operations are executed in parallel using tasks
- All tasks are awaited using `Task.WhenAll`

---

## How to Run
1. Clone the repository
2. Open the solution in Visual Studio
3. Run the program
4. Observe console output and execution times

> Generated files are stored in the `OutputFiles` folder and are ignored by Git.

---

## Learning Outcomes
- Understanding buffered binary file writing
- Implementing async file I/O
- Using tasks for parallel execution
- Measuring performance differences
- Managing large I/O workloads safely

---

## Author
**Aishwarya M B**

GitHub: https://github.com/aishwaryamb1997-boop
