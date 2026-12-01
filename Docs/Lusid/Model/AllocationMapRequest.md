# Finbourne.Sdk.Lusid.Model.AllocationMapRequest

The request used to create or update an Allocation Map.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Code** | **string** | Required | The code of the Allocation Map. |
| **Name** | **string** | Required | The display name of the Allocation Map. |
| **Description** | **string** | Optional | An optional description for the Allocation Map. |
| **StructureMemberId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **InheritsFrom** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **Participants** | [AllocationMapParticipants](AllocationMapParticipants.md) | Optional | *No description available.* |
| **BasisByEventType** | [List&lt;AllocationMapEventBasis&gt;](AllocationMapEventBasis.md) | Optional | The basis on which each kind of allocation event is shared between the participants. At most one entry per event type and component; an entry without a component is the default for the event type. |
| **RoundingPartnerLine** | **string** | Optional | The investor record that takes every minor unit left over when the shares of an event are rounded. Absent means the leftover is spread one minor unit at a time over the largest remainders. |
| **IlpaTransactionTypes** | [List&lt;AllocationMapIlpaTransactionType&gt;](AllocationMapIlpaTransactionType.md) | Optional | The ILPA transaction types the map reports particular kinds of allocation event under, where they differ from the default for the event type and component. At most one entry per event type and component; an entry without a component is the default for the event type. Every value must be one the system IlpaTransactionType data type lists. |
| **ExcuseCapMultiple** | **decimal?** | Optional | How far above its pro-rata share of a call a line may be taken when other participants are excused, as a multiple of that share: the LPA&#39;s over-call cap. At least 1. Absent means the platform default of 1.25. Not applied to Default events, whose overcall is capped by defaultOvercallCapPct. |
| **DefaultOvercallCapPct** | **decimal?** | Optional | The most a line may be overcalled for a Default, as a percentage of its own share of the defaulted call: 50 means a line called 400,000 on the defaulted call takes at most 200,000 of the shortfall. Above 0 and at most 100. Absent means no cap beyond the line&#39;s uncalled commitment. What no line can take stays with the defaulter as the Default&#39;s uncoveredShortfall. |
| **EffectiveAt** | **DateTimeOffset?** | Optional | The effective datetime from which the Allocation Map applies. On create, defaults to the beginning of time if not specified, so that the map is visible at every effective datetime. On update of an existing Allocation Map it is required, in the body or as the effectiveAt query parameter, so that a change is never back-dated or forward-dated by accident. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationMapRequest(
    code: "...",  // required — The code of the Allocation Map.
    name: "...",  // required — The display name of the Allocation Map.
    description: "...",  // optional — An optional description for the Allocation Map.
    structureMemberId: new ResourceId(...),  // required
    inheritsFrom: new ResourceId(...),  // optional
    participants: new AllocationMapParticipants(...),  // optional
    basisByEventType: new List<AllocationMapEventBasis>(),  // optional — The basis on which each kind of allocation event is shared between the participants. At most one entry per event type and component; an entry without a component is the default for the event type.
    roundingPartnerLine: "...",  // optional — The investor record that takes every minor unit left over when the shares of an event are rounded. Absent means the leftover is spread one minor unit at a time over the largest remainders.
    ilpaTransactionTypes: new List<AllocationMapIlpaTransactionType>(),  // optional — The ILPA transaction types the map reports particular kinds of allocation event under, where they differ from the default for the event type and component. At most one entry per event type and component; an entry without a component is the default for the event type. Every value must be one the system IlpaTransactionType data type lists.
    excuseCapMultiple: 0.0d,  // optional — How far above its pro-rata share of a call a line may be taken when other participants are excused, as a multiple of that share: the LPA&#39;s over-call cap. At least 1. Absent means the platform default of 1.25. Not applied to Default events, whose overcall is capped by defaultOvercallCapPct.
    defaultOvercallCapPct: 0.0d,  // optional — The most a line may be overcalled for a Default, as a percentage of its own share of the defaulted call: 50 means a line called 400,000 on the defaulted call takes at most 200,000 of the shortfall. Above 0 and at most 100. Absent means no cap beyond the line&#39;s uncalled commitment. What no line can take stays with the defaulter as the Default&#39;s uncoveredShortfall.
    effectiveAt: DateTimeOffset.Now  // optional — The effective datetime from which the Allocation Map applies. On create, defaults to the beginning of time if not specified, so that the map is visible at every effective datetime. On update of an existing Allocation Map it is required, in the body or as the effectiveAt query parameter, so that a change is never back-dated or forward-dated by accident.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationMapRequest>(json);
```

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [AllocationMapParticipants](AllocationMapParticipants.md)
- [AllocationMapEventBasis](AllocationMapEventBasis.md) — used in `BasisByEventType`
- [AllocationMapIlpaTransactionType](AllocationMapIlpaTransactionType.md) — used in `IlpaTransactionTypes`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

