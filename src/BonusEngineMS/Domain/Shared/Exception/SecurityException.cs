namespace BonusEngineMS.Domain.Shared.Exception;

public static class SecurityException
{
    public class BadRequestException : BaseException
    {
        public BadRequestException((int errorCode, string message) error, string[] args = null)
            : base(error, args) { }
    }

    public class KeyNotFoundException : BaseException
    {
        public KeyNotFoundException((int errorCode, string message) error, string[] args = null)
            : base(error, args) { }
    }

    public class NotFoundException : BaseException
    {
        public NotFoundException((int errorCode, string message) error, string[] args = null)
            : base(error, args) { }
    }

    public class NotImplementedException : BaseException
    {
        public NotImplementedException((int errorCode, string message) error, string[] args = null)
            : base(error, args) { }
    }

    public class UnauthorizedAccessException : BaseException
    {
        public UnauthorizedAccessException(
            (int errorCode, string message) error,
            string[] args = null
        )
            : base(error, args) { }
    }

    public class RecordExistException : BaseException
    {
        public RecordExistException((int errorCode, string message) error, string[] args = null)
            : base(error, args) { }
    }

    public class InternalException : BaseException
    {
        public InternalException((int errorCode, string message) error, string[] args = null)
            : base(error, args) { }
    }

    public class ForbiddenException : BaseException
    {
        public ForbiddenException((int errorCode, string message) error, string[] args = null)
            : base(error, args) { }
    }

    public class IncorrectSearchParamsException : BaseException
    {
        public IncorrectSearchParamsException(
            (int errorCode, string message) error,
            string[] args = null
        )
            : base(error, args) { }
    }
}
