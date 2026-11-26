# Finbourne.Sdk.Lusid.Model.FacilityLimitChange

A change to a Facility's committed limit: the limit in force from a date until the next change.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **EffectiveFrom** | **DateTimeOffset** | Required | *No description available.* |
| **Limit** | **decimal** | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FacilityLimitChange(
    effectiveFrom: DateTimeOffset.Now,  // required
    limit: 0.0d  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FacilityLimitChange>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

