namespace TicketSystem.Application.Common.Exceptions;

public class BusinessException : Exception
{
    public string ErrorCode { get; }

    public BusinessException(string message, ErrorCodeEnum errorCode = ErrorCodeEnum.Unknown)
        : base(message)
    {
        ErrorCode = errorCode.ToString();
    }
}