# WordSteps
A three-page Turkish-to-English vocabulary trainer for Windows, using C#, .NET 10 MAUI and CommunityToolkit.Mvvm.

## Run in Visual Studio 2026
1. Extract the whole ZIP into a short path such as C:\CET301. Keep all subfolders together.
2. Install the .NET 10 SDK and .NET Multi-platform App UI development workload with Windows support using Visual Studio Installer if needed.
3. Open WordSteps.slnx. Let NuGet restore the packages. The first restore needs internet access.
4. Select Windows Machine and press F5. Maximise the window for presenting.
5. For a build-only check, run this command in a terminal inside the WordSteps folder.

    dotnet build WordSteps.csproj -f net10.0-windows10.0.19041.0

If restore fails, check the NuGet package source and network. For missing workloads check dotnet workload list and the Visual Studio Installer. Look at the first Build Output error before changing code. A generated field warning such as MVVMTK0045 concerns AOT compatibility. This project uses a normal unpackaged debug build.

## Read in this order
Open the companion presentation guide, then Models/Word.cs, Views/DeckPage.xaml, ViewModels/DeckViewModel.cs and ViewModels/QuizViewModel.cs. The Windows startup files are boilerplate.

## Manual checks
- Fresh start shows kitap, okul and kalem. A blank entry or duplicate prompt must leave the list unchanged.
- Add elma / apple. Submit book, school, pen and apple. Press Finish round. Expect 3/4 and kalem = pencil on Results.
- Copy the latest result and paste into a text editor. Reopen the app and verify the history.
- A blank quiz answer should leave you on the current word. A checked answer cannot score twice.
- Start a round and add another word on My words. The active round keeps its old length. The next round includes the change.
- Removing a word is immediate. If you remove every word, starting a quiz should ask you to add one. Add a word to continue.

## Scope
The app saves the lists in study.json under FileSystem.AppDataDirectory. Only finished rounds are recorded. Edits to the list apply to future rounds. Small synchronous file operations keep this classroom example short. Run a single instance. The clipboard action is asynchronous. There is one accepted answer per word. No database, account or Git setup is needed.
