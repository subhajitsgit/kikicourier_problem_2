using KikiCourierP2.Domain;
using KikiCourierP2.Services;
using KikiCourierP2.Services.Offers;
using KikiCourierP2.Services.Scheduling;
using KikiCourierP2.Domain;
using KikiCourierP2.Services.Offers;
using KikiCourierP2.Services.Scheduling;
using KikiCourierP2.Services;
using Microsoft.Extensions.DependencyInjection;

// ===== DI setup =====
var services = new ServiceCollection()
    .AddSingleton<ICostCalculator, CostCalculator>()
    .AddSingleton<IOffer, Ofro01>()
    .AddSingleton<IOffer, Ofro02>()
    .AddSingleton<IOffer, Ofro03>()
    .AddSingleton<OfferEngine>()
    .AddSingleton<IShipmentSelector, ExhaustiveShipmentSelector>()
    .BuildServiceProvider();

var calc = services.GetRequiredService<ICostCalculator>();
var offers = services.GetRequiredService<OfferEngine>();
var selector = services.GetRequiredService<IShipmentSelector>();

// ===== Read input (batch format) =====
var header = ReadNonEmpty();
var h = header.Split(' ', StringSplitOptions.RemoveEmptyEntries);
if (h.Length < 2) throw new ArgumentException("Header must be: base_delivery_cost no_of_packages");

decimal baseCost = ParseDecimal(h[0], "base_delivery_cost");
int n = int.Parse(h[1]);

var packages = new List<Package>(n);
for (int i = 0; i < n; i++)
{
    var line = ReadNonEmpty();
    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length < 4)
        throw new ArgumentException("Each package line: pkg_id weight_kg distance_km offer_code");

    string id = parts[0];
    decimal w = ParseDecimal(parts[1], "weight");
    decimal d = ParseDecimal(parts[2], "distance");
    string code = parts[3];
    packages.Add(new Package(id, w, d, code));
}

// vehicles line
var vline = ReadNonEmpty();
var vparts = vline.Split(' ', StringSplitOptions.RemoveEmptyEntries);
if (vparts.Length < 3)
    throw new ArgumentException("Vehicles line: no_of_vehicles max_speed max_carriable_weight");

int numVehicles = int.Parse(vparts[0]);
decimal speed = ParseDecimal(vparts[1], "max_speed");
decimal capacity = ParseDecimal(vparts[2], "max_carriable_weight");

// ===== schedule to get ETAs =====
var scheduler = new DeliveryScheduler(selector, speed, capacity);
var etaMap = scheduler.ScheduleAndReturnETAs(packages, numVehicles);

// ===== price each package + print =====
foreach (var pkg in packages) // preserve input order
{
    var pre = calc.ComputeBaseCharge(baseCost, pkg);
    var discount = offers.ComputeDiscount(pre, pkg);
    var total = pre - discount;
    var eta = etaMap[pkg.Id];

    Console.WriteLine($"{pkg.Id} {Fmt(discount)} {Fmt(total)} {Fmt(eta)}");
}

// ===== helpers =====
static string ReadNonEmpty()
{
    string? s;
    do { s = Console.ReadLine(); } while (s != null && string.IsNullOrWhiteSpace(s));
    return s ?? string.Empty;
}

static decimal ParseDecimal(string s, string field)
{
    if (!decimal.TryParse(s, out var v))
        throw new ArgumentException($"Invalid {field}: '{s}'");
    return v;
}

static string Fmt(decimal v) => v % 1m == 0m ? ((int)v).ToString() : v.ToString("0.##");
