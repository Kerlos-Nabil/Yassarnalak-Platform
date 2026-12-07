namespace Yassarnalak.Domain.Enums;

/// <summary>
/// The kinds of notification the platform can send. Endpoint #73 only reads them;
/// the writing side (exercise assigned, question answered, ...) is added per feature.
/// </summary>
public enum NotificationType
{
    ExerciseAssigned = 0,
    ChildFinished = 1,
    VerificationResult = 2,
    NewAssessment = 3,
    QuestionAnswered = 4,
    DiagnosisReady = 5,
    System = 6
}
