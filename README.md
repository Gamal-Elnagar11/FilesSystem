# File Search Utility 🔍

A simple yet efficient C# console application designed to search for a specific keyword across all `.txt` files within a designated directory.

### 🚀 Features
* **Directory Traversal:** Automatically scans all text files in the provided path.
* **Pattern Matching:** Searches for specific keywords within file content.
* **Performance Tracking:** Measures and displays the execution time in both milliseconds and seconds.
* **User-Friendly:** Simple command-line interface for quick searches.

### 🛠 Technologies Used
* **C# (.NET)**
* **System.IO:** Used for file and directory handling.
* **System.Diagnostics:** Used for measuring execution time.

### 📋 How to use
1. Run the application.
2. Enter the full path of the folder you want to search.
3. Enter the word or phrase you are looking for.
4. The program will display the total count of occurrences and list the lines where the word was found, along with the performance metrics.

### 💡 Future Improvements
* Add support for searching in different file extensions (e.g., .csv, .log).
* Enable recursive search in subdirectories using `SearchOption.AllDirectories`.
