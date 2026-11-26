# Finbourne.Sdk.Lusid.Model.FacilityReseedFlow

A draw or repayment booked on a Facility, as a re-seed reads it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Event** | **string** | Required | The event that booked the draw or repayment. |
| **Date** | **DateTimeOffset** | Required | The date the draw or repayment takes effect. |
| **Amount** | **decimal** | Required | The amount drawn or repaid. |
| **Currency** | **string** | Required | The currency the amount was booked in. |
| **IsDraw** | **bool** | Required | Whether the flow draws the Facility rather than repaying it. |
| **AllocationMapId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **StructureMemberId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **Reason** | **string** | Optional | Why the flow cannot be attributed to the Fund: its allocation map&#39;s structureMemberId is not the map&#39;s member fund. Present for an unattributable flow. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FacilityReseedFlow(
    varEvent: "...",  // required — The event that booked the draw or repayment.
    date: DateTimeOffset.Now,  // required — The date the draw or repayment takes effect.
    amount: 0.0d,  // required — The amount drawn or repaid.
    currency: "...",  // required — The currency the amount was booked in.
    isDraw: true,  // required — Whether the flow draws the Facility rather than repaying it.
    allocationMapId: new ResourceId(...),  // optional
    structureMemberId: new ResourceId(...),  // optional
    reason: "..."  // optional — Why the flow cannot be attributed to the Fund: its allocation map&#39;s structureMemberId is not the map&#39;s member fund. Present for an unattributable flow.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FacilityReseedFlow>(json);
```

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

