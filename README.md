# DummyOpenGL
A dummy open gl window just to display Rivatuner Statistics Server's (guru3d) overlay.

## Installation 
1. Install the .NET 10 SDK https://dotnet.microsoft.com/download
2. Download this repository
3. Extract the download content on desired folder
4. Open cmd/powershell on this folder
5. run `dotnet build -c release`
6. after the dotnet utility compile, go to bin folder and execute the program.

To use a different version of .NET you will need to modify the csproj file on TargetFramework tag to the desired .NET version.

```html
﻿<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
	<UseWindowsForms>true</UseWindowsForms>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="OpenTK" Version="4.9.4" />
  </ItemGroup>

</Project>
```
