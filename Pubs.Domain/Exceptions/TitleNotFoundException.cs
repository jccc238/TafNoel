using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Domain.Exceptions
{
    public sealed class TitleNotFoundException : Exception
    {
        public string TitleId { get; }
        public TitleNotFoundException(string titleId): base($"Le livre avec l'identifiant '{titleId}' est invrouvable")
        { TitleId = titleId; }
    }
}
