

namespace Users.Core.Common
{
    /// <summary>
    /// Clase base abstracta para entidades del dominio.
    /// Proporciona propiedades comunes como Id, fechas y usuarios de auditoría.
    /// </summary>
    /// 
    public abstract class EntityBase
    {
        public  Guid Id { get; protected set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreatedAt { get;  set; }

        public string? LastModifiedBy { get;  set; }


        public DateTime? LastModifiedAt { get;  set; }
    }
}
