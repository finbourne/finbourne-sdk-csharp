# Finbourne.Sdk.Lusid.Model.RealisedGainLossRecognition

For a sale on a NAV type that recognises amortisation on a schedule: the amortisation the sold units had recognised  at the last recognition date before the sale, and the catch-up the sale realises on top of it. Together they are  the sale's realised amortisation.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RecognitionDate** | **DateTimeOffset** | Optional | *No description available.* |
| **PreviouslyRecognised** | [AmortisationComponents](AmortisationComponents.md) | Optional | *No description available.* |
| **PreviouslyRecognisedPortfolioCcy** | [AmortisationComponents](AmortisationComponents.md) | Optional | *No description available.* |
| **CatchUp** | [AmortisationComponents](AmortisationComponents.md) | Optional | *No description available.* |
| **CatchUpPortfolioCcy** | [AmortisationComponents](AmortisationComponents.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RealisedGainLossRecognition(
    recognitionDate: DateTimeOffset.Now,  // optional
    previouslyRecognised: new AmortisationComponents(...),  // optional
    previouslyRecognisedPortfolioCcy: new AmortisationComponents(...),  // optional
    catchUp: new AmortisationComponents(...),  // optional
    catchUpPortfolioCcy: new AmortisationComponents(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RealisedGainLossRecognition>(json);
```

- [AmortisationComponents](AmortisationComponents.md)
- [AmortisationComponents](AmortisationComponents.md)
- [AmortisationComponents](AmortisationComponents.md)
- [AmortisationComponents](AmortisationComponents.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

