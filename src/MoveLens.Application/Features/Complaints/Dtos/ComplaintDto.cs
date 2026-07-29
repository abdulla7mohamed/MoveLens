using MoveLens.Domain.Complaints.Enums;

namespace MoveLens.Application.Features.Complaints.Dtos;

public sealed record ComplaintDto(
    Guid Id,
    Guid UserId,
    Guid? RouteId,
    ComplaintType Type,
    string TypeName,
    ComplaintStatus Status,
    string StatusName,
    string Description,
    string? AdminNote,
    DateTimeOffset CreatedAtUtc);



public sealed record ViolationTypeDto(
    string ViolationKey, 
    string Title,        
    string Description); 

public sealed record ReportDetailsDto(
    string FromLabel,          
    string ToLabel,            
    string ViolationTitle,     
    string DescriptionHint,    
    bool CanAttachAudio,
    bool CanAttachVideo,
    bool CanAttachPhoto,
    string VehicleInfoLabel);  


public sealed record ReportSubmittedDto(
    bool Success,
    string ConfirmationTitle,  
    string ConfirmationBody,   
    string ViewCasesLabel,     
    Guid ComplaintId);