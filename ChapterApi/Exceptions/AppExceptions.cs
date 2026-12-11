namespace ChapterApi.Exceptions;


public abstract class AppException(string mensagem, int statusCode) : Exception(mensagem)
{
    public int StatusCode { get; } = statusCode;
}

public class NotFoundException(string mensagem) : AppException(mensagem, StatusCodes.Status404NotFound);
public class ConflictException(string mensagem) : AppException(mensagem, StatusCodes.Status409Conflict);
public class UnauthorizedAppException(string mensagem) : AppException(mensagem, StatusCodes.Status401Unauthorized);
