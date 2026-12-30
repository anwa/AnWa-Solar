<#
Captures the views of the introduction film with an invented project, in the dark theme.
pwsh docs\videos\intro\record.ps1 -Exe <folder>\AnWa-Solar.exe -Language de
#>
param([Parameter(Mandatory)][string]$Exe, [ValidateSet('de', 'en')][string]$Language = 'de', [string]$Work = "$PSScriptRoot\..\..\..\dist\videos\work")
. "$PSScriptRoot\..\program.ps1"
$folder = @{ de = 'intro'; en = 'intro-en' }[$Language]
$t = @{
    de = @{ Zip = 'Projekt exportieren'; Pdf = 'PDF exportieren'; Theme = 'Design'; Manual = 'Handbuch'; ManualTitle = 'AnWa-Solar Handbuch' }
    en = @{ Zip = 'Export project'; Pdf = 'Export PDF'; Theme = 'Theme'; Manual = 'Manual'; ManualTitle = 'AnWa-Solar Manual' }
}[$Language]

try {
    Start-Program $Language 'Dark' $folder -Dialog
    Save-Still 'projects' $w.Start
    Open-Project
    foreach ($p in @{ import = $w.Import; database = $w.Database; manual = $t.Manual }.GetEnumerator()) { Save-Point $p.Key $p.Value 'Button' }
    Save-Point 'zip' $t.Zip 'Button'
    Save-Point 'report' $w.Report 'TabItem'
    Save-Still 'main'

    # Every calculated view first with valid values, then too many modules
    Set-Column 0 36
    Save-Still 'strings'
    $slider = Get-Slider $w.Modules
    $slider.SetValue(14)
    Start-Sleep 1
    Save-Still 'limit'
    $slider.SetValue(10)
    Set-Column 1 62
    Save-Still 'cables'
    Set-Column 1 100
    Save-Still 'cables-end'
    Set-Column 1 0
    Set-Column 0 0

    Select-Tab $w.Report
    Show-Heading $w.Grid
    Save-Point 'pdf' $t.Pdf 'Button'
    Save-Still 'report'
    Select-Tab $w.Strings

    Open-Import
    Save-Still 'import' $w.Import
    Close-Window $w.Import
    Open-Database 'Trina TSM-NEG9R.28'
    Save-Still 'database' $w.Database
    Close-Window $w.Database

    Invoke-Button $t.Manual
    (Get-Pattern (Find-Window $t.ManualTitle) Transform).Resize(1440, 900)
    Start-Sleep 3
    Save-Still 'manual' $t.ManualTitle
    Close-Window $t.ManualTitle
    # Dark, then like the system, then light
    Invoke-Button $t.Theme
    Start-Sleep 1
    Invoke-Button $t.Theme
    Start-Sleep 1
    Save-Still 'light'

    # Areas that are framed in the film
    Set-Point 'm-window' 485 292 905 60
    Set-Point 'm-notes' 485 550 905 120
    Set-Point 'm-limits' 475 545 925 300
    Set-Point 'm-grid' 475 104 925 240
    Set-Point 'm-battery' 475 364 925 275
    Set-Point 'm-cables' 475 104 925 370
}
finally { Stop-Program }
