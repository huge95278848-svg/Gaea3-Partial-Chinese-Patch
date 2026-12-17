# Build on Windows using PowerShell 7 (.NET 10+) and Roslyn, without package downloads.
param([string]$Destination=(Split-Path $PSScriptRoot))
$ErrorActionPreference='Stop'
$Destination=(Resolve-Path -LiteralPath $Destination).Path
$fx=Join-Path ([Environment]::GetFolderPath('Windows')) 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $fx /nologo /codepage:65001 /optimize+ /target:winexe /platform:x64 /reference:System.Windows.Forms.dll "/out:$Destination\启动 Gaea 中文版.exe" "$PSScriptRoot\Launcher.cs"
if($LASTEXITCODE){throw 'Launcher build failed.'}
$core="$env:ProgramFiles\dotnet\shared\Microsoft.NETCore.App"
$desk="$env:ProgramFiles\dotnet\shared\Microsoft.WindowsDesktop.App"
$v=(Get-ChildItem -Directory $desk -Filter '10.*' | Sort-Object {[version]$_.Name} -Descending | Select-Object -First 1).Name
$refs=foreach($name in @('System.Private.CoreLib','System.Runtime','System.Collections','System.Linq','System.ComponentModel','System.ComponentModel.Primitives','System.ObjectModel','System.Threading','System.Diagnostics.Process','System.Diagnostics.TraceSource','System.IO.FileSystem','System.Text.RegularExpressions','System.Runtime.Extensions','System.Runtime.InteropServices','System.Runtime.Loader','netstandard')){[Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile("$core\$v\$name.dll")}
$refs+=foreach($name in @('WindowsBase','PresentationCore','PresentationFramework','System.Xaml')){[Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile("$desk\$v\$name.dll")}
$tree=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText([IO.File]::ReadAllText("$PSScriptRoot\Localize.cs"))
$options=[Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new([Microsoft.CodeAnalysis.OutputKind]::DynamicallyLinkedLibrary).WithOptimizationLevel([Microsoft.CodeAnalysis.OptimizationLevel]::Release).WithDeterministic($true)
$comp=[Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create('GaeaZH',[Microsoft.CodeAnalysis.SyntaxTree[]]@($tree),[Microsoft.CodeAnalysis.MetadataReference[]]$refs,$options)
$ms=[IO.MemoryStream]::new()
$result=$comp.Emit($ms)
if(!$result.Success){$result.Diagnostics | ForEach-Object {$_.ToString()}; throw 'Localization build failed.'}
[IO.File]::WriteAllBytes("$Destination\GaeaZH.dll",$ms.ToArray())
$ms.Dispose()
