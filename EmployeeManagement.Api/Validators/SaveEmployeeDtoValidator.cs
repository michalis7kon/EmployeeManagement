using EmployeeManagement.Api.Dtos;
using FluentValidation;

namespace EmployeeManagement.Api.Validators;

public class SaveEmployeeDtoValidator : AbstractValidator<SaveEmployeeDto>
{
    public SaveEmployeeDtoValidator()
    {
        // Όνομα: όχι κενό, μέχρι 100 γράμματα
        RuleFor(e => e.FirstName)
            .NotEmpty().WithMessage("Το όνομα είναι υποχρεωτικό.")
            .MaximumLength(100);

        // Επώνυμο: το ίδιο
        RuleFor(e => e.LastName)
            .NotEmpty().WithMessage("Το επώνυμο είναι υποχρεωτικό.")
            .MaximumLength(100);

        // Email: όχι κενό και με σωστή μορφή
        RuleFor(e => e.Email)
            .NotEmpty().WithMessage("Το email είναι υποχρεωτικό.")
            .EmailAddress().WithMessage("Το email δεν είναι έγκυρο.");

        // Ημερομηνία πρόσληψης: υποχρεωτική
        RuleFor(e => e.HireDate)
            .NotEmpty().WithMessage("Η ημερομηνία πρόσληψης είναι υποχρεωτική.");

        // Status: μόνο 0 ή 1
        RuleFor(e => e.Status)
            .IsInEnum().WithMessage("Το status πρέπει να είναι 0 ή 1.");
    }
}