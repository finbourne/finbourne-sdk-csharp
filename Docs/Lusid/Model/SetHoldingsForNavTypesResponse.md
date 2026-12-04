# Finbourne.Sdk.Lusid.Model.SetHoldingsForNavTypesResponse

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Successes** | [Dictionary&lt;string, AdjustHolding&gt;](AdjustHolding.md) | Optional | The NAV types for which holdings were successfully set, keyed by NAV type code. |
| **Failed** | [Dictionary&lt;string, ErrorDetail&gt;](ErrorDetail.md) | Optional | The NAV types for which set holdings failed, keyed by NAV type code, with the reason for each failure. |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SetHoldingsForNavTypesResponse(
    successes: new AdjustHolding(...),  // optional — The NAV types for which holdings were successfully set, keyed by NAV type code.
    failed: new ErrorDetail(...),  // optional — The NAV types for which set holdings failed, keyed by NAV type code, with the reason for each failure.
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SetHoldingsForNavTypesResponse>(json);
```


## Related Models

- [AdjustHolding](AdjustHolding.md) — used in `Successes`
- [ErrorDetail](ErrorDetail.md) — used in `Failed`
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

