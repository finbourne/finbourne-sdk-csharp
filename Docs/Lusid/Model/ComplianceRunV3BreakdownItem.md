# Finbourne.Sdk.Lusid.Model.ComplianceRunV3BreakdownItem

An item that went into a group of a V3 compliance rule breakdown.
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
| **Counted** | **bool** | Optional | *No description available.* |
| **NotCountedBy** | **string** | Optional | Available values: MeasureFilter, MissingData, OtherLeg. |
| **Contribution** | **decimal?** | Optional | *No description available.* |
| **ShareOfGroup** | **decimal?** | Optional | *No description available.* |
| **ShareOfDenominator** | **decimal?** | Optional | *No description available.* |
| **DenominatorContribution** | **decimal?** | Optional | *No description available.* |
| **Decisive** | **bool?** | Optional | *No description available.* |
| **Reason** | **string** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRunV3BreakdownItem(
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
    counted: true,  // optional
    notCountedBy: "...",  // optional — Available values: MeasureFilter, MissingData, OtherLeg.
    contribution: 0.0d,  // optional
    shareOfGroup: 0.0d,  // optional
    shareOfDenominator: 0.0d,  // optional
    denominatorContribution: 0.0d,  // optional
    decisive: true,  // optional
    reason: "..."  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRunV3BreakdownItem>(json);
```

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

