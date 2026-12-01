namespace Hms.Application.Abstractions;
public interface IHl7MessageParser { Hl7Observation ParseObservation(string message); }
public sealed record Hl7Observation(string MessageType, string PatientId, string OrderId, string ObservationCode, string Value, string Units, string? ReferenceRange, string? AbnormalFlag);