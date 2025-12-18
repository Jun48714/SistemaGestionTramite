using AutoMapper;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.MappingProfiles;

public class TramiteMappingProfile : Profile
{
    public TramiteMappingProfile()
    {
        // Tramite -> TramiteResponse
        CreateMap<Tramite, TramiteResponse>()
            .ForMember(dest => dest.TramiteTypeName, opt => opt.MapFrom(src => src.TramiteType.Name))
            .ForMember(dest => dest.ApplicantName, opt => opt.MapFrom(src => src.ApplicantUser.FullName))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.Name))
            .ForMember(dest => dest.CurrentAreaName, opt => opt.MapFrom(src => src.CurrentArea != null ? src.CurrentArea.Name : null));

        // Tramite -> TrackingPublicResponse
        CreateMap<Tramite, TrackingPublicResponse>()
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.Name))
            .ForMember(dest => dest.CurrentAreaName, opt => opt.MapFrom(src => src.CurrentArea != null ? src.CurrentArea.Name : null))
            .ForMember(dest => dest.Timeline, opt => opt.MapFrom(src => src.TramiteActions
                .Where(a => a.PublicNotes != null)
                .OrderBy(a => a.PerformedAt)
                .Select(a => new PublicTimelineItem
                {
                    PerformedAt = a.PerformedAt,
                    ActionName = a.ActionType.Name,
                    PublicNotes = a.PublicNotes,
                    AreaName = a.ToStepInstance != null ? a.ToStepInstance.Area.Name : null
                })));

        // Tramite -> TrackingPrivateResponse
        CreateMap<Tramite, TrackingPrivateResponse>()
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.Name))
            .ForMember(dest => dest.CurrentAreaName, opt => opt.MapFrom(src => src.CurrentArea != null ? src.CurrentArea.Name : null))
            .ForMember(dest => dest.Timeline, opt => opt.MapFrom(src => src.TramiteActions
                .OrderBy(a => a.PerformedAt)
                .Select(a => new PrivateTimelineItem
                {
                    PerformedAt = a.PerformedAt,
                    ActionName = a.ActionType.Name,
                    PerformedByName = a.PerformedByUser.FullName,
                    Notes = a.Notes,
                    PublicNotes = a.PublicNotes,
                    FromAreaName = a.FromStepInstance != null ? a.FromStepInstance.Area.Name : null,
                    ToAreaName = a.ToStepInstance != null ? a.ToStepInstance.Area.Name : null
                })))
            .ForMember(dest => dest.Assignments, opt => opt.MapFrom(src => src.TramiteAssignments
                .Select(a => new AssignmentItem
                {
                    AssignmentId = a.AssignmentId,
                    AreaName = a.Area.Name,
                    AssignedToName = a.AssignedToUser != null ? a.AssignedToUser.FullName : null,
                    StatusName = GetAssignmentStatusName(a.Status),
                    CreatedAt = a.CreatedAt
                })))
            .ForMember(dest => dest.Documents, opt => opt.MapFrom(src => src.TramiteDocuments
                .Select(d => new DocumentItem
                {
                    DocumentId = d.DocumentId,
                    DocumentTypeName = d.DocumentType.Name,
                    FileName = d.FileName,
                    UploadedAt = d.UploadedAt,
                    UploadedByName = d.UploadedByUser.FullName
                })));

        // TramiteDocument -> TramiteDocumentDto
        CreateMap<TramiteDocument, TramiteDocumentDto>()
            .ForMember(dest => dest.DocumentTypeName, opt => opt.MapFrom(src => src.DocumentType.Name))
            .ForMember(dest => dest.UploadedByName, opt => opt.MapFrom(src => src.UploadedByUser.FullName))
            .ForMember(dest => dest.Sha256Hash, opt => opt.MapFrom(src => src.Sha256));

        // Area -> AreaDto
        CreateMap<Area, AreaDto>()
            .ForMember(dest => dest.ParentAreaName, opt => opt.MapFrom(src => src.ParentArea != null ? src.ParentArea.Name : null));

        // DocumentType -> DocumentTypeDto
        CreateMap<DocumentType, DocumentTypeDto>();

        // TramiteType -> TramiteTypeDto
        CreateMap<TramiteType, TramiteTypeDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.InitialAreaName, opt => opt.MapFrom(src => src.InitialArea != null ? src.InitialArea.Name : null))
            .ForMember(dest => dest.Fields, opt => opt.MapFrom(src => src.TramiteTypeFields.OrderBy(f => f.SortOrder)))
            .ForMember(dest => dest.RequiredDocuments, opt => opt.MapFrom(src => src.TramiteTypeRequiredDocuments));

        // ActionType -> ActionTypeDto
        CreateMap<ActionType, ActionTypeDto>();

        // WorkflowDefinition -> WorkflowDefinitionDto
        CreateMap<WorkflowDefinition, WorkflowDefinitionDto>()
            .ForMember(dest => dest.TramiteTypeName, opt => opt.MapFrom(src => src.TramiteType.Name))
            .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedByUser != null ? src.CreatedByUser.FullName : null));

        // WorkflowStepDefinition -> WorkflowStepDefinitionDto
        CreateMap<WorkflowStepDefinition, WorkflowStepDefinitionDto>()
            .ForMember(dest => dest.AreaName, opt => opt.MapFrom(src => src.Area.Name));

        // WorkflowTransition -> WorkflowTransitionDto
        CreateMap<WorkflowTransition, WorkflowTransitionDto>()
            .ForMember(dest => dest.FromStepName, opt => opt.MapFrom(src => src.FromStepDefinition.StepName))
            .ForMember(dest => dest.ActionTypeName, opt => opt.MapFrom(src => src.ActionType.Name))
            .ForMember(dest => dest.ToStepName, opt => opt.MapFrom(src => src.ToStepDefinition.StepName));

        // TramiteTypeField -> TramiteTypeFieldDto
        CreateMap<TramiteTypeField, TramiteTypeFieldDto>();

        // TramiteTypeRequiredDocument -> RequiredDocumentDto
        CreateMap<TramiteTypeRequiredDocument, RequiredDocumentDto>()
            .ForMember(dest => dest.DocumentTypeName, opt => opt.MapFrom(src => src.DocumentType.Name));
    }

    private static string GetAssignmentStatusName(byte status)
    {
        return status switch
        {
            1 => "PENDIENTE",
            2 => "EN_ATENCION",
            3 => "COMPLETADA",
            4 => "ANULADA",
            _ => "DESCONOCIDO"
        };
    }
}

