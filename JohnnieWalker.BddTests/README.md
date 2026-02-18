# JohnnieWalker.BddTests

SpecFlow BDD tests for https://www.johnniewalker.com/en-gb

Run tests (from the `JohnnieWalker.BddTests` folder):

```powershell
dotnet test
```

Notes:
- This project uses WebDriverManager to provision ChromeDriver.
- It uses explicit waits only and disables implicit waits.
- Do not attempt to bypass CAPTCHA or anti-bot protections.
