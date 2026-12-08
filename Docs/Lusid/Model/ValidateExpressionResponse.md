# Finbourne.Sdk.Lusid.Model.ValidateExpressionResponse

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **EntityType** | **string** | Optional | The entity type the expression is evaluated against. For ReconciliationRule this is a reconciliation type: Holding, CashHolding, Valuation, InputTransaction, OutputTransaction, SettlementActivity, Instrument, LegalEntity, Portfolio or Person. A custom entity type is named with a &#39;~&#39; prefix. Exactly one of this and relationalDatasetDefinitionId must be specified. |
| **RelationalDatasetDefinitionId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **Expression** | **string** | Optional | The expression to validate. |
| **ValidateAs** | **string** | Optional | The kind of formula field to validate the expression as: Filter, DerivedPropertyFormula, ReconciliationRule, DataQualityRule or CustomDataModelCondition. A DerivedPropertyFormula is checked without knowing which property it derives, so a formula that refers back to that property, directly or through other derived properties, is reported valid but rejected when saved. Available values: Filter, DerivedPropertyFormula, ReconciliationRule, DataQualityRule, CustomDataModelCondition. |
| **ExpectedValueType** | **string** | Optional | The value type the expression must resolve to: String, Decimal, DateTime, Boolean, StringList, DecimalList, DateTimeList or BooleanList. Filter, DataQualityRule and CustomDataModelCondition only accept Boolean. Available values: String, Decimal, DateTime, Boolean, StringList, DecimalList, DateTimeList, BooleanList. |
| **CustomDataModelId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **IsValid** | **bool** | Optional | Whether the expression is valid for the requested usage. |
| **ResolvedValueType** | **string** | Optional | The value type the expression resolves to, when it is one of String, Decimal, DateTime, Boolean, StringList, DecimalList, DateTimeList or BooleanList. Available values: String, Decimal, DateTime, Boolean, StringList, DecimalList, DateTimeList, BooleanList. |
| **Errors** | [List&lt;ExpressionError&gt;](ExpressionError.md) | Optional | The problems found with the expression, each with where in the expression it arose. Empty when the expression is valid. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ValidateExpressionResponse(
    entityType: "...",  // optional — The entity type the expression is evaluated against. For ReconciliationRule this is a reconciliation type: Holding, CashHolding, Valuation, InputTransaction, OutputTransaction, SettlementActivity, Instrument, LegalEntity, Portfolio or Person. A custom entity type is named with a &#39;~&#39; prefix. Exactly one of this and relationalDatasetDefinitionId must be specified.
    relationalDatasetDefinitionId: new ResourceId(...),  // optional
    expression: "...",  // optional — The expression to validate.
    validateAs: "...",  // optional — The kind of formula field to validate the expression as: Filter, DerivedPropertyFormula, ReconciliationRule, DataQualityRule or CustomDataModelCondition. A DerivedPropertyFormula is checked without knowing which property it derives, so a formula that refers back to that property, directly or through other derived properties, is reported valid but rejected when saved. Available values: Filter, DerivedPropertyFormula, ReconciliationRule, DataQualityRule, CustomDataModelCondition.
    expectedValueType: "...",  // optional — The value type the expression must resolve to: String, Decimal, DateTime, Boolean, StringList, DecimalList, DateTimeList or BooleanList. Filter, DataQualityRule and CustomDataModelCondition only accept Boolean. Available values: String, Decimal, DateTime, Boolean, StringList, DecimalList, DateTimeList, BooleanList.
    customDataModelId: new ResourceId(...),  // optional
    isValid: true,  // optional — Whether the expression is valid for the requested usage.
    resolvedValueType: "...",  // optional — The value type the expression resolves to, when it is one of String, Decimal, DateTime, Boolean, StringList, DecimalList, DateTimeList or BooleanList. Available values: String, Decimal, DateTime, Boolean, StringList, DecimalList, DateTimeList, BooleanList.
    errors: new List<ExpressionError>()  // optional — The problems found with the expression, each with where in the expression it arose. Empty when the expression is valid.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ValidateExpressionResponse>(json);
```

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ExpressionError](ExpressionError.md) — used in `Errors`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

