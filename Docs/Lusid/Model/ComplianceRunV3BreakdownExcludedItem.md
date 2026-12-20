# Finbourne.Sdk.Lusid.Model.ComplianceRunV3BreakdownExcludedItem

An item a V3 compliance rule saw but left out before grouping.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Type** | **string** | Optional | Available values: Holding, Order. |
| **InstrumentId** | **string** | Optional | *No description available.* |
| **HoldingId** | **string** | Optional | *No description available.* |
| **OrderId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **HoldingType** | **string** | Optional | *No description available.* |
| **InstrumentType** | **string** | Optional | *No description available.* |
| **Properties** | **Dictionary&lt;string, Object&gt;** | Optional | *No description available.* |
| **PvInReportCcy** | **decimal?** | Optional | *No description available.* |
| **ExposureInReportCcy** | **decimal?** | Optional | *No description available.* |
| **Units** | **decimal?** | Optional | *No description available.* |
| **ExcludedBy** | **string** | Optional | Available values: Filter, AdvancedFilter, NoGroupValue, MissingData. |
| **Reason** | **string** | Optional | *No description available.* |
| **DenominatorContribution** | **decimal?** | Optional | *No description available.* |
| **AdvancedFilterGroup** | [ComplianceRunV3BreakdownAdvancedFilterGroup](ComplianceRunV3BreakdownAdvancedFilterGroup.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRunV3BreakdownExcludedItem(
    type: "...",  // optional — Available values: Holding, Order.
    instrumentId: "...",  // optional
    holdingId: "...",  // optional
    orderId: new ResourceId(...),  // optional
    holdingType: "...",  // optional
    instrumentType: "...",  // optional
    properties: ,  // optional
    pvInReportCcy: 0.0d,  // optional
    exposureInReportCcy: 0.0d,  // optional
    units: 0.0d,  // optional
    excludedBy: "...",  // optional — Available values: Filter, AdvancedFilter, NoGroupValue, MissingData.
    reason: "...",  // optional
    denominatorContribution: 0.0d,  // optional
    advancedFilterGroup: new ComplianceRunV3BreakdownAdvancedFilterGroup(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRunV3BreakdownExcludedItem>(json);
```

- [ResourceId](ResourceId.md)
- [ComplianceRunV3BreakdownAdvancedFilterGroup](ComplianceRunV3BreakdownAdvancedFilterGroup.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

