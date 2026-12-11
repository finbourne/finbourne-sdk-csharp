# Finbourne.Sdk.Lusid.Model.RecReviewPreviousInstances

Whether a run takes over the review of open exceptions that earlier, locked instances left behind.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **AdoptAndReviewOpenExceptions** | **bool** | Required | Whether each run adopts the open exceptions that earlier, locked instances left behind. An adopted result stays a result of its own instance. The adopting run sets its review status to Required, and the result set of the same rec type counts it in its adopted counts and its review counts. |
| **RecTypes** | **List&lt;string&gt;** | Optional | The rec types whose runs adopt. Each must be a rec type the definition reconciles. Null or empty means every rec type of the definition. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecReviewPreviousInstances(
    adoptAndReviewOpenExceptions: true,  // required — Whether each run adopts the open exceptions that earlier, locked instances left behind. An adopted result stays a result of its own instance. The adopting run sets its review status to Required, and the result set of the same rec type counts it in its adopted counts and its review counts.
    recTypes:   // optional — The rec types whose runs adopt. Each must be a rec type the definition reconciles. Null or empty means every rec type of the definition.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecReviewPreviousInstances>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

