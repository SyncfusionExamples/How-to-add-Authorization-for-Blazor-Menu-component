# How to Add Authorization for Blazor Menu Component

## Project Overview
This sample demonstrates how to display different menu items based on a user's role in a Blazor application. It uses the Syncfusion [Blazor Menu Bar](https://www.syncfusion.com/blazor-components/blazor-menu-bar) component and ASP.NET Core authorization to show role-specific navigation options.

The `user` and `admin` values are for demonstration only; this sample does not validate real credentials and is not production authentication.

## Features
- Uses the Syncfusion Blazor `SfMenu` component to render navigation items.
- Restricts access to the menu page to users with the `user` or `admin` role.
- Creates demo user roles from the account value submitted on the home page.
- Adds a user-specific menu item for the `user` role and an administration menu item for the `admin` role.

## Prerequisites
Ensure the following requirements are met before running this project:
- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- [Visual Studio 2026](https://visualstudio.microsoft.com/downloads/), or [Visual Studio Code](https://code.visualstudio.com/) with the C# Dev Kit extension

## Installation

### Clone the Repository
Clone the repository:
```bash
git clone https://github.com/SyncfusionExamples/How-to-add-Authorization-for-Blazor-Menu-component.git
```

### Run the Application
**Visual Studio 2026**

1. Open the cloned repository folder.
2. Open the project file:

   `BlazorApp/BlazorApp.csproj`

3. Restore the NuGet packages.
4. Build the project.
5. Run the application using `Ctrl+F5`.
6. Open the application URL displayed by Visual Studio after launch.
7. Enter `user` or `admin` on the home page to see the role-based menu items.

**Visual Studio Code**

1. Open the cloned repository folder in Visual Studio Code.
2. Open the integrated terminal.
3. Navigate to the project directory:

```bash
cd BlazorApp
```

4. Restore the NuGet packages:

```bash
dotnet restore
```

5. Run the project:

```bash
dotnet run
```

6. Open the local URL displayed in the terminal after the application starts.
7. Enter `user` or `admin` on the home page to see the role-based menu items.

## Support and Feedback

- For general product questions, visit the [Syncfusion Community Forum](https://www.syncfusion.com/forums) or [Syncfusion Support](https://www.syncfusion.com/support).
- To report an issue specific to this sample, open a GitHub issue in this repository.
- Official documentation: [Blazor Menu Bar Getting Started](https://blazor.syncfusion.com/documentation/menu-bar/getting-started)

## License

This is a Syncfusion sample project provided to demonstrate product usage. Review the [Syncfusion license terms](https://www.syncfusion.com/sales/pricing?category=ui-components) before using Syncfusion components in your own applications.