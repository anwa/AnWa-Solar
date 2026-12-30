# Shared by the recording scripts of the website and the introduction film: starts AnWa-Solar with invented demo data and drives it.
# Needs $Exe and $Work of the calling script. The data of the user is not touched, because ANWA_SOLAR_DATA names a folder below $Work.
. "$PSScriptRoot\..\..\..\video-kit\capture.ps1"

# The status bar of the program shows the copyright line. Any other text with the name of the user stops the recording.
Set-AllowedText (Get-Item $Exe).VersionInfo.LegalCopyright

$words = @{
    de = @{
        Project = 'Musterhaus Sonnenweg'; Customer = 'Familie Mustermann'; Address = 'Beispielweg 1, 12345 Musterstadt'; Others = 'Musterhof Ostdach', 'Beispielhaus Garage'
        Start = 'Projekt öffnen'; Open = 'Öffnen'; Database = 'Komponentendatenbank'; Import = 'Datenblatt importieren'; Report = 'Bericht'; Strings = 'Stringberechnung'
        Modules = 'Module pro String, MPPT 1'; Cables = 'Kabel und Sicherungen'; Grid = 'AC-Seite und Netzanschluss'; Close = 'Schließen'
    }
    en = @{
        Project = 'Sample house Sonnenweg'; Customer = 'Sample family'; Address = '1 Example Street, 12345 Sampletown'; Others = 'Sample farm, east roof', 'Example garage'
        Start = 'Open project'; Open = 'Open'; Database = 'Component database'; Import = 'Import datasheet'; Report = 'Report'; Strings = 'String calculation'
        Modules = 'Modules per string, MPPT 1'; Cables = 'Cables and fuses'; Grid = 'AC side and grid connection'; Close = 'Close'
    }
}

# Copy of a shipped entry, as a project stores it.
function Get-Entry([string]$kind, [string]$manufacturer, [string]$model) {
    foreach ($file in Get-ChildItem "$(Split-Path $Exe)\Data\$kind\$manufacturer" -Filter *.json) {
        $entry = (Get-Content $file.FullName -Raw -Encoding utf8 | ConvertFrom-Json -AsHashtable).Variants | Where-Object Model -EQ $model
        if ($entry) { $entry.Manufacturer = $manufacturer; return $entry }
    }
    throw "Entry missing: $manufacturer $model"
}

function New-DemoData([string]$language, [string]$theme) {
    $text = $words[$language]
    Remove-Item $script:data -Recurse -Force -ErrorAction SilentlyContinue
    $null = New-Item -ItemType Directory -Force "$script:data\Projects"
    $module = Get-Entry Modules Trina 'TSM-450NEG9R.28'
    $files = foreach ($name in @($text.Project) + $text.Others) {
        $project = [ordered]@{
            SchemaVersion = 1; Name = $name; Customer = $text.Customer; Address = $text.Address; CreatedAt = '2026-12-01T09:00:00'; ModifiedAt = '2026-12-15T10:30:00'
            Inverter = Get-Entry Inverters Deye 'SUN-15K-SG05LP3-EU-SM2'
            Strings = @(@{ MpptIndex = 1; Module = $module; ModulesPerString = 10; ParallelStrings = 2; IsEnabled = $true }, @{ MpptIndex = 2; Module = $module; ModulesPerString = 11; ParallelStrings = 1; IsEnabled = $true })
            Cables = @{ DcLengthsM = 18, 22; AcLengthM = 12; BatteryBusbar = $true; BatteryCableLengthM = 1.5; BatteryMainLengthM = 2 }
            Battery = @{ Enabled = $true; Battery = @{ Manufacturer = 'Deye'; Model = 'SE-F16' }; InSeries = 1; InParallel = 2 }
            BatteryData = Get-Entry Batteries Deye 'SE-F16'
        }
        $file = "$script:data\Projects\$name.json"
        $project | ConvertTo-Json -Depth 9 | Set-Content $file -Encoding utf8
        $file
    }
    @{ SchemaVersion = 2; Theme = $theme; RecentProjects = @($files); Preferences = @{ Language = $language } } | ConvertTo-Json -Depth 5 | Set-Content "$script:data\settings.json" -Encoding utf8
}

# The invented datasheet as PDF; Edge prints it with real text, as the import needs it.
function New-Datasheet {
    $script:pdf = "$script:data\MW-M54.pdf"
    $edge = "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe"
    $page = [uri]::new((Resolve-Path "$PSScriptRoot\datasheet.html").Path).AbsoluteUri
    Start-Process $edge -ArgumentList '--headless=new', '--disable-gpu', '--no-pdf-header-footer', "`"--user-data-dir=$script:data\edge`"", "`"--print-to-pdf=$script:pdf`"", $page -Wait
    if (!(Test-Path $script:pdf)) { throw 'The datasheet was not printed.' }
}

function Start-Program([string]$language, [string]$theme, [string]$folder = $language, [switch]$Dialog) {
    $script:w = $words[$language]
    $script:data = [IO.Path]::GetFullPath("$Work\$folder\data")
    New-DemoData $language $theme
    New-Datasheet
    $env:ANWA_SOLAR_DATA = $script:data
    try { Start-Recording -Exe $Exe -Work "$Work\$folder" } finally { Remove-Item Env:ANWA_SOLAR_DATA }
    $null = Find-Window $script:w.Start
    if (!$Dialog) { Open-Project }
}

function Open-Project {
    Invoke-Button $script:w.Open
    $title = "AnWa-Solar $((Get-Item $Exe).VersionInfo.ProductVersion) – $($script:w.Project)"
    Set-RecordingWindow $title
    Start-Sleep 1
}

function Stop-Program { if ($script:app) { Stop-Recording } }

function Get-Slider([string]$name) { Get-Pattern (Find-Element $name 'Slider') RangeValue }

# The window itself takes the focus, so that no dotted frame lies around a card or a button.
function Clear-Focus { $script:main.SetFocus() }

# Scrolls the configuration (0) or the results (1); the kit scrolls both.
function Set-Column([int]$column, [double]$percent) {
    $found = @($script:main.FindAll($script:Inside, (Get-Condition $script:AE::ClassNameProperty 'ScrollViewer')) | Where-Object { !$_.Current.IsOffscreen -and $_.Current.BoundingRectangle.Height -gt 300 } | Sort-Object { $_.Current.BoundingRectangle.Left })
    (Get-Pattern $found[$column] Scroll).SetScrollPercent(-1, $percent)
    Clear-Focus
    Start-Sleep -Milliseconds 400
}

# A heading of the report comes to the top of the preview.
function Show-Heading([string]$name) {
    $heading = $null
    foreach ($try in 1..40) {
        $heading = $script:main.FindAll($script:Inside, (Get-Condition $script:AE::NameProperty $name)) | Where-Object { $_.Current.FrameworkId -eq 'Chrome' } | Select-Object -First 1
        if ($heading) { break }
        Start-Sleep -Milliseconds 300
    }
    if (!$heading) { throw "Heading missing: $name" }
    (Get-Pattern $heading ScrollItem).ScrollIntoView()
    Clear-Focus
    Start-Sleep 1
}

function Open-Database([string]$series) {
    Invoke-Button $script:w.Database
    $window = Find-Window $script:w.Database
    (Get-Pattern $window Transform).Resize(1440, 900)
    foreach ($item in $window.FindAll($script:Inside, (Get-Condition $script:AE::ClassNameProperty 'TreeViewItem'))) { $p = Get-Pattern $item ExpandCollapse; if ($p.Current.ExpandCollapseState -eq 'Collapsed') { $p.Expand() } }
    (Get-Pattern (Find-Element $series 'TreeViewItem') SelectionItem).Select()
    Start-Sleep 1
}

function Open-Import {
    Invoke-Button $script:w.Import
    Set-FileDialog $script:pdf
    $window = Find-Window $script:w.Import
    (Get-Pattern $window Transform).Resize(1440, 900)
    Start-Sleep 1
}

function Close-Window([string]$title) { (Get-Pattern (Find-Window $title) Window).Close(); Start-Sleep 1 }
