# Finbourne.Sdk.Lusid.Model.NavTypeCatchUp

The number of valuation points the leader finalised while a follower NAV type was dormant (deactivated).
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **NavTypeCode** | **string** | Required | The code of the follower NAV type that was reactivated. |
| **CatchUpCount** | **int** | Required | The number of valuation points the leader finalised while this follower NAV type was dormant (deactivated). |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new NavTypeCatchUp(
    navTypeCode: "...",  // required — The code of the follower NAV type that was reactivated.
    catchUpCount: 0  // required — The number of valuation points the leader finalised while this follower NAV type was dormant (deactivated).
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<NavTypeCatchUp>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

