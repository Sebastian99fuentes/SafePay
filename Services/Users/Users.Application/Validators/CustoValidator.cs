using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Users.Application.Validators
{
    public static class CustoValidator
    /// <summary>
    /// Valida que un string no sea un valor por defecto como "string", "test", "null", etc.
    /// </summary>
    {
        public static IRuleBuilderOptions<T, string> NotDefaultText<T>(
       this IRuleBuilder<T, string> ruleBuilder)
        {
            var valoresInvalidos = new[] { "string", "test", "null", "undefined" };

            return ruleBuilder.Must(value =>
                string.IsNullOrWhiteSpace(value) || // Si está vacío, no aplica la validación
                !valoresInvalidos.Contains(value.Trim().ToLower())
            ).WithMessage("El valor no puede ser un texto por defecto como 'string', 'test', etc.");
        }
    }
}
