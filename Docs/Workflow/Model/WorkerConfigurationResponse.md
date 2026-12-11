# Finbourne.Sdk.Workflow.Model.WorkerConfigurationResponse

Readonly information about how the worker should be executed

## oneOf Type

`WorkerConfigurationResponse` can be one of the following types:

* [CreateEstimateValuationPointResponse](./CreateEstimateValuationPointResponse.md)
* [FailResponse](./FailResponse.md)
* [GroupReconciliationResponse](./GroupReconciliationResponse.md)
* [HealthCheckResponse](./HealthCheckResponse.md)
* [HorizonIntegrationResponse](./HorizonIntegrationResponse.md)
* [InstantiateRecResponse](./InstantiateRecResponse.md)
* [LibraryResponse](./LibraryResponse.md)
* [LuminesceMultiQueryResponse](./LuminesceMultiQueryResponse.md)
* [LuminesceViewResponse](./LuminesceViewResponse.md)
* [LusidEntityDataQualityCheckResponse](./LusidEntityDataQualityCheckResponse.md)
* [PortfolioHoldingDataQualityCheckResponse](./PortfolioHoldingDataQualityCheckResponse.md)
* [PortfolioTransactionDataQualityCheckResponse](./PortfolioTransactionDataQualityCheckResponse.md)
* [ProcessingGroupMembersDueResponse](./ProcessingGroupMembersDueResponse.md)
* [SchedulerJobResponse](./SchedulerJobResponse.md)
* [SleepResponse](./SleepResponse.md)
* [StructuredResultDataQualityCheckResponse](./StructuredResultDataQualityCheckResponse.md)

## Usage

### Creating from a compatible type

```csharp
using Finbourne.Sdk.Services.Workflow.Model;

var inner = new CreateEstimateValuationPointResponse(...);
var instance = new WorkerConfigurationResponse(inner);
```

### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WorkerConfigurationResponse>(json);
```

## Related Models

- [CreateEstimateValuationPointResponse](./CreateEstimateValuationPointResponse.md)
- [FailResponse](./FailResponse.md)
- [GroupReconciliationResponse](./GroupReconciliationResponse.md)
- [HealthCheckResponse](./HealthCheckResponse.md)
- [HorizonIntegrationResponse](./HorizonIntegrationResponse.md)
- [InstantiateRecResponse](./InstantiateRecResponse.md)
- [LibraryResponse](./LibraryResponse.md)
- [LuminesceMultiQueryResponse](./LuminesceMultiQueryResponse.md)
- [LuminesceViewResponse](./LuminesceViewResponse.md)
- [LusidEntityDataQualityCheckResponse](./LusidEntityDataQualityCheckResponse.md)
- [PortfolioHoldingDataQualityCheckResponse](./PortfolioHoldingDataQualityCheckResponse.md)
- [PortfolioTransactionDataQualityCheckResponse](./PortfolioTransactionDataQualityCheckResponse.md)
- [ProcessingGroupMembersDueResponse](./ProcessingGroupMembersDueResponse.md)
- [SchedulerJobResponse](./SchedulerJobResponse.md)
- [SleepResponse](./SleepResponse.md)
- [StructuredResultDataQualityCheckResponse](./StructuredResultDataQualityCheckResponse.md)

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

