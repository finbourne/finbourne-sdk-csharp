# Finbourne.Sdk.Horizon.Model.TpfRetrySftpResponse

Response from resending a file
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Success** | **bool** | Required | Whether the resend was accepted |
| **Message** | **string** | Required | Status message describing the result |
| **NewFileDeliveryUuid** | **Guid?** | Optional | UUID of the new file delivery record created for this resend (if accepted) |
| **RetriedAt** | **DateTimeOffset?** | Optional | Timestamp when the resend was requested |
| **ResendRunId** | **Guid?** | Optional | The run queued to resend the file; it appears in run history as a further attempt of the original run |
| **OriginalFile** | [TpfFileDeliveryInfo](TpfFileDeliveryInfo.md) | Optional | *No description available.* |
| **DuplicateFile** | [TpfFileDeliveryInfo](TpfFileDeliveryInfo.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new TpfRetrySftpResponse(
    success: true,  // required — Whether the resend was accepted
    message: "...",  // required — Status message describing the result
    newFileDeliveryUuid: "...",  // optional — UUID of the new file delivery record created for this resend (if accepted)
    retriedAt: DateTimeOffset.Now,  // optional — Timestamp when the resend was requested
    resendRunId: "...",  // optional — The run queued to resend the file; it appears in run history as a further attempt of the original run
    originalFile: new TpfFileDeliveryInfo(...),  // optional
    duplicateFile: new TpfFileDeliveryInfo(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TpfRetrySftpResponse>(json);
```

- [TpfFileDeliveryInfo](TpfFileDeliveryInfo.md)
- [TpfFileDeliveryInfo](TpfFileDeliveryInfo.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

