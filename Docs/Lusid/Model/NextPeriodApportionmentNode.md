# Finbourne.Sdk.Lusid.Model.NextPeriodApportionmentNode

The factors for the fund, or for one allocation group within it, under its apportionment method.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **AllocationGroupCode** | **string** | Optional | The allocation group the factors split within. Absent for the fund&#39;s own factors. |
| **ApportionmentMethod** | **string** | Required | The property key of the apportionment method the factors were calculated by. The fund&#39;s own factors are always prior NAV plus dealing. |
| **Members** | [List&lt;NextPeriodApportionmentMember&gt;](NextPeriodApportionmentMember.md) | Required | Each share class&#39;s factor, with the opening NAV and dealing it comes from where the method splits by them. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new NextPeriodApportionmentNode(
    allocationGroupCode: "...",  // optional — The allocation group the factors split within. Absent for the fund&#39;s own factors.
    apportionmentMethod: "...",  // required — The property key of the apportionment method the factors were calculated by. The fund&#39;s own factors are always prior NAV plus dealing.
    members: new List<NextPeriodApportionmentMember>()  // required — Each share class&#39;s factor, with the opening NAV and dealing it comes from where the method splits by them.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<NextPeriodApportionmentNode>(json);
```

- [NextPeriodApportionmentMember](NextPeriodApportionmentMember.md) — used in `Members`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

