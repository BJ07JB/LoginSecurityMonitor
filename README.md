# LoginSecurityMonitor

This project is a security monitoring tool, designed to load login attempts and detect suspicious activity.
The login attempts are loaded from a JSON file. They are analysed with a set of security rules, and may be reported as suspicious activity.

## Features
- Load the pre-installed login data from a JSON file. The program automatically skips and logs invalid records.
- Analyse activity with three security rules:
	- Success After Failure : A successful login straight after 3 or more consecutive failures.
	- Repeated Failed Logins : A user that had 3 or more failed login attempts.
	- High Volume IP: An IP Address with 10 or more login attempts.
- Search by username (Uses binary search) or IP address (uses linear search).
- Sort by username (Uses bubble sort), date/time or number of failed attempts (uses insertion sort).
- A security report which is shown on screen and saved to "report.txt"
- All key events and alerts recorded in "log.txt"

## Installation / How to Run
1. Open "LoginSecurityMonitor.sln" in Visual Studio.
2. Press F5. Choose option 1 and press "Enter" to load "Data\Logins.json".
	- Optional: Type: "Data\logins_invalid_records.json" OR "Data\logins_malformed.json"

## Design
- Uses Singleton Loggers
- Features custom exceptions called "InvalidLoginException" & "LoginFileException"
- Uses an observer "SecurityAnalyser" which notifies "IAlertObserver"s about each alert
- Has multiple interfaces "LoginSource" & "ISecurityRule" which allow fake implementation in tests
- Uses a factory "RuleFactory" that creates security rules by name

## Test Data
File : Expected Result
1. logins.json : 28 records, 5 alerts
2. logins_invalid_records.json : 2 loaded, 3 skipped
3. logins_malformed.json : Error message but circles back to the main menu

## Tests
- MSTest Tests in "LoginSecurityMonitor.Tests", run them with the TestExplorer
- Additionally, they run automatically on every push through Github Actions (".github/workflows/dotnet-ci.yml").