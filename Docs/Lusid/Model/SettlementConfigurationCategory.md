# Finbourne.Sdk.Lusid.Model.SettlementConfigurationCategory

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Method** | **string** | Optional | The method of settlement for the movements of the relevant type(s). A value of Instructed means that such movements can only be settled with a SettlementInstruction. A value of Automatic means that such movements will settle automatically but a SettlementInstruction will still override automatic settlement. Available values: Automatic, Instructed. |
| **CalculateInstructionToPortfolioRate** | **bool** | Optional | An optional flag that allows for the calculation of the instruction to portfolio rate for instructions with settlement category CashSettlement or DeferredCashReceipt, if it is not provided on the settlement instruction. Defaults to false if not specified. |
| **CalculateInLieuSettlementAmount** | **bool** | Optional | An optional flag that allows for the calculation of the in lieu amount for instructions with settlement category CashSettlement or DeferredCashReceipt, if it is not provided on the settlement instruction. Defaults to false if not specified. |
| **MethodOverride** | [SettlementConfigurationMethodOverride](SettlementConfigurationMethodOverride.md) | Optional | *No description available.* |
| **CalculateTradeDateToSettlementFxPnL** | **bool** | Optional | An optional flag that allows for the calculation of the in lieu amount for instructions with settlement category CashSettlement or DeferredCashReceipt, if it is not provided on the settlement instruction. Defaults to false if not specified. |
| **Tolerance** | [SettlementConfigurationTolerance](SettlementConfigurationTolerance.md) | Optional | *No description available.* |
| **DifferencesHandledBy** | **string** | Optional | What handles a difference between the amount due and the amount settled. Can be set on DeferredCashReceipt only. Defaults to SettlementTolerance if not specified. A tolerance cannot be set with a value of WhtReclaimLifecycle. A value given when the portfolio is created is recorded as chosen. On an update, a value is recorded as chosen only if it differs from the one in force. Available values: SettlementTolerance, WhtReclaimLifecycle. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SettlementConfigurationCategory(
    method: "...",  // optional — The method of settlement for the movements of the relevant type(s). A value of Instructed means that such movements can only be settled with a SettlementInstruction. A value of Automatic means that such movements will settle automatically but a SettlementInstruction will still override automatic settlement. Available values: Automatic, Instructed.
    calculateInstructionToPortfolioRate: true,  // optional — An optional flag that allows for the calculation of the instruction to portfolio rate for instructions with settlement category CashSettlement or DeferredCashReceipt, if it is not provided on the settlement instruction. Defaults to false if not specified.
    calculateInLieuSettlementAmount: true,  // optional — An optional flag that allows for the calculation of the in lieu amount for instructions with settlement category CashSettlement or DeferredCashReceipt, if it is not provided on the settlement instruction. Defaults to false if not specified.
    methodOverride: new SettlementConfigurationMethodOverride(...),  // optional
    calculateTradeDateToSettlementFxPnL: true,  // optional — An optional flag that allows for the calculation of the in lieu amount for instructions with settlement category CashSettlement or DeferredCashReceipt, if it is not provided on the settlement instruction. Defaults to false if not specified.
    tolerance: new SettlementConfigurationTolerance(...),  // optional
    differencesHandledBy: "..."  // optional — What handles a difference between the amount due and the amount settled. Can be set on DeferredCashReceipt only. Defaults to SettlementTolerance if not specified. A tolerance cannot be set with a value of WhtReclaimLifecycle. A value given when the portfolio is created is recorded as chosen. On an update, a value is recorded as chosen only if it differs from the one in force. Available values: SettlementTolerance, WhtReclaimLifecycle.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SettlementConfigurationCategory>(json);
```

- [SettlementConfigurationMethodOverride](SettlementConfigurationMethodOverride.md)
- [SettlementConfigurationTolerance](SettlementConfigurationTolerance.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

