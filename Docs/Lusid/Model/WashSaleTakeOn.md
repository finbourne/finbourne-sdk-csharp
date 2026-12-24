# Finbourne.Sdk.Lusid.Model.WashSaleTakeOn

What a tax-lot taken on by a portfolio elected into the UsWashSales loss deferral regime already carries under  the US wash sale rule: the disallowed losses sitting in its shares and the date their holding period runs from
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Adjustment** | **decimal** | Required | *No description available.* |
| **HoldingStartDate** | **DateTimeOffset?** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new WashSaleTakeOn(
    adjustment: 0.0d,  // required
    holdingStartDate: DateTimeOffset.Now  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WashSaleTakeOn>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

