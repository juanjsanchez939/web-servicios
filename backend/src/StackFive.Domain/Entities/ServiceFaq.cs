using StackFive.Domain.Common;
using StackFive.Domain.Exceptions;
using StackFive.Domain.ValueObjects;

namespace StackFive.Domain.Entities;

public sealed class ServiceFaq : Entity
{
    public const int MaxQuestionLength = 250;
    public const int MaxAnswerLength = 1000;

    public Slug Code { get; private set; } = null!;
    public string Question { get; private set; } = string.Empty;
    public string Answer { get; private set; } = string.Empty;
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;

    private ServiceFaq()
    {
    }

    public static ServiceFaq Create(
        string code,
        string question,
        string answer,
        int displayOrder = 0,
        bool isActive = true)
    {
        var codeVo = Slug.Create(code);

        var trimmedQuestion = question?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedQuestion) || trimmedQuestion.Length > MaxQuestionLength)
        {
            throw new DomainException($"La pregunta es obligatoria (máximo {MaxQuestionLength} caracteres).");
        }

        var trimmedAnswer = answer?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedAnswer) || trimmedAnswer.Length > MaxAnswerLength)
        {
            throw new DomainException($"La respuesta es obligatoria (máximo {MaxAnswerLength} caracteres).");
        }

        return new ServiceFaq
        {
            Code = codeVo,
            Question = trimmedQuestion,
            Answer = trimmedAnswer,
            DisplayOrder = displayOrder,
            IsActive = isActive,
        };
    }
}
