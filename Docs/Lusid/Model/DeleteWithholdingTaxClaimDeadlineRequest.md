# Finbourne.Sdk.Lusid.Model.DeleteWithholdingTaxClaimDeadlineRequest

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Fund** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **TaxMarket** | **string** | Required | The tax market the deadline applies to: the country of the instrument that paid the income, not the tax country of the holder. It is compared exactly and case-sensitively, and it is not trimmed. |
| **EffectiveAt** | **string** | Required | The effective datetime or cut label of the deadline. The deadline applies to a claim whose pay date is on or after the UTC date of this datetime. With the fund and the tax market it identifies the deadline: a later effectiveAt for the same fund and tax market supersedes it from that date. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new DeleteWithholdingTaxClaimDeadlineRequest(
    fund: new ResourceId(...),  // optional
    taxMarket: "...",  // required — The tax market the deadline applies to: the country of the instrument that paid the income, not the tax country of the holder. It is compared exactly and case-sensitively, and it is not trimmed.
    effectiveAt: "..."  // required — The effective datetime or cut label of the deadline. The deadline applies to a claim whose pay date is on or after the UTC date of this datetime. With the fund and the tax market it identifies the deadline: a later effectiveAt for the same fund and tax market supersedes it from that date.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<DeleteWithholdingTaxClaimDeadlineRequest>(json);
```


## Related Models

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

