/*-----------------------------------------------------------------
File Name       :  EmailType.cs
Created By      :  Sandeep kumar
Created on      :  18/02/2019
Revision History:  
------------------------------------------------------------------*/

namespace BoomiWebUI.Infrastructure.Enums.Emails
{
    /// <summary>
    /// Add enum option according  to MailType in IT_MAILSHTML table 
    /// </summary>
    public enum EmailType
    {
        ClosureOfTradingWindow,
        SendMail,
        EmailToComplianceOfficerForApproveRequests,
        InvitationForRegistration,
        RegistrationRequestApproved,
        RegistrationRequestPartiallyApproved,
        RegistrationRequestRejectedApproved,
        ThanksForRegistering
    }
}
