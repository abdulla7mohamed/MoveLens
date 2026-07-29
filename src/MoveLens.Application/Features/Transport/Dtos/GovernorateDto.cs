namespace MoveLens.Application.Features.Transport.Dtos;

public sealed record GovernorateDto(
    Guid Id,
    string Name,
    bool IsActive);


public sealed record HowToGoDto(
    string DestinationName,
    string DestinationType,   
    string FromLabel,         
    string ToLabel,            
    List<RouteOptionDto> RouteOptions,
    string ReportViolationText); 

public sealed record RouteOptionDto(
    int Rank,             
    string BadgeLabel,        
    string BadgeColor,       
    string PriceLabel,        
    decimal PriceEgp,
    string DurationLabel,      
    int MinDuration,
    int MaxDuration,
    string TransportSummary,  
    List<string> TransportIcons,    
    string? RewardLabel,       
    int RewardCoins,
    List<TripStepDto> Steps);



public sealed record NavigationDto(
    string DestinationName,   
    string StatusLabel,       
    string OpenStatus,       
    string OpenHours,         
    string? DestinationImageUrl,
    List<NavActionDto> Actions,          
    string? NextInSchedule,    
    string StartNavLabel);    

public sealed record NavActionDto(
    string ActionKey,    
    string Label);     