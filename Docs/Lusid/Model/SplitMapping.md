# Finbourne.Sdk.Lusid.Model.SplitMapping

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **TransactionClasses** | **List&lt;string&gt;** | Required | *No description available.* |
| **BucketSet** | **string** | Required | *No description available.* |
| **Components** | **Dictionary&lt;string, string&gt;** | Required | *No description available.* |
| **TotalRateRounding** | [SplitRateRounding](SplitRateRounding.md) | Optional | *No description available.* |
| **PostDilutionToFund** | **bool?** | Optional | *No description available.* |
| **Variants** | **Dictionary&lt;string, string&gt;** | Optional | *No description available.* |
| **PostRoundingToFund** | **bool?** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SplitMapping(
    transactionClasses: ,  // required
    bucketSet: "...",  // required
    components: ,  // required
    totalRateRounding: new SplitRateRounding(...),  // optional
    postDilutionToFund: true,  // optional
    variants: ,  // optional
    postRoundingToFund: true  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SplitMapping>(json);
```

- [SplitRateRounding](SplitRateRounding.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

