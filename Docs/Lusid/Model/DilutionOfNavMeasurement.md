# Finbourne.Sdk.Lusid.Model.DilutionOfNavMeasurement

How the dilution of NAV a net cashflow causes was measured for a DilutionOfNav swing trigger or tier basis.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Side** | **string** | Required | The side the net cashflow trades at: Offer for a net inflow, Bid for a net outflow. |
| **StruckNav** | **decimal?** | Optional | The fund&#39;s NAV as struck, the sum of its share classes&#39; NAVs in the fund currency. The spread is measured from it. |
| **SideNavIncNdc** | **decimal?** | Optional | The fund&#39;s NAV at that side including notional dealing costs, in the fund currency, built from the market values and dealing costs the strike summed over its holdings. Absent when it could not be priced or the NAV type&#39;s valuation recipe does not publish it. |
| **SpreadToSidePct** | **decimal?** | Optional | The spread from the struck NAV to the side as a percentage of the side: |side - struck| / side x 100. Absent when the side could not be priced. |
| **PreviousNav** | **decimal?** | Optional | The previous valuation point&#39;s NAV the dilution is a percentage of. Absent when there is none. |
| **Measure** | **decimal?** | Optional | The dilution of NAV: the net cashflow&#39;s magnitude times the spread to the side, as a percentage of the previous NAV. Absent when it could not be measured. |
| **Withheld** | **bool** | Required | Whether the swing decision was withheld because the side could not be priced. A withheld decision blocks finalisation until a pricingMethodologyOverride is submitted. |
| **Note** | **string** | Optional | Why the dilution could not be measured. Absent when it was. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new DilutionOfNavMeasurement(
    side: "...",  // required — The side the net cashflow trades at: Offer for a net inflow, Bid for a net outflow.
    struckNav: 0.0d,  // optional — The fund&#39;s NAV as struck, the sum of its share classes&#39; NAVs in the fund currency. The spread is measured from it.
    sideNavIncNdc: 0.0d,  // optional — The fund&#39;s NAV at that side including notional dealing costs, in the fund currency, built from the market values and dealing costs the strike summed over its holdings. Absent when it could not be priced or the NAV type&#39;s valuation recipe does not publish it.
    spreadToSidePct: 0.0d,  // optional — The spread from the struck NAV to the side as a percentage of the side: |side - struck| / side x 100. Absent when the side could not be priced.
    previousNav: 0.0d,  // optional — The previous valuation point&#39;s NAV the dilution is a percentage of. Absent when there is none.
    measure: 0.0d,  // optional — The dilution of NAV: the net cashflow&#39;s magnitude times the spread to the side, as a percentage of the previous NAV. Absent when it could not be measured.
    withheld: true,  // required — Whether the swing decision was withheld because the side could not be priced. A withheld decision blocks finalisation until a pricingMethodologyOverride is submitted.
    note: "..."  // optional — Why the dilution could not be measured. Absent when it was.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<DilutionOfNavMeasurement>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

