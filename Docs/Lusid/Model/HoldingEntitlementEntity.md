# Finbourne.Sdk.Lusid.Model.HoldingEntitlementEntity

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Href** | **string** | Required | The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime. |
| **EntityUniqueId** | **string** | Required | The unique id of the entity. |
| **AsAtVersionNumber** | **int?** | Optional | The integer version number for the entity (the entity was created at version 1) |
| **Status** | **string** | Required | The status of the entity at the current time. Available values: Prevailing, Deleted, DoesNotExist. |
| **AsAtDeleted** | **DateTimeOffset?** | Optional | The asAt datetime at which the entity was deleted. |
| **UserIdDeleted** | **string** | Optional | The unique id of the user who deleted the entity. |
| **RequestIdDeleted** | **string** | Optional | The unique request id of the command that deleted the entity. |
| **PrevailingHoldingEntitlement** | [HoldingEntitlement](HoldingEntitlement.md) | Optional | *No description available.* |
| **DeletedHoldingEntitlement** | [HoldingEntitlement](HoldingEntitlement.md) | Optional | *No description available.* |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new HoldingEntitlementEntity(
    href: "...",  // required — The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime.
    entityUniqueId: "...",  // required — The unique id of the entity.
    asAtVersionNumber: 0,  // optional — The integer version number for the entity (the entity was created at version 1)
    status: "...",  // required — The status of the entity at the current time. Available values: Prevailing, Deleted, DoesNotExist.
    asAtDeleted: DateTimeOffset.Now,  // optional — The asAt datetime at which the entity was deleted.
    userIdDeleted: "...",  // optional — The unique id of the user who deleted the entity.
    requestIdDeleted: "...",  // optional — The unique request id of the command that deleted the entity.
    prevailingHoldingEntitlement: new HoldingEntitlement(...),  // optional
    deletedHoldingEntitlement: new HoldingEntitlement(...),  // optional
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<HoldingEntitlementEntity>(json);
```

- [HoldingEntitlement](HoldingEntitlement.md)
- [HoldingEntitlement](HoldingEntitlement.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

