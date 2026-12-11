# Finbourne.Sdk.Workflow.Model.WorkerConfiguration

Information about how the worker should be executed

## oneOf Type

`WorkerConfiguration` can be one of the following types:

* [CreateEstimateValuationPoint](./CreateEstimateValuationPoint.md)
* [Fail](./Fail.md)
* [GroupReconciliation](./GroupReconciliation.md)
* [HealthCheck](./HealthCheck.md)
* [HorizonIntegration](./HorizonIntegration.md)
* [InstantiateRec](./InstantiateRec.md)
* [LuminesceMultiQuery](./LuminesceMultiQuery.md)
* [LuminesceView](./LuminesceView.md)
* [LusidEntityDataQualityCheck](./LusidEntityDataQualityCheck.md)
* [PortfolioHoldingDataQualityCheck](./PortfolioHoldingDataQualityCheck.md)
* [PortfolioTransactionDataQualityCheck](./PortfolioTransactionDataQualityCheck.md)
* [ProcessingGroupMembersDue](./ProcessingGroupMembersDue.md)
* [SchedulerJob](./SchedulerJob.md)
* [Sleep](./Sleep.md)
* [StructuredResultDataQualityCheck](./StructuredResultDataQualityCheck.md)

## Usage

### Creating from a compatible type

```csharp
using Finbourne.Sdk.Services.Workflow.Model;

var inner = new CreateEstimateValuationPoint(...);
var instance = new WorkerConfiguration(inner);
```

### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WorkerConfiguration>(json);
```

## Related Models

- [CreateEstimateValuationPoint](./CreateEstimateValuationPoint.md)
- [Fail](./Fail.md)
- [GroupReconciliation](./GroupReconciliation.md)
- [HealthCheck](./HealthCheck.md)
- [HorizonIntegration](./HorizonIntegration.md)
- [InstantiateRec](./InstantiateRec.md)
- [LuminesceMultiQuery](./LuminesceMultiQuery.md)
- [LuminesceView](./LuminesceView.md)
- [LusidEntityDataQualityCheck](./LusidEntityDataQualityCheck.md)
- [PortfolioHoldingDataQualityCheck](./PortfolioHoldingDataQualityCheck.md)
- [PortfolioTransactionDataQualityCheck](./PortfolioTransactionDataQualityCheck.md)
- [ProcessingGroupMembersDue](./ProcessingGroupMembersDue.md)
- [SchedulerJob](./SchedulerJob.md)
- [Sleep](./Sleep.md)
- [StructuredResultDataQualityCheck](./StructuredResultDataQualityCheck.md)

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

