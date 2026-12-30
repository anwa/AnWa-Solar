using System.Globalization;

using AnWaSolar.Core.Models;
using AnWaSolar.Core.Services;

namespace AnWaSolar.Core.Calculation;

/// <summary>Display state of a result, a value row or a note.</summary>
public enum ResultState
{
    /// <summary>Nothing to judge yet (no inverter, no module, disabled MPPT) or an informational note.</summary>
    Neutral,

    /// <summary>All checked limits are met.</summary>
    Ok,

    /// <summary>A configuration is incomplete, for example an MPPT without PV module.</summary>
    Warning,

    /// <summary>At least one limit is violated or the inverter data is invalid.</summary>
    Error,
}

/// <summary>One quantity of an MPPT result with its lowest and highest value and the effective limit.</summary>
/// <param name="Quantity">Name of the quantity, for example "String Voc".</param>
/// <param name="Min">Lowest value over the temperature range, or "–".</param>
/// <param name="Max">Highest value over the temperature range.</param>
/// <param name="Limit">Effective limit with the safety margin.</param>
/// <param name="State"><see cref="ResultState.Error"/> when a violation belongs to this quantity, otherwise OK.</param>
public sealed record ResultValueRow(string Quantity, string Min, string Max, string Limit, ResultState State);

/// <summary>A note of an MPPT result.</summary>
public sealed record ResultNote(string Text, ResultState State);

/// <summary>
/// Voltages for the voltage window graphic of one MPPT, in volts: the string voltage range against the effective
/// MPPT range and the effective maximum DC voltage.
/// </summary>
/// <param name="ScaleMaxV">Right end of the scale.</param>
public sealed record VoltageWindow(
    double ScaleMaxV,
    double MpptLowerV,
    double MpptUpperV,
    double StartV,
    double MaxDcV,
    double VmppMinV,
    double VmppMaxV,
    double VocMaxV,
    bool VocExceedsMaxDc,
    bool VmppOutsideMppt);

/// <summary>Presentation of one MPPT result.</summary>
public sealed record MpptView(
    int MpptIndex,
    string Title,
    string Subtitle,
    ResultState State,
    string StatusText,
    IReadOnlyList<ResultValueRow> Rows,
    VoltageWindow? Voltage,
    string AllowedRange,
    IReadOnlyList<ResultNote> Notes)
{
    public bool HasRows => Rows.Count > 0;
}

/// <summary>A value of the AC side with its limit.</summary>
public sealed record AcRow(string Quantity, string Value, string Limit, ResultState State);

/// <summary>Presentation of the AC side and grid connection.</summary>
public sealed record AcView(string Subtitle, ResultState State, string StatusText, IReadOnlyList<AcRow> Rows, IReadOnlyList<ResultNote> Notes);

/// <summary>Presentation of the cable and fuse sizing.</summary>
public sealed record CableView(string Subtitle, ResultState State, string StatusText, IReadOnlyList<AcRow> Rows, IReadOnlyList<ResultNote> Notes);

/// <summary>Presentation of the battery compatibility check.</summary>
public sealed record BatteryView(string Subtitle, ResultState State, string StatusText, IReadOnlyList<AcRow> Rows, IReadOnlyList<ResultNote> Notes);

/// <summary>An inverter limit from the datasheet and after applying the safety margin.</summary>
public sealed record LimitRow(string Name, string Datasheet, string Effective);

/// <summary>Presentation of a complete calculation for the results area of the main window.</summary>
public sealed record ResultOverview(
    ResultState State,
    string Headline,
    string Details,
    IReadOnlyList<MpptView> Mppts,
    IReadOnlyList<LimitRow> Limits,
    string LimitsCaption,
    AcView? Ac = null,
    CableView? Cables = null,
    BatteryView? Battery = null);

/// <summary>
/// Turns a <see cref="StringCalculationResult"/> into texts and states for the results area. It only formats values
/// of the result; every limit check stays in <see cref="StringCalculator"/>. Numbers use the current culture.
/// </summary>
public static class ResultPresenter
{
    private const string None = "–";

    public static ResultOverview Present(StringCalculationResult? result) => Present(result, cables: null, settings: null);

    /// <summary>Presentation including the cable and fuse sizing and, when planned, the battery check.</summary>
    public static ResultOverview Present(StringCalculationResult? result, CableCalculationResult? cables, CableSettings? settings,
        BatteryCalculationResult? battery = null)
    {
        if (result is null)
        {
            return new ResultOverview(ResultState.Neutral, L.T("No inverter selected"),
                L.T("Select an inverter to start the calculation."), [], [], string.Empty);
        }

        Inverter inv = result.Inverter;
        if (result.Limits is not { } limits)
        {
            return new ResultOverview(ResultState.Error, L.T("Invalid inverter data"),
                L.F($"The MPPT voltage range of {inv.Manufacturer} {inv.Model} cannot be read: '{inv.MpptVoltageRangeV}'."), [], [], string.Empty);
        }

        List<MpptView> mppts = result.Mppts.Select(m => PresentMppt(m, inv, limits)).ToList();
        AcView? ac = result.Ac is { } acResult ? PresentAc(acResult, inv, result.Parameters) : null;
        CableView? cableView = cables is not null && settings is not null ? PresentCables(cables, settings) : null;
        BatteryView? batteryView = battery is null ? null : PresentBattery(battery, inv);
        int violations = result.Mppts.Sum(m => m.Violations.Count) + (result.Ac?.Checks.Count(c => c.State == ResultState.Error) ?? 0)
            + (cables is null ? 0 : cables.Dc.Count(d => d.State == ResultState.Error) + (cables.Ac?.State == ResultState.Error ? 1 : 0))
            + (battery?.Checks.Count(c => c.State == ResultState.Error) ?? 0);
        int[] withoutModule = result.Mppts.Where(m => m.Status == MpptStatus.NoModule).Select(m => m.MpptIndex).ToArray();
        int calculated = result.Mppts.Count(m => m.Status == MpptStatus.Calculated);

        (ResultState state, string headline) = (violations, withoutModule.Length, calculated) switch
        {
            ( > 0, _, _) => (ResultState.Error, violations == 1 ? L.T("1 limit violated") : L.F($"{violations} limits violated")),
            (_, > 0, _) => (ResultState.Warning, withoutModule.Length == 1
                ? L.F($"MPPT {withoutModule[0]} has no PV module")
                : L.F($"MPPTs {string.Join(", ", withoutModule)} have no PV module")),
            (_, _, 0) => (ResultState.Neutral, L.T("All MPPTs are disabled")),
            _ when ac?.State == ResultState.Warning => (ResultState.Warning, L.T("All limits are met; see the notes of the AC side")),
            _ when batteryView?.State == ResultState.Warning => (ResultState.Warning, L.T("All limits are met; see the notes of the battery")),
            _ when cableView?.State == ResultState.Warning => (ResultState.Warning, L.T("All limits are met; see the notes of the cables and fuses")),
            _ => (ResultState.Ok, L.T("All limits are met")),
        };

        CalculationParameters p = result.Parameters;
        string details = L.F($"{inv.Manufacturer} {inv.Model} · cell temperature {Number(p.MinTempC, "0.#")} … {Number(p.MaxTempC, "0.#")} °C · safety margin {Number(p.SafetyMarginPct, "0.#")} %");

        return new ResultOverview(state, headline, details, mppts, PresentLimits(inv, limits), Ac: ac, Cables: cableView, Battery: batteryView, LimitsCaption:
            L.F($"Datasheet values and the limits used by the calculation (safety margin {Number(p.SafetyMarginPct, "0.#")} %)."));
    }

    private static MpptView PresentMppt(MpptResult mppt, Inverter inv, EffectiveLimits limits)
    {
        string title = $"MPPT {mppt.MpptIndex}";
        switch (mppt.Status)
        {
            case MpptStatus.MissingConfiguration:
                return Empty(mppt, title, ResultState.Warning, L.T("Missing"), L.T("No string configuration exists for this MPPT."));
            case MpptStatus.Disabled:
                return Empty(mppt, title, ResultState.Neutral, L.T("Disabled"), L.T("This MPPT is disabled and skipped by the calculation."));
            case MpptStatus.NoModule:
                return Empty(mppt, title, ResultState.Warning, L.T("No module"), L.T("Select a PV module for this MPPT."));
            case MpptStatus.Calculated:
            default:
                break;
        }

        PVModule module = mppt.Module!;
        bool Has(params ViolationKind[] kinds) => mppt.Violations.Any(v => kinds.Contains(v.Kind));
        ResultState StateOf(params ViolationKind[] kinds) => Has(kinds) ? ResultState.Error : ResultState.Ok;

        var rows = new List<ResultValueRow>
        {
            new(L.T("String Voc"), Volt(mppt.StringVocMinV), Volt(mppt.StringVocMaxV),
                $"≤ {Volt(limits.MaxDcVoltageV)}", StateOf(ViolationKind.MaxDcVoltage)),
            new(L.T("String Vmpp"), Volt(mppt.StringVmppMinV), Volt(mppt.StringVmppMaxV),
                L.F($"{Number(limits.MpptLowerBoundV, "F1")} … {Volt(limits.MpptUpperBoundV)}, start {Volt(limits.StartVoltageV)}"),
                StateOf(ViolationKind.MpptLowerBound, ViolationKind.MpptUpperBound, ViolationKind.StartVoltage)),
            new(L.T("Isc of all strings"), Ampere(mppt.ArrayIscMinA), Ampere(mppt.ArrayIscMaxA),
                $"≤ {Ampere(limits.MaxShortCircuitCurrentA)}", StateOf(ViolationKind.ShortCircuitCurrent)),
            new(L.T("Impp of all strings"), Ampere(mppt.ArrayImppMinA), Ampere(mppt.ArrayImppMaxA),
                $"≤ {Ampere(limits.MaxInputCurrentA)}", StateOf(ViolationKind.InputCurrent)),
            new(L.T("DC power (cold)"), None, Watt(mppt.ArrayPowerAtTminW),
                $"≤ {Watt(limits.DcPowerPerMpptLimitW)}", StateOf(ViolationKind.DcPower)),
            new(L.T("Parallel strings"), None, mppt.ParallelStrings.ToString(CultureInfo.CurrentCulture),
                inv.MaxStringsPerMppt > 0 ? $"≤ {inv.MaxStringsPerMppt.ToString(CultureInfo.CurrentCulture)}" : L.T("n/a"),
                StateOf(ViolationKind.MaxStringsPerMppt)),
        };

        var notes = mppt.Violations.Select(v => new ResultNote(CalculationTextFormatter.FormatViolation(v), ResultState.Error)).ToList();
        if (mppt.Temperatures is { VmppCoefficientApproximated: true })
        {
            notes.Add(new ResultNote(L.T("The datasheet states no Vmpp temperature coefficient; the Pmax coefficient is used as an approximation."), ResultState.Neutral));
        }

        int count = mppt.Violations.Count;
        string subtitle = $"{module.Manufacturer} {module.Model} · {mppt.ModulesPerString} × {mppt.ParallelStrings} " +
                          L.F($"({(mppt.ModulesPerString == 1 ? L.T("1 module") : L.F($"{mppt.ModulesPerString} modules"))} per string, ") +
                          L.F($"{(mppt.ParallelStrings == 1 ? L.T("1 string") : L.F($"{mppt.ParallelStrings} strings"))})");
        string allowed = mppt.HasValidModuleRange
            ? L.F($"Allowed modules per string: {mppt.MinModulesPerString} … {mppt.MaxModulesPerString}")
            : L.T("No module count per string meets all voltage limits.");

        var voltage = new VoltageWindow(
            ScaleMaxV: Math.Max(Math.Max(inv.MaxDcInputVoltageV, limits.MpptMaxV), mppt.StringVocMaxV) * 1.05,
            MpptLowerV: limits.MpptLowerBoundV,
            MpptUpperV: limits.MpptUpperBoundV,
            StartV: limits.StartVoltageV,
            MaxDcV: limits.MaxDcVoltageV,
            VmppMinV: mppt.StringVmppMinV,
            VmppMaxV: mppt.StringVmppMaxV,
            VocMaxV: mppt.StringVocMaxV,
            VocExceedsMaxDc: Has(ViolationKind.MaxDcVoltage),
            VmppOutsideMppt: Has(ViolationKind.MpptLowerBound, ViolationKind.MpptUpperBound, ViolationKind.StartVoltage));

        return new MpptView(mppt.MpptIndex, title, subtitle,
            count == 0 ? ResultState.Ok : ResultState.Error,
            count == 0 ? "OK" : count == 1 ? L.T("1 issue") : L.F($"{count} issues"),
            rows, voltage, allowed, notes);
    }

    private static AcView PresentAc(AcCalculationResult ac, Inverter inv, CalculationParameters p)
    {
        ResultState StateOf(params AcCheckKind[] kinds) =>
            ac.Checks.Where(c => kinds.Contains(c.Kind)).Select(c => c.State).DefaultIfEmpty(ResultState.Ok).Max();
        string Kilo(double? value, string unit) => value is { } v ? $"{Number(v / 1000, "F1")} {unit}" : L.T("not stated");

        var rows = new List<AcRow>
        {
            new(L.T("PV peak power (STC)"), $"{Number(ac.PvPeakPowerW / 1000, "F2")} kWp", None, ResultState.Neutral),
            new(L.T("Rated AC power"), Kilo(ac.RatedAcPowerW, "kW"), None, ac.RatedAcPowerW is null ? ResultState.Warning : ResultState.Neutral),
            new(L.T("DC/AC ratio"), ac.DcAcRatio is { } r ? Number(r, "F2") : None,
                $"{Number(p.DcAcRatioMin, "0.0#")} … {Number(p.DcAcRatioMax, "0.0#")}",
                ac.DcAcRatio is null ? ResultState.Neutral : StateOf(AcCheckKind.DcAcRatioLow, AcCheckKind.DcAcRatioHigh)),
            new(L.T("Apparent power"), Kilo(ac.ApparentPowerVA, "kVA"),
                L.F($"≤ {Number(p.SimplifiedRegistrationLimitVA / 1000, "0.#")} kVA (simplified registration)"),
                ac.ApparentPowerVA is null ? ResultState.Neutral : StateOf(AcCheckKind.RegistrationLimit)),
        };
        if (ac.Phases == 1)
        {
            rows.Add(new(L.T("Unbalanced load (single-phase)"), Kilo(ac.ApparentPowerVA, "kVA"),
                L.F($"≤ {Number(p.UnbalancedLoadLimitVA / 1000, "0.0#")} kVA"), StateOf(AcCheckKind.UnbalancedLoad)));
        }

        rows.Add(new(L.T("AC current per phase"),
            ac.MaxAcCurrentA is { } max ? L.F($"{Number(max, "F1")} A max.") + (ac.RatedAcCurrentA is { } rated ? L.F($" ({Number(rated, "F1")} A rated)") : string.Empty) : L.T("not stated"),
            None, ac.MaxAcCurrentA is null ? ResultState.Warning : ResultState.Neutral));
        if (ac.FeedInCapW is { } cap)
        {
            rows.Add(new(L.T("Feed-in limit"), $"{Number(cap / 1000, "F1")} kW", L.F($"{Number(p.FeedInLimitPct, "0.#")} % of the PV peak power"), ResultState.Neutral));
        }

        var notes = ac.Checks.Select(c => new ResultNote(CalculationTextFormatter.FormatAcCheck(c, ac), c.State)).ToList();
        ResultState state = ac.Checks.Select(c => c.State).Where(s => s != ResultState.Neutral).DefaultIfEmpty(ResultState.Ok).Max();
        int issues = ac.Checks.Count(c => c.State is ResultState.Error or ResultState.Warning);
        string subtitle = $"{inv.Manufacturer} {inv.Model} · " + (ac.Phases is { } phases ? (phases == 1 ? L.T("single-phase") : L.T("three-phase")) : L.T("phases not stated"));
        return new AcView(subtitle, state, issues == 0 ? "OK" : issues == 1 ? L.T("1 note") : L.F($"{issues} notes"), rows, notes);
    }

    private static CableView PresentCables(CableCalculationResult cables, CableSettings settings)
    {
        var rows = new List<AcRow>();
        var notes = new List<ResultNote>();
        if (!cables.TablesConfirmed)
        {
            notes.Add(new ResultNote(CableTexts.Unconfirmed, ResultState.Warning));
        }

        if (cables.Battery is not null && !cables.BatteryTablesConfirmed)
        {
            notes.Add(new ResultNote(CableTexts.BatteryUnconfirmed, ResultState.Warning));
        }

        foreach (DcCableResult d in cables.Dc)
        {
            ResultState cableState = d.CrossSectionMm2 is null
                ? (d.State == ResultState.Error ? ResultState.Error : ResultState.Neutral)
                : d.CarryingCapacityA < (d.FuseRatingA ?? d.DesignCurrentA) - 1e-9 ? ResultState.Error
                    : d.VoltageDropPct > d.DropLimitPct + 1e-9 ? ResultState.Warning : ResultState.Ok;
            rows.Add(new AcRow(L.F($"MPPT {d.MpptIndex} string cables"),
                d.CrossSectionMm2 is { } a ? L.F($"{Number(a, "0.#")} mm²{(d.CrossSectionChosen ? L.T(" (chosen)") : string.Empty)} · {Number(d.VoltageDropPct!.Value, "F2")} %") : L.T("not sized"),
                L.F($"≥ {Number(d.FuseRatingA ?? d.DesignCurrentA, "F1")} A · ≤ {Number(d.DropLimitPct, "0.##")} %"),
                cableState));
            rows.Add(new AcRow(L.F($"MPPT {d.MpptIndex} module leads"),
                L.F($"{d.ModulesPerString} × {Number(d.LeadLengthPerModuleM, "0.##")} m · {Number(d.LeadCrossSectionMm2, "0.#")} mm² · {Number(d.LeadDropPct, "F2")} %"),
                d.LeadsFromDatasheet ? L.T("datasheet") : L.T("your default"), ResultState.Neutral));
            rows.Add(new AcRow(L.F($"MPPT {d.MpptIndex} string fuses"),
                d.FuseRequired ? (d.FuseRatingA is { } f ? L.F($"gPV {Number(f, "F0")} A") : L.T("no rating fits")) : L.T("not needed"),
                d.FuseRequired ? L.F($"{Number(d.FuseMinA!.Value, "F1")} … {Number(d.FuseMaxA!.Value, "F1")} A") : None,
                d.FuseRequired ? (d.FuseRatingA is null ? ResultState.Error : ResultState.Warning) : ResultState.Neutral));
            notes.AddRange(d.Notes.Select(n => n with { Text = L.F($"MPPT {d.MpptIndex}: {n.Text}") }));
        }

        if (cables.Ac is { } ac)
        {
            rows.Add(new AcRow(L.T("AC circuit breaker"), ac.BreakerA is { } b ? $"{Number(b, "F0")} A" : "–",
                ac.DesignCurrentA > 0 ? L.F($"≥ {Number(ac.DesignCurrentA, "F1")} A (max. AC current)") : None,
                ac.BreakerA is null ? ac.State : ResultState.Ok));
            rows.Add(new AcRow(L.T("AC line"),
                ac.CrossSectionMm2 is { } area ? L.F($"{Number(area, "0.#")} mm² · {Number(ac.VoltageDropPct!.Value, "F2")} %") : L.T("not sized"),
                ac.BreakerA is { } breaker ? L.F($"Iz ≥ {Number(breaker, "F0")} A · ≤ {Number(ac.DropLimitPct, "0.##")} %") : None,
                ac.CrossSectionMm2 is null ? (ac.State == ResultState.Error ? ResultState.Error : ResultState.Neutral) : ResultState.Ok));
            notes.AddRange(ac.Notes.Select(n => n with { Text = L.F($"AC line: {n.Text}") }));
        }

        if (cables.Battery is { } battery)
        {
            foreach (BatteryCableRun run in new[] { battery.BatteryCables, battery.MainCable }.OfType<BatteryCableRun>())
            {
                bool tooSmall = run.CrossSectionMm2 is not null && run.CarryingCapacityA < run.FuseA - 1e-9;
                rows.Add(new AcRow(run.Count > 1 ? $"{run.Name} ({run.Count} ×)" : run.Name,
                    run.CrossSectionMm2 is { } area
                        ? L.F($"{Number(area, "0.#")} mm²{(run.CrossSectionChosen ? L.T(" (chosen)") : string.Empty)} · fuse {Number(run.FuseA!.Value, "F0")} A")
                        : run.FuseA is { } f ? L.F($"not sized · fuse {Number(f, "F0")} A") : L.T("no fuse rating"),
                    L.F($"Ib {Number(run.DesignCurrentA, "F0")} A ≤ In ≤ Iz") + (run.CarryingCapacityA is { } iz ? $" {Number(iz, "F0")} A" : string.Empty),
                    run.FuseA is null || tooSmall ? ResultState.Error : run.CrossSectionMm2 is null ? ResultState.Neutral : ResultState.Ok));
            }

            rows.Add(new AcRow(L.T("Battery voltage drop"),
                battery.TotalDropPct is { } drop ? L.F($"{Number(drop, "F2")} % of {Number(battery.BankNominalV, "0.#")} V") : L.T("not sized"),
                $"≤ {Number(battery.DropLimitPct, "0.##")} %",
                battery.TotalDropPct is { } d2 ? (d2 > battery.DropLimitPct + 1e-9 ? ResultState.Warning : ResultState.Ok) : ResultState.Neutral));
            notes.AddRange(battery.Notes.Select(n => n with { Text = L.F($"Battery: {n.Text}") }));
        }

        ResultState state = cables.State;
        int issues = notes.Count(n => n.State is ResultState.Error or ResultState.Warning);
        string subtitle = L.F($"DC: {CableTexts.Installation(settings.DcInstallation)}, {Number(settings.DcAmbientC, "0.#")} °C · AC: method {settings.AcMethod}, {Number(settings.AcAmbientC, "0.#")} °C");
        return new CableView(subtitle, state, issues == 0 ? (state == ResultState.Neutral ? L.T("Lengths missing") : "OK") : issues == 1 ? L.T("1 note") : L.F($"{issues} notes"), rows, notes);
    }

    private static BatteryView PresentBattery(BatteryCalculationResult b, Inverter inv)
    {
        ResultState StateOf(params BatteryCheckKind[] kinds) =>
            b.Checks.Where(c => kinds.Contains(c.Kind)).Select(c => c.State).DefaultIfEmpty(ResultState.Ok).Max();
        string Range((double Min, double Max)? range) => range is { } r ? L.F($"{Number(r.Min, "0.#")} … {Number(r.Max, "0.#")} V") : L.T("not stated");

        var rows = new List<AcRow>();
        if (b.Battery is { } battery)
        {
            ResultState voltage = b.InverterRangeV is null ? ResultState.Neutral
                : StateOf(BatteryCheckKind.NominalVoltageOutside, BatteryCheckKind.MaxVoltageAbove, BatteryCheckKind.MinVoltageBelow);
            rows.Add(new(L.T("Bank voltage"), Range(b.BankRangeV) + (b.BankNominalV is { } n ? L.F($" ({Number(n, "0.#")} V nominal)") : string.Empty),
                Range(b.InverterRangeV), voltage));
            rows.Add(new(L.T("Modules in series"), b.InSeries.ToString(CultureInfo.CurrentCulture),
                battery.MaxModulesInSeries > 0 ? $"≤ {battery.MaxModulesInSeries.ToString(CultureInfo.CurrentCulture)}" : L.T("not stated"),
                StateOf(BatteryCheckKind.SeriesExceeded, BatteryCheckKind.SeriesNotStated)));
            rows.Add(new(L.T("Modules in parallel"), b.InParallel.ToString(CultureInfo.CurrentCulture),
                battery.MaxModulesInParallel > 0 ? $"≤ {battery.MaxModulesInParallel.ToString(CultureInfo.CurrentCulture)}" : L.T("not stated"),
                StateOf(BatteryCheckKind.ParallelExceeded, BatteryCheckKind.ParallelNotStated)));
            rows.Add(new(L.T("Charge current"), b.ChargeCurrentA is { } c ? L.F($"{Number(c, "0.#")} A · {Number(b.ChargePowerW!.Value / 1000, "F1")} kW") : None,
                L.F($"bank {Number(b.BankChargeCurrentA!.Value, "0.#")} A · inverter {Number(inv.MaxBatteryChargeCurrentA, "0.#")} A"), ResultState.Neutral));
            rows.Add(new(L.T("Discharge current"), b.DischargeCurrentA is { } d ? L.F($"{Number(d, "0.#")} A · {Number(b.DischargePowerW!.Value / 1000, "F1")} kW") : None,
                L.F($"bank {Number(b.BankDischargeCurrentA!.Value, "0.#")} A · inverter {Number(inv.MaxBatteryDischargeCurrentA, "0.#")} A"), ResultState.Neutral));
            rows.Add(new(L.T("Energy"), L.F($"{Number(b.NominalEnergyKWh!.Value, "0.##")} kWh nominal")
                + (b.UsableEnergyKWh is { } u ? L.F($" · {Number(u, "0.##")} kWh usable") : string.Empty), None, ResultState.Neutral));
        }

        var notes = b.Checks.Select(c => new ResultNote(BatteryTexts.Format(c, b), c.State)).ToList();
        ResultState state = b.State;
        int issues = b.Checks.Count(c => c.State is ResultState.Error or ResultState.Warning);
        string subtitle = b.Battery is { } selected
            ? L.F($"{selected.Manufacturer} {selected.Model} · {b.InSeries} × {b.InParallel} ({(b.ModuleCount == 1 ? L.T("1 module") : L.F($"{b.ModuleCount} modules"))})")
            : L.T("No battery selected");
        return new BatteryView(subtitle, state, issues == 0 ? "OK" : issues == 1 ? L.T("1 note") : L.F($"{issues} notes"), rows, notes);
    }

    private static MpptView Empty(MpptResult mppt, string title, ResultState state, string status, string note) =>
        new(mppt.MpptIndex, title, string.Empty, state, status, [], null, string.Empty, [new ResultNote(note, ResultState.Neutral)]);

    private static List<LimitRow> PresentLimits(Inverter inv, EffectiveLimits limits) =>
    [
        new(L.T("Max. DC voltage"), Volt(inv.MaxDcInputVoltageV), Volt(limits.MaxDcVoltageV)),
        new(L.T("MPPT voltage range"), $"{Number(limits.MpptMinV, "F1")} … {Volt(limits.MpptMaxV)}",
            $"{Number(limits.MpptLowerBoundV, "F1")} … {Volt(limits.MpptUpperBoundV)}"),
        new(L.T("Start voltage"), Volt(inv.StartVoltageV), Volt(limits.StartVoltageV)),
        new(L.T("Max. input current per MPPT"), Ampere(inv.MaxInputCurrentA), Ampere(limits.MaxInputCurrentA)),
        new(L.T("Max. short-circuit current per MPPT"), Ampere(inv.MaxShortCircuitCurrentA), Ampere(limits.MaxShortCircuitCurrentA)),
        new(L.T("DC power per MPPT"), Watt(limits.DcPowerPerMpptW), Watt(limits.DcPowerPerMpptLimitW)),
        new(L.T("MPPTs / max. strings per MPPT"),
            $"{inv.MpptCount.ToString(CultureInfo.CurrentCulture)} / {(inv.MaxStringsPerMppt > 0 ? inv.MaxStringsPerMppt.ToString(CultureInfo.CurrentCulture) : L.T("n/a"))}",
            None),
    ];

    private static string Number(double value, string format) => value.ToString(format, CultureInfo.CurrentCulture);

    private static string Volt(double value) => $"{Number(value, "F1")} V";

    private static string Ampere(double value) => $"{Number(value, "F2")} A";

    private static string Watt(double value) => $"{Number(value, "F0")} W";
}
