namespace Blazor_ApexMaps.Configuration;

/// <summary>
/// App-wide ApexMaps settings, applied once before the first map renders.
/// </summary>
public class ApexMapsConfiguration
{
    /// <summary>
    /// Licence key. One key covers every Apex product, but each library holds its own copy of the
    /// licence manager, so a page with a chart and a map sets both with the same key.
    /// </summary>
    /// <remarks>
    /// Without a key the licensed features still work, in full, with a watermark on the map, so
    /// they can be evaluated in your own app with your own data. A map that uses none of them
    /// renders clean either way. Get a key at https://apexcharts.com/pricing.
    /// A keyless production page logs one console line, and from the next major version shows a
    /// small badge; any key removes both, including a free Community key from
    /// https://apexcharts.com/community-key/. The key is applied before the first map is created.
    /// </remarks>
    public string? LicenseKey { get; set; }

    /// <summary>
    /// Base URL the geometry packs are fetched from. Defaults to the <c>apexmaps-geo</c> package on
    /// jsDelivr, so nothing needs installing or hosting.
    /// </summary>
    /// <remarks>
    /// Point this at your own copy for an air-gapped or offline app: publish the contents of the
    /// <c>apexmaps-geo</c> package under <c>wwwroot</c> and set, for example,
    /// <c>"/apexmaps-geo/"</c>. Packs are still fetched lazily, one request per pack.
    /// </remarks>
    public string? GeoSource { get; set; }

    /// <summary>
    /// Load the Ignite UI add-on before the first map renders, so maps follow the Ignite UI theme
    /// on the page (its <c>--ig-*</c> tokens) as the lowest-ranked layer above the built-in
    /// defaults. Free, no licence key needed.
    /// </summary>
    /// <remarks>
    /// The add-on ships in this package as <c>_content/Blazor-ApexMaps/js/apexmaps.ignite-ui.esm.js</c>.
    /// <see cref="Models.ThemeOptions.DesignSystem"/> = false turns it off for one map.
    /// </remarks>
    public bool IgniteUI { get; set; }
}
