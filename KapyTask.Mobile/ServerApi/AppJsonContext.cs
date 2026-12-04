using System.Text.Json.Serialization;
using KapyTask.Mobile.Shared.Models;
using KapyTask.Shared.Models;

namespace KapyTask.Mobile.ServerApi;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(TaskDto))]
[JsonSerializable(typeof(List<TaskDto>))]
[JsonSerializable(typeof(AttachmentDto))]
[JsonSerializable(typeof(List<AttachmentDto>))]
[JsonSerializable(typeof(DisciplineDto))]
[JsonSerializable(typeof(List<DisciplineDto>))]
[JsonSerializable(typeof(DeviceDto))]
[JsonSerializable(typeof(AttachmentUploadDto))]
[JsonSerializable(typeof(LoginRequest))]
[JsonSerializable(typeof(LoginResponse))]
public partial class AppJsonContext : JsonSerializerContext;