using Application.DTOs;
using Domain.Entities;

namespace Application.Mappers;

public static class AuditLogMapper
{
    public static AuditLogDto ToDto(AuditLog log) => new()
    {
        Id = log.Id,
        UserId = log.UserId,
        Action = log.Action,
        EntityName = log.EntityName,
        EntityId = log.EntityId,
        Details = log.Details,
        CreatedAt = log.CreatedAt
    };
}
