# Finbourne.Sdk.Lusid.Model.AmortisationRecognition

The amortisation a holding recognised on a recognition date of its NAV type's schedule, one row per tax lot.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RecognitionDate** | **DateTimeOffset** | Optional | *No description available.* |
| **Lots** | [List&lt;RecognisedLotAmortisation&gt;](RecognisedLotAmortisation.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AmortisationRecognition(
    recognitionDate: DateTimeOffset.Now,  // optional
    lots: new List<RecognisedLotAmortisation>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AmortisationRecognition>(json);
```

- [RecognisedLotAmortisation](RecognisedLotAmortisation.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

