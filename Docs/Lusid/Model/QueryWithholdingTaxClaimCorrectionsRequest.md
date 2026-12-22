# Finbourne.Sdk.Lusid.Model.QueryWithholdingTaxClaimCorrectionsRequest

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PortfolioId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **ClaimId** | **string** | Required | The id of the claim: the id of the instrument event that booked its dividends, or the id of the dividend transaction when the dividend is not from an event. |
| **EffectiveAt** | [DateTimeOrCutLabel](DateTimeOrCutLabel.md) | Optional | The effective datetime or cut label at which to read the claim. The corrections are those of the instructions that are dated up to this datetime. Defaults to the current LUSID system datetime if not specified. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new QueryWithholdingTaxClaimCorrectionsRequest(
    portfolioId: new ResourceId(...),  // required
    claimId: "...",  // required — The id of the claim: the id of the instrument event that booked its dividends, or the id of the dividend transaction when the dividend is not from an event.
    effectiveAt: new DateTimeOrCutLabel(...)  // optional — The effective datetime or cut label at which to read the claim. The corrections are those of the instructions that are dated up to this datetime. Defaults to the current LUSID system datetime if not specified.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<QueryWithholdingTaxClaimCorrectionsRequest>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [DateTimeOrCutLabel](DateTimeOrCutLabel.md) — used in `EffectiveAt`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

