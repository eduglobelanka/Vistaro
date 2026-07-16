namespace Vistro.Domain.Enums;

public enum JobApplicationStatus
{
    SubmittedToAdmin = 1,
    AdminReview = 2,
    MoreInformationRequired = 3,
    ApprovedForEmployer = 4,
    RejectedByAdmin = 5,
    EmployerReview = 6,
    Shortlisted = 7,
    InterviewRequested = 8,
    InterviewApproved = 9,
    OfferPending = 10,
    OfferAccepted = 11,
    Hired = 12,
    RejectedByEmployer = 13,
    Withdrawn = 14
}
