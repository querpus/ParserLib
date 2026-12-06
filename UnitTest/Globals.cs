global using System.Collections.Generic;
global using System.Collections.ObjectModel;
global using System.IO;
global using System.Reflection;
global using System.Resources;

global using Parser;
global using Parser.Nodes;
global using Parser.Tokens;

[assembly: AssemblyCompany("UnitTests")]
#if DEBUG
[assembly: AssemblyConfiguration("Debug")]
#elif RELEASE
[assembly: AssemblyConfiguration("Release")]
#endif
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0.0-Prerelease")]
[assembly: AssemblyProduct("UnitTests")]
[assembly: AssemblyTitle("UnitTests")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: NeutralResourcesLanguage("en-US")]
