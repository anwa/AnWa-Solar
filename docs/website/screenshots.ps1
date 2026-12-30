<#
Takes the pictures of the website again, in German and English, with an invented project and an invented datasheet.
pwsh docs\website\screenshots.ps1 -Exe <folder>\AnWa-Solar.exe
#>
param([Parameter(Mandatory)][string]$Exe, [string[]]$Languages = @('de', 'en'), [string]$Work = "$PSScriptRoot\..\..\dist\website\work")
. "$PSScriptRoot\..\videos\program.ps1"

foreach ($language in $Languages) {
    try {
        Start-Program $language 'Light'
        Save-Still 'main'
        Set-Column 0 36
        Set-Column 1 62
        Save-Still 'cables'
        Set-Column 1 0
        $slider = Get-Slider $w.Modules
        $slider.SetValue(14)
        Start-Sleep 1
        Save-Still 'limit'
        $slider.SetValue(10)
        Select-Tab $w.Report
        Show-Heading $w.Cables
        Save-Still 'report'
        Select-Tab $w.Strings
        Open-Database 'Trina TSM-NEG9R.28'
        Save-Still 'database' $w.Database
        Close-Window $w.Database
        Open-Import
        Save-Still 'import' $w.Import
        Close-Window $w.Import
    }
    finally { Stop-Program }
    try {
        Start-Program $language 'Dark'
        Save-Still 'dark'
    }
    finally { Stop-Program }
    foreach ($name in 'main', 'limit', 'cables', 'report', 'database', 'import', 'dark') { Copy-Item "$Work\$language\clips\$name\0000.png" "$PSScriptRoot\screenshots\$name.$language.png" }
}
